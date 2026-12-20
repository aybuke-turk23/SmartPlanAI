using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SmartPlan.Business.YapayZeka;

/// <summary>
/// Google Gemini API istemcisi (generateContent uç noktası, HttpClient ile).
/// API anahtarı <c>GEMINI_API_KEY</c> ortam değişkeninden okunur ve hiçbir yere yazılmaz.
/// Model, <c>GEMINI_MODEL</c> ortam değişkeniyle değiştirilebilir.
/// </summary>
public sealed class GeminiIstemcisi : IYapayZekaIstemcisi
{
    public const string AnahtarDegiskeni = "GEMINI_API_KEY";
    public const string ModelDegiskeni = "GEMINI_MODEL";
    public const string VarsayilanModel = "gemini-3.5-flash-lite";

    private const string AdresSablonu = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

    // HttpClient uygulama boyunca tek örnek olarak kullanılır (her istekte yenisini açmak soket tüketir).
    private static readonly HttpClient PaylasilanHttp = new() { Timeout = TimeSpan.FromSeconds(120) };

    private readonly HttpClient _http;

    public GeminiIstemcisi()
        : this(PaylasilanHttp)
    {
    }

    /// <param name="http">Kullanılacak HttpClient; testlerde sahte bir ileti işleyicisiyle verilebilir.</param>
    public GeminiIstemcisi(HttpClient http)
    {
        _http = http;
    }

    public Task<string> JsonUretAsync(string sistemTalimati, string istem, JsonObject sema, CancellationToken iptal = default) =>
        JsonUretAsync(sistemTalimati, istem, sema, [], iptal);

