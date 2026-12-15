using SmartPlan.Entities;

namespace SmartPlan.Business.Services;

public interface IPlanService
{
    /// <summary>
    /// Verilen aralıkla kesişen plan öğeleri, başlangıç saatine göre sıralı.
    /// </summary>
    List<PlanOgesi> GetAralik(DateTime baslangic, DateTime bitis);

    List<PlanOgesi> GetGun(DateOnly gun);

    /// <summary>
    /// Pazartesiden başlayan haftanın plan öğeleri.
    /// </summary>
    List<PlanOgesi> GetHafta(DateOnly haftadakiBirGun);

    PlanOgesi? GetById(int id);

    /// <summary>
    /// Verilen öğeyle zamanı çakışan diğer öğeler. Kaydı engellemez, arayüz uyarı göstermek için kullanabilir.
    /// </summary>
    List<PlanOgesi> CakisanlariBul(PlanOgesi oge);

    void Add(PlanOgesi oge);

    void Update(PlanOgesi oge);

    void Delete(int id);
}
