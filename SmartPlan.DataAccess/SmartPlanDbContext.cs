using Microsoft.EntityFrameworkCore;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess;

public class SmartPlanDbContext : DbContext
{
    public SmartPlanDbContext()
    {
    }

    public SmartPlanDbContext(DbContextOptions<SmartPlanDbContext> options)
        : base(options)
    {
    }

    public DbSet<Gorev> Gorevler => Set<Gorev>();

    public DbSet<Kategori> Kategoriler => Set<Kategori>();

    public DbSet<Aliskanlik> Aliskanliklar => Set<Aliskanlik>();

    public DbSet<AliskanlikKaydi> AliskanlikKayitlari => Set<AliskanlikKaydi>();

    public DbSet<PlanOgesi> PlanOgeleri => Set<PlanOgesi>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(VeritabaniAyarlari.BaglantiCumlesi);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmartPlanDbContext).Assembly);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        TarihleriGuncelle();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        TarihleriGuncelle();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// Yeni kayıtlara oluşturma tarihini, değişen kayıtlara güncelleme tarihini yazar.
    /// </summary>
    private void TarihleriGuncelle()
    {
        var simdi = DateTime.Now;

        foreach (var kayit in ChangeTracker.Entries<BaseEntity>())
        {
            if (kayit.State == EntityState.Added)
            {
                kayit.Entity.OlusturmaTarihi = simdi;
            }
            else if (kayit.State == EntityState.Modified)
            {
                kayit.Entity.GuncellemeTarihi = simdi;
                kayit.Property(e => e.OlusturmaTarihi).IsModified = false;
            }
        }
    }
}
