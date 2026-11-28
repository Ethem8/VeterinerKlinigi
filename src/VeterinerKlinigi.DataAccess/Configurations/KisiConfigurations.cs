using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.DataAccess.Configurations
{
    public class SahipConfiguration : BaseEntityConfiguration<Sahip>
    {
        protected override void Yapilandir(EntityTypeBuilder<Sahip> builder)
        {
            builder.ToTable("Sahipler");

            builder.Property(s => s.Ad).IsRequired().HasMaxLength(50);
            builder.Property(s => s.Soyad).IsRequired().HasMaxLength(50);
            builder.Property(s => s.Telefon).IsRequired().HasMaxLength(11);
            builder.Property(s => s.Eposta).HasMaxLength(100);
            builder.Property(s => s.Adres).HasMaxLength(250);
            builder.Property(s => s.Notlar).HasMaxLength(500);

            // Aynı telefon numarası iki aktif sahipte olamaz.
            builder.HasIndex(s => s.Telefon).IsUnique().HasFilter("AktifMi = 1");
            builder.HasIndex(s => new { s.Soyad, s.Ad });
        }
    }

    public class VeterinerConfiguration : BaseEntityConfiguration<Veteriner>
    {
        protected override void Yapilandir(EntityTypeBuilder<Veteriner> builder)
        {
            builder.ToTable("Veterinerler");

            builder.Property(v => v.Ad).IsRequired().HasMaxLength(50);
            builder.Property(v => v.Soyad).IsRequired().HasMaxLength(50);
            builder.Property(v => v.Telefon).IsRequired().HasMaxLength(11);
            builder.Property(v => v.Eposta).HasMaxLength(100);
            builder.Property(v => v.UzmanlikAlani).HasMaxLength(100);
            builder.Property(v => v.DiplomaNo).IsRequired().HasMaxLength(30);

            builder.HasIndex(v => v.DiplomaNo).IsUnique();
        }
    }
}
