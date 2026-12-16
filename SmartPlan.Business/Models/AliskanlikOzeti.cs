using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Models;

/// <summary>
/// Alışkanlık listesinde gösterilecek özet: alışkanlığın bilgileri ile bugünkü durumu ve serisi.
/// </summary>
public class AliskanlikOzeti
{
    public int Id { get; init; }

    public string Ad { get; init; } = string.Empty;

    public string? Aciklama { get; init; }

    public Siklik Siklik { get; init; }

    public int HaftalikHedef { get; init; }

    public bool AktifMi { get; init; }

    public bool BugunYapildi { get; init; }

    /// <summary>
    /// İçinde bulunulan haftada (pazartesiden bugüne) kaç kez yapıldığı.
    /// </summary>
    public int BuHaftaYapilan { get; init; }

    /// <summary>
    /// Güncel seri: günlükte gün, haftalıkta hafta sayısı.
    /// </summary>
    public int Seri { get; init; }
}
