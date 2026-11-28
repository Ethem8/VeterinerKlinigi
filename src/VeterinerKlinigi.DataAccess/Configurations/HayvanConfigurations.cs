using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.DataAccess.Configurations
{
    public class TurConfiguration : BaseEntityConfiguration<Tur>
    {
        protected override void Yapilandir(EntityTypeBuilder<Tur> builder)
        {
            builder.ToTable("Turler");
            builder.Property(t => t.Ad).IsRequired().HasMaxLength(50);
            builder.HasIndex(t => t.Ad).IsUnique();
        }
    }

    public class IrkConfiguration : BaseEntityConfiguration<Irk>
    {
        protected override void Yapilandir(EntityTypeBuilder<Irk> builder)
        {
            builder.ToTable("Irklar");
            builder.Property(i => i.Ad).IsRequired().HasMaxLength(50);

            builder.HasOne(i => i.Tur)
                   .WithMany(t => t.Irklar)
                   .HasForeignKey(i => i.TurId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Aynı türde aynı isimde iki ırk olamaz.
            builder.HasIndex(i => new { i.TurId, i.Ad }).IsUnique();
        }
    }

    public class HayvanConfiguration : BaseEntityConfiguration<Hayvan>
    {
        protected override void Yapilandir(EntityTypeBuilder<Hayvan> builder)
        {
            builder.ToTable("Hayvanlar");

            builder.Property(h => h.Ad).IsRequired().HasMaxLength(50);
            builder.Property(h => h.Cinsiyet).HasConversion<int>();
            builder.Property(h => h.KiloKg).HasPrecision(6, 2);
            builder.Property(h => h.MikrocipNo).HasMaxLength(15);
            builder.Property(h => h.Notlar).HasMaxLength(1000);

            // Bir sahip silinmek istendiğinde hayvanları varsa engellenir (veri kaybı olmasın).
            builder.HasOne(h => h.Sahip)
                   .WithMany(s => s.Hayvanlar)
                   .HasForeignKey(h => h.SahipId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Tur)
                   .WithMany()
                   .HasForeignKey(h => h.TurId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Irk)
                   .WithMany()
                   .HasForeignKey(h => h.IrkId)
                   .OnDelete(DeleteBehavior.SetNull);

            // Mikroçip numarası girildiyse benzersiz olmalı.
            builder.HasIndex(h => h.MikrocipNo).IsUnique().HasFilter("MikrocipNo IS NOT NULL");
        }
    }
}
