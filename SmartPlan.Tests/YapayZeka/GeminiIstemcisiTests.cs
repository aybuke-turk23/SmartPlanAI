using System.Net;
using System.Text.Json.Nodes;
using SmartPlan.Business.YapayZeka;

namespace SmartPlan.Tests.YapayZeka;

public class GeminiIstemcisiTests
{
    private static readonly JsonObject Sema = new() { ["type"] = "object" };

    private static string Aday(string partsJson, string finishReason = "STOP") =>
        $$"""{"candidates":[{"content":{"parts":{{partsJson}}},"finishReason":"{{finishReason}}"}]}""";

    [Fact]
    public void MetniAyikla_ModelinMetniniDondurur()
    {
        Assert.Equal("{\"a\":1}", GeminiIstemcisi.MetniAyikla(Aday("""[{"text":" {\"a\":1} "}]""")));
    }

    [Fact]
    public void MetniAyikla_ParcalariBirlestirirDusunceleriAtlar()
    {
        var yanit = Aday("""[{"text":"gizli düşünce","thought":true},{"text":"{\"a\":"},{"text":"1}"}]""");

        Assert.Equal("{\"a\":1}", GeminiIstemcisi.MetniAyikla(yanit));
    }

    [Theory]
    [InlineData("```json\\n{\\\"a\\\":1}\\n```")]
    [InlineData("```\\n{\\\"a\\\":1}\\n```")]
    public void MetniAyikla_KodBlokIsaretleriniTemizler(string metin)
    {
        Assert.Equal("{\"a\":1}", GeminiIstemcisi.MetniAyikla(Aday($$"""[{"text":"{{metin}}"}]""")));
    }

    [Fact]
    public void MetniAyikla_EngellenenIstekNedeniyleHataVerir()
    {
        var hata = Assert.Throws<YapayZekaException>(() =>
            GeminiIstemcisi.MetniAyikla("""{"promptFeedback":{"blockReason":"SAFETY"}}"""));

        Assert.Contains("SAFETY", hata.Message);
    }

    [Fact]
    public void MetniAyikla_YarimKalanYanitNedeniyleHataVerir()
    {
        var hata = Assert.Throws<YapayZekaException>(() => GeminiIstemcisi.MetniAyikla(Aday("[]", "MAX_TOKENS")));

        Assert.Contains("MAX_TOKENS", hata.Message);
    }

    [Theory]
    [InlineData("<html>hata</html>")]
    [InlineData("{}")]
    public void MetniAyikla_AnlasilmayanYanittaHataVerir(string yanit)
    {
        Assert.Throws<YapayZekaException>(() => GeminiIstemcisi.MetniAyikla(yanit));
    }

    // Aşağıdaki testler GEMINI_API_KEY ortam değişkenini değiştirir. xUnit aynı sınıftaki testleri
    // sırayla çalıştırır ve bu değişkeni okuyan başka test sınıfı yoktur.

    [Fact]
    public async Task JsonUret_AnahtarYoksaIstekGondermez()
    {
        var isleyici = new SahteIsleyici(HttpStatusCode.OK, Aday("""[{"text":"{}"}]"""));

        await OrtamDegiskeniyle(null, async () =>
        {
            var hata = await Assert.ThrowsAsync<YapayZekaException>(() =>
                new GeminiIstemcisi(new HttpClient(isleyici)).JsonUretAsync("talimat", "istem", Sema));

            Assert.Contains(GeminiIstemcisi.AnahtarDegiskeni, hata.Message);
        });

        Assert.Empty(isleyici.Istekler);
    }

    [Fact]
    public async Task JsonUret_AnahtariBaslikteGonderirSemayiEkler()
    {
        var isleyici = new SahteIsleyici(HttpStatusCode.OK, Aday("""[{"text":"{\"tamam\":true}"}]"""));

        var sonuc = await OrtamDegiskeniyle("test-anahtari", () =>
            new GeminiIstemcisi(new HttpClient(isleyici)).JsonUretAsync("talimat", "istem", Sema));

        Assert.Equal("{\"tamam\":true}", sonuc);

        var istek = Assert.Single(isleyici.Istekler);
        Assert.Equal(HttpMethod.Post, istek.Yontem);
        Assert.EndsWith($"/models/{GeminiIstemcisi.VarsayilanModel}:generateContent", istek.Adres);
        Assert.Equal("test-anahtari", istek.Anahtar);
        Assert.DoesNotContain("test-anahtari", istek.Adres);

        var govde = JsonNode.Parse(istek.Govde)!;
        Assert.Equal("talimat", govde["systemInstruction"]!["parts"]![0]!["text"]!.GetValue<string>());
        Assert.Equal("istem", govde["contents"]![0]!["parts"]![0]!["text"]!.GetValue<string>());
        Assert.Equal("object", govde["generationConfig"]!["responseJsonSchema"]!["type"]!.GetValue<string>());
    }

