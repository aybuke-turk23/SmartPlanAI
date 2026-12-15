using SmartPlan.Business.Exceptions;
using SmartPlan.DataAccess.Repositories;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;

namespace SmartPlan.Business.Services;

public class GorevService : IGorevService
{
    private readonly IRepository<Gorev> _repository;
    private readonly IRepository<Kategori> _kategoriRepository;

    public GorevService(IRepository<Gorev> repository, IRepository<Kategori> kategoriRepository)
    {
        _repository = repository;
        _kategoriRepository = kategoriRepository;
    }

    public List<Gorev> GetAll() => Sirala(_repository.GetAll(g => g.Kategori));

    public List<Gorev> GetByDurum(GorevDurumu durum) =>
        Sirala(_repository.Find(g => g.Durum == durum, g => g.Kategori));

    public List<Gorev> GetByKategori(int kategoriId) =>
        Sirala(_repository.Find(g => g.KategoriId == kategoriId, g => g.Kategori));

    public List<Gorev> GetGunun(DateOnly gun)
    {
        var baslangic = gun.ToDateTime(TimeOnly.MinValue);
        var bitis = baslangic.AddDays(1);

        return Sirala(_repository.Find(
            g => g.SonTarih >= baslangic && g.SonTarih < bitis
                 && g.Durum != GorevDurumu.Tamamlandi && g.Durum != GorevDurumu.IptalEdildi,
            g => g.Kategori));
    }

    public List<Gorev> GetGecikmis(DateTime? simdi = null)
    {
        var an = simdi ?? DateTime.Now;

        return Sirala(_repository.Find(
            g => g.SonTarih < an
                 && g.Durum != GorevDurumu.Tamamlandi && g.Durum != GorevDurumu.IptalEdildi,
            g => g.Kategori));
    }

    public Gorev? GetById(int id) => _repository.GetById(id);

    public void Add(Gorev gorev)
    {
        Dogrula(gorev);
        TamamlanmaTarihiniAyarla(gorev);
        _repository.Add(gorev);
    }

    public void Update(Gorev gorev)
    {
        Dogrula(gorev);
        TamamlanmaTarihiniAyarla(gorev);
        _repository.Update(gorev);
    }

    public void Delete(int id)
    {
        _repository.Delete(Bul(id));
    }

    public void DurumDegistir(int id, GorevDurumu yeniDurum)
    {
        var gorev = Bul(id);
        gorev.Durum = yeniDurum;
        TamamlanmaTarihiniAyarla(gorev);
        _repository.Update(gorev);
    }

    public void Tamamla(int id) => DurumDegistir(id, GorevDurumu.Tamamlandi);

    private Gorev Bul(int id) =>
        _repository.GetById(id) ?? throw new IsKuraliException("Görev bulunamadı.");

    private void Dogrula(Gorev gorev)
    {
        gorev.Baslik = gorev.Baslik.Trim();

        if (gorev.Baslik.Length == 0)
            throw new IsKuraliException("Görev başlığı boş olamaz.");

        if (gorev.Baslik.Length > 200)
            throw new IsKuraliException("Görev başlığı en fazla 200 karakter olabilir.");

        if (gorev.Aciklama?.Length > 2000)
            throw new IsKuraliException("Açıklama en fazla 2000 karakter olabilir.");

        if (gorev.TahminiSureDakika is <= 0)
            throw new IsKuraliException("Tahmini süre 0'dan büyük olmalıdır.");

        if (gorev.KategoriId is int kategoriId && !_kategoriRepository.Any(k => k.Id == kategoriId))
            throw new IsKuraliException("Seçilen kategori bulunamadı.");
    }

    /// <summary>
    /// Görev tamamlandıysa tamamlanma tarihini yazar, tamamlanmadıysa temizler.
    /// </summary>
    private static void TamamlanmaTarihiniAyarla(Gorev gorev)
    {
        if (gorev.Durum == GorevDurumu.Tamamlandi)
            gorev.TamamlanmaTarihi ??= DateTime.Now;
        else
            gorev.TamamlanmaTarihi = null;
    }

    /// <summary>
    /// Önce açık görevler; sonra son tarihi yakın olan, sonra önceliği yüksek olan.
    /// </summary>
    private static List<Gorev> Sirala(IEnumerable<Gorev> gorevler) =>
        gorevler
            .OrderBy(g => g.Durum is GorevDurumu.Tamamlandi or GorevDurumu.IptalEdildi)
            .ThenBy(g => g.SonTarih is null)
            .ThenBy(g => g.SonTarih)
            .ThenByDescending(g => g.Oncelik)
            .ToList();
}
