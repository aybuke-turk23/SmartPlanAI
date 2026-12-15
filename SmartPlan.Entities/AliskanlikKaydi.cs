namespace SmartPlan.Entities;

/// <summary>
/// Bir alışkanlığın belirli bir günde yapıldığını gösteren kayıt.
/// Seri (streak) hesabı bu kayıtlardan yapılır.
/// </summary>
public class AliskanlikKaydi : BaseEntity
{
    public int AliskanlikId { get; set; }

    public Aliskanlik Aliskanlik { get; set; } = null!;

    public DateOnly Tarih { get; set; }

    public string? Not { get; set; }
}
