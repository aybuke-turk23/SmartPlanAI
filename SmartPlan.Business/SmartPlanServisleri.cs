using Microsoft.EntityFrameworkCore;
using SmartPlan.Business.Services;
using SmartPlan.DataAccess;
using SmartPlan.DataAccess.Repositories;
using SmartPlan.Entities;

namespace SmartPlan.Business;

/// <summary>
/// Arayüzün iş katmanına giriş noktası. Her işlem için kısa ömürlü olarak oluşturulur:
/// <code>
/// using var servisler = new SmartPlanServisleri();
/// var gorevler = servisler.Gorevler.GetAll();
/// </code>
/// Böylece arayüz veri erişim katmanını tanımak zorunda kalmaz ve her işlem temiz bir bağlamla başlar.
/// </summary>
public sealed class SmartPlanServisleri : IDisposable
{
    private readonly SmartPlanDbContext _context;

    public SmartPlanServisleri()
    {
        _context = new SmartPlanDbContext();

        var kategoriRepository = new EfRepository<Kategori>(_context);
        var gorevRepository = new EfRepository<Gorev>(_context);
        var aliskanlikRepository = new EfRepository<Aliskanlik>(_context);
        var kayitRepository = new EfRepository<AliskanlikKaydi>(_context);
        var planRepository = new EfRepository<PlanOgesi>(_context);

        Kategoriler = new KategoriService(kategoriRepository);
        Gorevler = new GorevService(gorevRepository, kategoriRepository);
        Aliskanliklar = new AliskanlikService(aliskanlikRepository, kayitRepository);
        Plan = new PlanService(planRepository, gorevRepository);
        Raporlar = new RaporService(gorevRepository, planRepository, aliskanlikRepository, kayitRepository);
    }

    public IKategoriService Kategoriler { get; }

    public IGorevService Gorevler { get; }

    public IAliskanlikService Aliskanliklar { get; }

    public IPlanService Plan { get; }

    public IRaporService Raporlar { get; }

    /// <summary>
    /// Veritabanı yoksa oluşturur, bekleyen migration'ları uygular. Uygulama açılırken bir kez çağrılır.
    /// </summary>
    public static void VeritabaniniHazirla()
    {
        using var context = new SmartPlanDbContext();
        context.Database.Migrate();
    }

    public void Dispose() => _context.Dispose();
}
