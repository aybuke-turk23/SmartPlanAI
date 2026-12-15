namespace SmartPlan.Entities;

/// <summary>
/// Tüm varlıkların ortak alanlarını taşıyan temel sınıf.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime? GuncellemeTarihi { get; set; }
}
