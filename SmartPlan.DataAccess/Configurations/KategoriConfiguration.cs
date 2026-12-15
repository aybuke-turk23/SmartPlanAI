using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess.Configurations;

public class KategoriConfiguration : IEntityTypeConfiguration<Kategori>
{
    public void Configure(EntityTypeBuilder<Kategori> builder)
    {
        builder.ToTable("Kategoriler");

        builder.Property(k => k.Ad).IsRequired().HasMaxLength(100);
        builder.Property(k => k.Renk).HasMaxLength(7);
        builder.Property(k => k.Aciklama).HasMaxLength(500);

        builder.HasIndex(k => k.Ad).IsUnique();

        // Uygulama ilk açıldığında hazır gelen kategoriler.
        var tarih = new DateTime(2026, 12, 15);
        builder.HasData(
            new Kategori { Id = 1, Ad = "İş", Renk = "#1E88E5", OlusturmaTarihi = tarih },
            new Kategori { Id = 2, Ad = "Okul", Renk = "#8E24AA", OlusturmaTarihi = tarih },
            new Kategori { Id = 3, Ad = "Kişisel", Renk = "#43A047", OlusturmaTarihi = tarih },
            new Kategori { Id = 4, Ad = "Sağlık", Renk = "#E53935", OlusturmaTarihi = tarih });
    }
}
