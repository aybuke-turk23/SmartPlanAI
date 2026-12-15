using SmartPlan.Entities.Enums;

namespace SmartPlan.Entities;

/// <summary>
/// Kullanıcının yapacağı bir iş.
/// </summary>
public class Gorev : BaseEntity
{
    public string Baslik { get; set; } = string.Empty;

    public string? Aciklama { get; set; }

    public Oncelik Oncelik { get; set; } = Oncelik.Orta;

    public GorevDurumu Durum { get; set; } = GorevDurumu.Yapilacak;

    public DateTime? SonTarih { get; set; }

    /// <summary>
    /// Görevin tahmini süresi, dakika cinsinden.
    /// </summary>
    public int? TahminiSureDakika { get; set; }

    public DateTime? TamamlanmaTarihi { get; set; }

    public int? KategoriId { get; set; }

    public Kategori? Kategori { get; set; }

    public ICollection<PlanOgesi> PlanOgeleri { get; set; } = new List<PlanOgesi>();
}
