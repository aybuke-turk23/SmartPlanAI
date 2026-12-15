namespace SmartPlan.Entities;

/// <summary>
/// Görevleri gruplamak için kategori (ör. İş, Okul, Kişisel).
/// </summary>
public class Kategori : BaseEntity
{
    public string Ad { get; set; } = string.Empty;

    /// <summary>
    /// Arayüzde gösterilecek renk, "#RRGGBB" biçiminde.
    /// </summary>
    public string? Renk { get; set; }

    public string? Aciklama { get; set; }

    public ICollection<Gorev> Gorevler { get; set; } = new List<Gorev>();
}
