using SmartPlan.Business.Exceptions;
using SmartPlan.Business.Helpers;
using SmartPlan.DataAccess.Repositories;
using SmartPlan.Entities;

namespace SmartPlan.Business.Services;

public class PlanService : IPlanService
{
    private readonly IRepository<PlanOgesi> _repository;
    private readonly IRepository<Gorev> _gorevRepository;

    public PlanService(IRepository<PlanOgesi> repository, IRepository<Gorev> gorevRepository)
    {
        _repository = repository;
        _gorevRepository = gorevRepository;
    }

    public List<PlanOgesi> GetAralik(DateTime baslangic, DateTime bitis) =>
        _repository.Find(p => p.Baslangic < bitis && p.Bitis > baslangic, p => p.Gorev)
            .OrderBy(p => p.Baslangic)
            .ToList();

    public List<PlanOgesi> GetGun(DateOnly gun)
    {
        var baslangic = gun.ToDateTime(TimeOnly.MinValue);
        return GetAralik(baslangic, baslangic.AddDays(1));
    }

    public List<PlanOgesi> GetHafta(DateOnly haftadakiBirGun)
    {
        var baslangic = SeriHesaplayici.HaftaBasi(haftadakiBirGun).ToDateTime(TimeOnly.MinValue);
        return GetAralik(baslangic, baslangic.AddDays(7));
    }

    public PlanOgesi? GetById(int id) => _repository.GetById(id);

    public List<PlanOgesi> CakisanlariBul(PlanOgesi oge) =>
        GetAralik(oge.Baslangic, oge.Bitis).Where(p => p.Id != oge.Id).ToList();

    public void Add(PlanOgesi oge)
    {
        Dogrula(oge);
        _repository.Add(oge);
    }

    public void Update(PlanOgesi oge)
    {
        Dogrula(oge);
        _repository.Update(oge);
    }

    public void Delete(int id)
    {
        var oge = _repository.GetById(id)
            ?? throw new IsKuraliException("Plan öğesi bulunamadı.");

        _repository.Delete(oge);
    }

    private void Dogrula(PlanOgesi oge)
    {
        oge.Baslik = oge.Baslik.Trim();

        if (oge.Baslik.Length == 0)
            throw new IsKuraliException("Plan başlığı boş olamaz.");

        if (oge.Baslik.Length > 200)
            throw new IsKuraliException("Plan başlığı en fazla 200 karakter olabilir.");

        if (oge.Bitis <= oge.Baslangic)
            throw new IsKuraliException("Bitiş zamanı başlangıçtan sonra olmalıdır.");

        if (oge.Notlar?.Length > 1000)
            throw new IsKuraliException("Notlar en fazla 1000 karakter olabilir.");

        if (oge.GorevId is int gorevId && !_gorevRepository.Any(g => g.Id == gorevId))
            throw new IsKuraliException("Bağlanan görev bulunamadı.");
    }
}
