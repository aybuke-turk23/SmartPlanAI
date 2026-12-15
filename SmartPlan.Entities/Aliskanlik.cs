using SmartPlan.Entities.Enums;

namespace SmartPlan.Entities;

/// <summary>
/// Düzenli olarak yapılması hedeflenen alışkanlık (ör. su içmek, kitap okumak).
/// </summary>
public class Aliskanlik : BaseEntity
{
    public string Ad { get; set; } = string.Empty;

    public string? Aciklama { get; set; }

    public Siklik Siklik { get; set; } = Siklik.Gunluk;

    /// <summary>
    /// Haftalık alışkanlıklarda haftada kaç kez yapılacağı.
    /// </summary>
    public int HaftalikHedef { get; set; } = 1;

    public DateOnly BaslangicTarihi { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public bool AktifMi { get; set; } = true;

    public ICollection<AliskanlikKaydi> Kayitlar { get; set; } = new List<AliskanlikKaydi>();
}
