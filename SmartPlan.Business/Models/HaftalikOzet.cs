using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Models;

/// <summary>
/// Pazartesiden pazara bir haftanın görev, plan ve alışkanlık özeti.
/// </summary>
public class HaftalikOzet
{
    /// <summary>Haftanın pazartesisi.</summary>
    public DateOnly HaftaBasi { get; init; }

    /// <summary>Haftanın pazarı.</summary>
    public DateOnly HaftaSonu => HaftaBasi.AddDays(6);

    /// <summary>Bu hafta içinde tamamlanan görev sayısı.</summary>
    public int TamamlananGorev { get; init; }

    /// <summary>Bu hafta içinde oluşturulan görev sayısı.</summary>
    public int EklenenGorev { get; init; }

    /// <summary>Son tarihi bu hafta olan ve hâlâ açık (yapılacak ya da devam eden) görev sayısı.</summary>
    public int AcikGorev { get; init; }

    /// <summary>Son tarihi bu hafta içinde geçmiş ve tamamlanmamış görev sayısı.</summary>
    public int KacirilanGorev { get; init; }

    /// <summary>Takvimde bu haftaya planlanan öğe sayısı.</summary>
    public int PlanOgesiSayisi { get; init; }

    /// <summary>Takvimde bu haftaya planlanan toplam süre (hafta dışına taşan kısım sayılmaz).</summary>
    public int PlanlananDakika { get; init; }

    /// <summary>Alışkanlık hedeflerinin ne kadarının tutturulduğu (0-1); hedef yoksa null.</summary>
    public double? AliskanlikBasariOrani { get; init; }

    public List<HaftalikGorevSatiri> Gorevler { get; init; } = [];

    public List<HaftalikAliskanlikSatiri> Aliskanliklar { get; init; } = [];
}

/// <summary>
/// Haftayla ilgili bir görev: bu hafta tamamlanan ya da son tarihi bu hafta olan.
/// </summary>
public class HaftalikGorevSatiri
{
    public int Id { get; init; }

    public string Baslik { get; init; } = string.Empty;

    public string? Kategori { get; init; }

    public Oncelik Oncelik { get; init; }

    public GorevDurumu Durum { get; init; }

    public DateTime? SonTarih { get; init; }

    public DateTime? TamamlanmaTarihi { get; init; }

    /// <summary>Son tarihi geçmiş ve tamamlanmamış.</summary>
    public bool Kacirildi { get; init; }
}

public class HaftalikAliskanlikSatiri
{
    public int Id { get; init; }

    public string Ad { get; init; } = string.Empty;

    public Siklik Siklik { get; init; }

    /// <summary>
    /// Bu hafta için hedef: günlükte haftanın (bugüne ve alışkanlığın başlangıcına göre) sayılan gün sayısı,
    /// haftalıkta haftalık hedef.
    /// </summary>
    public int Hedef { get; init; }

    public int Yapilan { get; init; }

    /// <summary>Hedefin tutturulma oranı (0-1); hedef yoksa null.</summary>
    public double? Oran => Hedef > 0 ? Math.Min(1.0, (double)Yapilan / Hedef) : null;

    /// <summary>Haftanın günleri (pazartesi = 0): o gün yapıldı mı.</summary>
    public bool[] Gunler { get; init; } = new bool[7];

    /// <summary>Haftanın sonundaki (içinde bulunulan haftada bugünkü) seri.</summary>
    public int Seri { get; init; }
}