    public async Task<string> JsonUretAsync(string sistemTalimati, string istem, JsonObject sema, IReadOnlyList<YapayZekaEki> ekler,
        CancellationToken iptal = default)
    {
        var anahtar = Environment.GetEnvironmentVariable(AnahtarDegiskeni);

        if (string.IsNullOrWhiteSpace(anahtar))
            throw new YapayZekaException(
                $"Yapay zeka özelliklerini kullanmak için {AnahtarDegiskeni} ortam değişkenine Gemini API anahtarınızı girin " +
                "ve uygulamayı (Visual Studio'dan çalıştırıyorsanız Visual Studio'yu) yeniden başlatın.");

        var model = Environment.GetEnvironmentVariable(ModelDegiskeni);
        model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();

        var govde = new JsonObject
        {
            ["systemInstruction"] = new JsonObject
            {
                ["parts"] = new JsonArray(new JsonObject { ["text"] = sistemTalimati }),
            },
            ["contents"] = new JsonArray(new JsonObject
            {
                ["role"] = "user",
                ["parts"] = Parcalar(istem, ekler),
            }),
            ["generationConfig"] = new JsonObject
            {
                ["responseMimeType"] = "application/json",
                ["responseJsonSchema"] = sema.DeepClone(),
            },
        };

        var adres = string.Format(AdresSablonu, Uri.EscapeDataString(model));
        var govdeMetni = govde.ToJsonString();

        for (var deneme = 0; ; deneme++)
        {
            using var istek = new HttpRequestMessage(HttpMethod.Post, adres);
            istek.Headers.Add("x-goog-api-key", anahtar.Trim());
            istek.Content = new StringContent(govdeMetni, Encoding.UTF8, "application/json");

            HttpResponseMessage yanit;

            try
            {
                yanit = await _http.SendAsync(istek, iptal).ConfigureAwait(false);
            }
            catch (TaskCanceledException) when (!iptal.IsCancellationRequested)
            {
                throw new YapayZekaException("Yapay zeka servisi zamanında yanıt vermedi. Biraz sonra tekrar deneyin.");
            }
            catch (HttpRequestException ex)
            {
                throw new YapayZekaException("Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.\n\n" + ex.Message);
            }

            using (yanit)
            {
                var metin = await yanit.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);

                if (yanit.IsSuccessStatusCode)
                    return MetniAyikla(metin);

                // Servis yoğunluğu gibi geçici sunucu hataları kısa beklemelerle yeniden denenir.
                if ((int)yanit.StatusCode >= 500 && deneme < YenidenDenemeBeklemeleri.Length)
                {
                    await Task.Delay(YenidenDenemeBeklemeleri[deneme], iptal).ConfigureAwait(false);
                    continue;
                }

                throw new YapayZekaException(HataMesaji(yanit.StatusCode, metin, model));
            }
        }
    }

    /// <summary>
    /// İstek parçaları: önce metin, ardından her ek base64 olarak (inlineData).
    /// </summary>
    private static JsonArray Parcalar(string istem, IReadOnlyList<YapayZekaEki> ekler)
    {
        var parcalar = new JsonArray(new JsonObject { ["text"] = istem });

        foreach (var ek in ekler)
        {
            parcalar.Add(new JsonObject
            {
                ["inlineData"] = new JsonObject
                {
                    ["mimeType"] = ek.MimeTuru,
                    ["data"] = Convert.ToBase64String(ek.Veri),
                },
            });
        }

        return parcalar;
    }

    /// <summary>
    /// Geçici sunucu hatalarında (5xx) her yeniden denemeden önceki bekleme; toplam 3 deneme yapılır.
    /// </summary>
    private static readonly TimeSpan[] YenidenDenemeBeklemeleri = [TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5)];

    /// <summary>
    /// Yanıttan modelin ürettiği metni çıkarır. Düşünce (thought) parçaları atlanır;
    /// model JSON'u kod bloğu içine koyduysa blok işaretleri temizlenir.
    /// </summary>
    internal static string MetniAyikla(string yanitJson)
    {
        JsonNode? kok;

        try
        {
            kok = JsonNode.Parse(yanitJson);
        }
        catch (JsonException)
        {
            throw new YapayZekaException("Yapay zeka servisinden anlaşılamayan bir yanıt geldi.");
        }

        var aday = kok?["candidates"]?.AsArray().FirstOrDefault();

        if (aday is null)
        {
            var engel = kok?["promptFeedback"]?["blockReason"]?.GetValue<string>();
            throw new YapayZekaException(engel is null
                ? "Yapay zeka bir yanıt üretmedi. Tekrar deneyin."
                : $"İstek yapay zeka servisi tarafından reddedildi ({engel}).");
        }

        var parcalar = aday["content"]?["parts"]?.AsArray() ?? [];
        var metin = string.Concat(parcalar
            .Where(p => p?["thought"]?.GetValue<bool>() != true)
            .Select(p => p?["text"]?.GetValue<string>() ?? string.Empty)).Trim();

        if (metin.Length == 0)
        {
            var neden = aday["finishReason"]?.GetValue<string>();
            throw new YapayZekaException(neden is null or "STOP"
                ? "Yapay zeka boş bir yanıt döndürdü. Tekrar deneyin."
                : $"Yapay zeka yanıtı tamamlayamadı ({neden}). Tekrar deneyin.");
        }

        if (metin.StartsWith("```"))
        {
            var ilkSatirSonu = metin.IndexOf('\n');
            metin = ilkSatirSonu < 0 ? string.Empty : metin[(ilkSatirSonu + 1)..];

            if (metin.TrimEnd().EndsWith("```"))
                metin = metin.TrimEnd()[..^3];

            metin = metin.Trim();
        }

        return metin;
    }

    private static string HataMesaji(HttpStatusCode durum, string govde, string model)
    {
        string? servisMesaji = null;

        try
        {
            servisMesaji = JsonNode.Parse(govde)?["error"]?["message"]?.GetValue<string>();
        }
        catch (JsonException)
        {
        }

        var ek = string.IsNullOrWhiteSpace(servisMesaji) ? string.Empty : "\n\nServisin mesajı: " + servisMesaji;
        var anahtarSorunu = servisMesaji?.Contains("API key", StringComparison.OrdinalIgnoreCase) == true;

        return (int)durum switch
        {
            400 when anahtarSorunu => $"Gemini API anahtarı geçersiz. {AnahtarDegiskeni} ortam değişkenini kontrol edin.{ek}",
            401 or 403 => $"Gemini API anahtarı reddedildi. Anahtarı ve projenin Gemini API erişimini kontrol edin.{ek}",
            404 => $"\"{model}\" modeli bulunamadı. {ModelDegiskeni} ortam değişkeniyle geçerli bir model adı verin.{ek}",
            429 => $"Gemini API kullanım sınırına ulaşıldı. Biraz bekleyip tekrar deneyin.{ek}",
            >= 500 => $"Gemini servisi şu anda yanıt veremiyor (üç kez denendi). Biraz sonra tekrar deneyin " +
                $"ya da {ModelDegiskeni} ortam değişkeniyle başka bir model seçin.{ek}",
            _ => $"Gemini isteği başarısız oldu (HTTP {(int)durum}).{ek}",
        };
    }
}
