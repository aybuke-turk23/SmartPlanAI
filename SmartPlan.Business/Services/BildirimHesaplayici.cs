using SmartPlan.Entities;
using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Services;

/// <summary>
/// Bir bildirim: arayüzün masaüstünde göstereceği kısa mesaj.
/// </summary>
public sealed record Bildirim(string Anahtar, string Baslik, string Metin);

/// <summary>
/// Masaüstü bildirimleri için hangi görev ve plan öğelerinin şu an bildirilmesi gerektiğini hesaplar.
/// Veritabanına ya da arayüze bağlı değildir; kararlar birim testleriyle doğrulanır.
/// Aynı kayıt iki kez bildirilmez: gönderilen anahtarlar bu nesnenin ömrü boyunca tutulur.
/// </summary>
public sealed class BildirimHesaplayici
{
    /// <summary>Görev son tarihinden bu kadar önce uyarılır.</summary>
    public static readonly TimeSpan GorevUyarisi = TimeSpan.FromMinutes(15);

    /// <summary>Plan öğesi başlamadan bu kadar önce uyarılır.</summary>
    public static readonly TimeSpan PlanUyarisi = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Süresi dolan görev yalnızca son tarihinden bu kadar süre içinde bildirilir.
    /// Uygulama uzun süre kapalı kaldıysa eski gecikmeler bir anda bildirilmez.
    /// </summary>
    public static readonly TimeSpan GecikmePenceresi = TimeSpan.FromHours(1);

    private readonly HashSet<string> _gonderilen = [];

    /// <summary>
    /// Verilen andaki bildirimleri döndürür. Daha önce döndürülmüş bir bildirim tekrar gelmez.
    /// </summary>
    public List<Bildirim> Hesapla(IEnumerable<Gorev> gorevler, IEnumerable<PlanOgesi> planOgeleri, DateTime simdi)
    {
        var sonuc = new List<Bildirim>();

        foreach (var gorev in gorevler)
        {
            if (gorev.SonTarih is not DateTime son || gorev.Durum is GorevDurumu.Tamamlandi or GorevDurumu.IptalEdildi)
                continue;

            var kalan = son - simdi;
            if (kalan > TimeSpan.Zero && kalan <= GorevUyarisi)
            {
                Ekle(sonuc, $"gorev-yakin-{gorev.Id}-{son:yyyyMMddHHmm}",
                    "Görev yaklaşıyor", $"{gorev.Baslik} (son tarih {son:HH:mm})");
            }
            else if (kalan <= TimeSpan.Zero && -kalan <= GecikmePenceresi)
            {
                Ekle(sonuc, $"gorev-gecikti-{gorev.Id}-{son:yyyyMMddHHmm}",
                    "Görevin süresi doldu", gorev.Baslik);
            }
        }

        foreach (var oge in planOgeleri)
        {
            var kalan = oge.Baslangic - simdi;
            if (kalan > TimeSpan.Zero && kalan <= PlanUyarisi)
            {
                Ekle(sonuc, $"plan-{oge.Id}-{oge.Baslangic:yyyyMMddHHmm}",
                    "Plan başlıyor", $"{oge.Baslik} ({oge.Baslangic:HH:mm})");
            }
        }

        return sonuc;
    }

    private void Ekle(List<Bildirim> sonuc, string anahtar, string baslik, string metin)
    {
        if (_gonderilen.Add(anahtar))
            sonuc.Add(new Bildirim(anahtar, baslik, metin));
    }
}
