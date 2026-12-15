using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartPlan.Entities;

namespace SmartPlan.DataAccess.Configurations;

public class AliskanlikKaydiConfiguration : IEntityTypeConfiguration<AliskanlikKaydi>
{
    public void Configure(EntityTypeBuilder<AliskanlikKaydi> builder)
    {
        builder.ToTable("AliskanlikKayitlari");

        builder.Property(k => k.Not).HasMaxLength(500);

        // Alışkanlık silinirse kayıtları da silinir.
        builder.HasOne(k => k.Aliskanlik)
            .WithMany(a => a.Kayitlar)
            .HasForeignKey(k => k.AliskanlikId)
            .OnDelete(DeleteBehavior.Cascade);

        // Aynı alışkanlık aynı gün iki kez işaretlenemez.
        builder.HasIndex(k => new { k.AliskanlikId, k.Tarih }).IsUnique();
    }
}
