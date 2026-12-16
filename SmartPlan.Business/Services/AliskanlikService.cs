using SmartPlan.Business.Exceptions;
using SmartPlan.Business.Helpers;
using SmartPlan.Business.Models;
using SmartPlan.DataAccess.Repositories;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Services;

public class AliskanlikService : IAliskanlikService
{
    private readonly IRepository<Aliskanlik> _repository;
    private readonly IRepository<AliskanlikKaydi> _kayitRepository;

    public AliskanlikService(IRepository<Aliskanlik> repository, IRepository<AliskanlikKaydi> kayitRepository)
    {
        _repository = repository;
        _kayitRepository = kayitRepository;
    }

    public List<Aliskanlik> GetAll() => _repository.GetAll().OrderBy(a => a.Ad).ToList();

    public List<Aliskanlik> GetAktif() => _repository.Find(a => a.AktifMi).OrderBy(a => a.Ad).ToList();

    public Aliskanlik? GetById(int id) => _repository.GetById(id);

    public void Add(Aliskanlik aliskanlik)
    {
        Dogrula(aliskanlik);
        _repository.Add(aliskanlik);
    }

    public void Update(Aliskanlik aliskanlik)
    {
        Dogrula(aliskanlik);
        _repository.Update(aliskanlik);
    }

    /// <summary>
    /// Alışkanlığı ve tüm kayıtlarını siler. Geçmişi korumak için silmek yerine pasife almak da mümkündür.
    /// </summary>
    public void Delete(int id)
    {
        _repository.Delete(Bul(id));
    }

    public void Isaretle(int aliskanlikId, DateOnly? tarih = null, string? not = null)
    {
        var aliskanlik = Bul(aliskanlikId);
        var gun = tarih ?? Bugun();

        if (gun > Bugun())
            throw new IsKuraliException("İleri bir tarih işaretlenemez.");

        if (!aliskanlik.AktifMi)
            throw new IsKuraliException("Pasif bir alışkanlık işaretlenemez.");

        if (not?.Length > 500)
            throw new IsKuraliException("Not en fazla 500 karakter olabilir.");

        if (YapildiMi(aliskanlikId, gun))
            return;

        _kayitRepository.Add(new AliskanlikKaydi { AliskanlikId = aliskanlikId, Tarih = gun, Not = not });
    }

    public void IsaretiKaldir(int aliskanlikId, DateOnly? tarih = null)
    {
        var gun = tarih ?? Bugun();
        var kayit = _kayitRepository.Find(k => k.AliskanlikId == aliskanlikId && k.Tarih == gun).FirstOrDefault();

        if (kayit is not null)
            _kayitRepository.Delete(kayit);
    }

    public bool YapildiMi(int aliskanlikId, DateOnly? tarih = null)
    {
        var gun = tarih ?? Bugun();
        return _kayitRepository.Any(k => k.AliskanlikId == aliskanlikId && k.Tarih == gun);
    }

    public int SeriHesapla(int aliskanlikId, DateOnly? bugun = null)
    {
        var aliskanlik = Bul(aliskanlikId);
        var tarihler = _kayitRepository.Find(k => k.AliskanlikId == aliskanlikId).Select(k => k.Tarih);

        return SeriHesaplayici.Hesapla(tarihler, aliskanlik.Siklik, aliskanlik.HaftalikHedef, bugun ?? Bugun());
    }

    public List<AliskanlikOzeti> GetOzetler(DateOnly? bugun = null)
    {
        var gun = bugun ?? Bugun();
        var haftaBasi = SeriHesaplayici.HaftaBasi(gun);

        var kayitlar = _kayitRepository.GetAll()
            .GroupBy(k => k.AliskanlikId)
            .ToDictionary(g => g.Key, g => g.Select(k => k.Tarih).ToList());

        return GetAll().Select(a =>
        {
            var tarihler = kayitlar.GetValueOrDefault(a.Id) ?? [];

            return new AliskanlikOzeti
            {
                Id = a.Id,
                Ad = a.Ad,
                Aciklama = a.Aciklama,
                Siklik = a.Siklik,
                HaftalikHedef = a.HaftalikHedef,
                AktifMi = a.AktifMi,
                BugunYapildi = tarihler.Contains(gun),
                BuHaftaYapilan = tarihler.Count(t => t >= haftaBasi && t <= gun),
                Seri = SeriHesaplayici.Hesapla(tarihler, a.Siklik, a.HaftalikHedef, gun),
            };
        }).ToList();
    }

    private Aliskanlik Bul(int id) =>
        _repository.GetById(id) ?? throw new IsKuraliException("Alışkanlık bulunamadı.");

    private static DateOnly Bugun() => DateOnly.FromDateTime(DateTime.Today);

    private static void Dogrula(Aliskanlik aliskanlik)
    {
        aliskanlik.Ad = aliskanlik.Ad.Trim();

        if (aliskanlik.Ad.Length == 0)
            throw new IsKuraliException("Alışkanlık adı boş olamaz.");

        if (aliskanlik.Ad.Length > 100)
            throw new IsKuraliException("Alışkanlık adı en fazla 100 karakter olabilir.");

        if (aliskanlik.Aciklama?.Length > 1000)
            throw new IsKuraliException("Açıklama en fazla 1000 karakter olabilir.");

        if (aliskanlik.Siklik == Siklik.Gunluk)
            aliskanlik.HaftalikHedef = 1;
        else if (aliskanlik.HaftalikHedef is < 1 or > 7)
            throw new IsKuraliException("Haftalık hedef 1 ile 7 arasında olmalıdır.");
    }
}
