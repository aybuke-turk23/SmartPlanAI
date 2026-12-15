namespace SmartPlan.Entities;

/// <summary>
/// Takvimdeki bir zaman dilimi. Bir göreve bağlı olabilir ya da bağımsız bir etkinlik olabilir.
/// </summary>
public class PlanOgesi : BaseEntity
{
    public string Baslik { get; set; } = string.Empty;

    public DateTime Baslangic { get; set; }

    public DateTime Bitis { get; set; }

    public string? Notlar { get; set; }

    public int? GorevId { get; set; }

    public Gorev? Gorev { get; set; }
}
