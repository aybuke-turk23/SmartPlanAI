using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess.Configurations;

public class GorevConfiguration : IEntityTypeConfiguration<Gorev>
{
    public void Configure(EntityTypeBuilder<Gorev> builder)
    {
        builder.ToTable("Gorevler", t =>
            t.HasCheckConstraint("CK_Gorevler_TahminiSure", "[TahminiSureDakika] IS NULL OR [TahminiSureDakika] > 0"));

        builder.Property(g => g.Baslik).IsRequired().HasMaxLength(200);
        builder.Property(g => g.Aciklama).HasMaxLength(2000);

        // Kategori silinirse görev silinmez, kategorisiz kalır.
        builder.HasOne(g => g.Kategori)
            .WithMany(k => k.Gorevler)
            .HasForeignKey(g => g.KategoriId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(g => g.Durum);
        builder.HasIndex(g => g.SonTarih);
    }
}
