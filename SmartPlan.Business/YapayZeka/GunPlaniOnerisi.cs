namespace SmartPlan.Business.YapayZeka;

/// <summary>
/// Yapay zekanın bir gün için önerdiği plan. Öneriler doğrulanmıştır: gün içindedir,
/// mevcut planlarla ve birbirleriyle çakışmaz, başlangıç saatine göre sıralıdır.
/// </summary>
public class GunPlaniOnerisi
{
    public DateOnly Gun { get; init; }

    public string Ozet { get; init; } = string.Empty;

    public List<PlanOnerisi> Oneriler { get; init; } = [];

    /// <summary>
    /// Modelin önerip geçersiz ya da çakışmalı olduğu için elenen öğe sayısı.
    /// </summary>
    public int ElenenSayisi { get; init; }
}

public class PlanOnerisi
{
    /// <summary>
    /// Önerinin bağlı olduğu görev; mola gibi bağımsız öğelerde null.
    /// </summary>
    public int? GorevId { get; init; }

    public string? GorevBasligi { get; init; }

    public string Baslik { get; init; } = string.Empty;

    public DateTime Baslangic { get; init; }

    public DateTime Bitis { get; init; }

    public string? Gerekce { get; init; }
}
