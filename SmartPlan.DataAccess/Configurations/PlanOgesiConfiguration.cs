using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess.Configurations;

public class PlanOgesiConfiguration : IEntityTypeConfiguration<PlanOgesi>
{
    public void Configure(EntityTypeBuilder<PlanOgesi> builder)
    {
        builder.ToTable("PlanOgeleri", t =>
            t.HasCheckConstraint("CK_PlanOgeleri_Zaman", "[Bitis] > [Baslangic]"));

        builder.Property(p => p.Baslik).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Notlar).HasMaxLength(1000);

        // Görev silinirse takvimdeki öğe kalır, görev bağlantısı kalkar.
        builder.HasOne(p => p.Gorev)
            .WithMany(g => g.PlanOgeleri)
            .HasForeignKey(p => p.GorevId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(p => p.Baslangic);
    }
}
