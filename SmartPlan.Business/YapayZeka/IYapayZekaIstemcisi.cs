using System.Text.Json.Nodes;

namespace SmartPlan.Business.YapayZeka;

/// <summary>
/// Bir dil modelinden verilen şemaya uyan JSON yanıtı alan istemci.
/// Gerçeklemesi <see cref="GeminiIstemcisi"/>; testlerde sahte bir gerçekleme verilebilir.
/// </summary>
public interface IYapayZekaIstemcisi
{
    /// <param name="sistemTalimati">Modelin nasıl davranacağını anlatan sabit talimat.</param>
    /// <param name="istem">Bu isteğe özel metin ve veriler.</param>
    /// <param name="sema">Yanıtın uyması gereken JSON Schema.</param>
    /// <returns>Modelin ürettiği JSON metni.</returns>
    Task<string> JsonUretAsync(string sistemTalimati, string istem, JsonObject sema, CancellationToken iptal = default);

    /// <summary>
    /// <see cref="JsonUretAsync(string, string, JsonObject, CancellationToken)"/> gibi; isteğe ek olarak
    /// dosyalar (ör. ses kaydı) da gönderilir.
    /// </summary>
    Task<string> JsonUretAsync(string sistemTalimati, string istem, JsonObject sema, IReadOnlyList<YapayZekaEki> ekler,
        CancellationToken iptal = default);
}

/// <summary>
/// İstekle birlikte modele gönderilen dosya (ör. "audio/wav" türünde ses kaydı).
/// </summary>
public sealed record YapayZekaEki(string MimeTuru, byte[] Veri);