    [Fact]
    public async Task JsonUret_EkleriMetindenSonraBase64Gonderir()
    {
        var isleyici = new SahteIsleyici(HttpStatusCode.OK, Aday("""[{"text":"{}"}]"""));
        byte[] ses = [0x52, 0x49, 0x46, 0x46];

        await OrtamDegiskeniyle("test-anahtari", () =>
            new GeminiIstemcisi(new HttpClient(isleyici))
                .JsonUretAsync("talimat", "istem", Sema, [new YapayZekaEki("audio/wav", ses)]));

        var parcalar = JsonNode.Parse(Assert.Single(isleyici.Istekler).Govde)!["contents"]![0]!["parts"]!.AsArray();
        Assert.Equal(2, parcalar.Count);
        Assert.Equal("istem", parcalar[0]!["text"]!.GetValue<string>());
        Assert.Equal("audio/wav", parcalar[1]!["inlineData"]!["mimeType"]!.GetValue<string>());
        Assert.Equal(Convert.ToBase64String(ses), parcalar[1]!["inlineData"]!["data"]!.GetValue<string>());
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, "reddedildi")]
    [InlineData(HttpStatusCode.NotFound, "modeli bulunamadı")]
    [InlineData(HttpStatusCode.TooManyRequests, "kullanım sınırı")]
    public async Task JsonUret_HataDurumlariniAnlasilirMesajaCevirir(HttpStatusCode durum, string beklenen)
    {
        var isleyici = new SahteIsleyici(durum, """{"error":{"message":"servis ayrıntısı"}}""");

        var hata = await OrtamDegiskeniyle("test-anahtari", () =>
            Assert.ThrowsAsync<YapayZekaException>(() =>
                new GeminiIstemcisi(new HttpClient(isleyici)).JsonUretAsync("talimat", "istem", Sema)));

        Assert.Contains(beklenen, hata.Message);
        Assert.Contains("servis ayrıntısı", hata.Message);
        Assert.Single(isleyici.Istekler); // 4xx hataları yeniden denenmez
    }

    private static async Task<T> OrtamDegiskeniyle<T>(string? anahtar, Func<Task<T>> islem)
    {
        var onceki = Environment.GetEnvironmentVariable(GeminiIstemcisi.AnahtarDegiskeni);
        var oncekiModel = Environment.GetEnvironmentVariable(GeminiIstemcisi.ModelDegiskeni);

        Environment.SetEnvironmentVariable(GeminiIstemcisi.AnahtarDegiskeni, anahtar);
        Environment.SetEnvironmentVariable(GeminiIstemcisi.ModelDegiskeni, null);

        try
        {
            return await islem();
        }
        finally
        {
            Environment.SetEnvironmentVariable(GeminiIstemcisi.AnahtarDegiskeni, onceki);
            Environment.SetEnvironmentVariable(GeminiIstemcisi.ModelDegiskeni, oncekiModel);
        }
    }

    private static Task OrtamDegiskeniyle(string? anahtar, Func<Task> islem) =>
        OrtamDegiskeniyle(anahtar, async () =>
        {
            await islem();
            return true;
        });

    private sealed record GonderilenIstek(HttpMethod Yontem, string Adres, string? Anahtar, string Govde);

    private sealed class SahteIsleyici : HttpMessageHandler
    {
        private readonly HttpStatusCode _durum;
        private readonly string _yanit;

        public SahteIsleyici(HttpStatusCode durum, string yanit)
        {
            _durum = durum;
            _yanit = yanit;
        }

        public List<GonderilenIstek> Istekler { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Istekler.Add(new GonderilenIstek(
                request.Method,
                request.RequestUri!.ToString(),
                request.Headers.TryGetValues("x-goog-api-key", out var degerler) ? degerler.Single() : null,
                request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken)));

            return new HttpResponseMessage(_durum) { Content = new StringContent(_yanit) };
        }
    }
}
