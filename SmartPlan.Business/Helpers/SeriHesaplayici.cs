using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Helpers;

/// <summary>
/// Alışkanlık serisini (streak) hesaplar. Veritabanından bağımsızdır, yalnızca tarihlerle çalışır.
/// </summary>
public static class SeriHesaplayici
{
    /// <summary>
    /// Güncel seriyi döndürür.
    /// Günlük alışkanlıkta: art arda yapılan gün sayısı.
    /// Haftalık alışkanlıkta: hedefin tuttuğu art arda hafta sayısı (haftalar pazartesi başlar).
    /// İçinde bulunulan gün/hafta henüz tamamlanmadıysa seri bozulmuş sayılmaz, bir önceki gün/haftadan sayılır.
    /// </summary>
    public static int Hesapla(IEnumerable<DateOnly> yapilanTarihler, Siklik siklik, int haftalikHedef, DateOnly bugun)
    {
        var tarihler = yapilanTarihler.Where(t => t <= bugun).ToHashSet();

        return siklik == Siklik.Gunluk
            ? GunlukSeri(tarihler, bugun)
            : HaftalikSeri(tarihler, Math.Max(1, haftalikHedef), bugun);
    }

    private static int GunlukSeri(HashSet<DateOnly> tarihler, DateOnly bugun)
    {
        var gun = tarihler.Contains(bugun) ? bugun : bugun.AddDays(-1);
        var seri = 0;

        while (tarihler.Contains(gun))
        {
            seri++;
            gun = gun.AddDays(-1);
        }

        return seri;
    }

    private static int HaftalikSeri(HashSet<DateOnly> tarihler, int hedef, DateOnly bugun)
    {
        var haftaBasi = HaftaBasi(bugun);

        if (HaftadakiSayi(tarihler, haftaBasi) < hedef)
        {
            haftaBasi = haftaBasi.AddDays(-7);
        }

        var seri = 0;

        while (HaftadakiSayi(tarihler, haftaBasi) >= hedef)
        {
            seri++;
            haftaBasi = haftaBasi.AddDays(-7);
        }

        return seri;
    }

    private static int HaftadakiSayi(HashSet<DateOnly> tarihler, DateOnly haftaBasi) =>
        tarihler.Count(t => t >= haftaBasi && t < haftaBasi.AddDays(7));

    /// <summary>
    /// Verilen tarihin bulunduğu haftanın pazartesisi.
    /// </summary>
    public static DateOnly HaftaBasi(DateOnly tarih)
    {
        var fark = ((int)tarih.DayOfWeek + 6) % 7;
        return tarih.AddDays(-fark);
    }
}
