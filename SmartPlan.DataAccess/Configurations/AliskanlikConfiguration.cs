using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess.Configurations;

public class AliskanlikConfiguration : IEntityTypeConfiguration<Aliskanlik>
{
    public void Configure(EntityTypeBuilder<Aliskanlik> builder)
    {
        builder.ToTable("Aliskanliklar", t =>
            t.HasCheckConstraint("CK_Aliskanliklar_HaftalikHedef", "[HaftalikHedef] BETWEEN 1 AND 7"));

        builder.Property(a => a.Ad).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Aciklama).HasMaxLength(1000);
    }
}
