using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SmartPlan.DataAccess;

/// <summary>
/// "dotnet ef" komutlarının (migration ekleme, veritabanı güncelleme) context'i oluşturmak için kullandığı sınıf.
/// Uygulama çalışırken kullanılmaz.
/// </summary>
public class SmartPlanDbContextFactory : IDesignTimeDbContextFactory<SmartPlanDbContext>
{
    public SmartPlanDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SmartPlanDbContext>()
            .UseSqlServer(VeritabaniAyarlari.BaglantiCumlesi)
            .Options;

        return new SmartPlanDbContext(options);
    }
}
