using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.DataAccess.Configurations
{
    public class RandevuConfiguration : BaseEntityConfiguration<Randevu>
    {
        protected override void Yapilandir(EntityTypeBuilder<Randevu> builder)
        {
            builder.ToTable("Randevular");

            builder.Property(r => r.BaslangicZamani).IsRequired();
            builder.Property(r => r.Neden).HasMaxLength(250);
            builder.Property(r => r.Durum).HasConversion<int>();

            builder.HasOne(r => r.Hayvan)
                   .WithMany(h => h.Randevular)
                   .HasForeignKey(r => r.HayvanId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Veteriner)
                   .WithMany(v => v.Randevular)
                   .HasForeignKey(r => r.VeterinerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Takvim ve çakışma kontrolü hekim + tarih ile sorgulanır.
            builder.HasIndex(r => new { r.VeterinerId, r.BaslangicZamani });
        }
    }

    public class MuayeneConfiguration : BaseEntityConfiguration<Muayene>
    {
        protected override void Yapilandir(EntityTypeBuilder<Muayene> builder)
        {
            builder.ToTable("Muayeneler");

            builder.Property(m => m.Sikayet).HasMaxLength(1000);
            builder.Property(m => m.Bulgular).HasMaxLength(2000);
            builder.Property(m => m.Tani).HasMaxLength(500);
            builder.Property(m => m.Tedavi).HasMaxLength(1000);
            builder.Property(m => m.YapayZekaOzeti).HasMaxLength(4000);
            builder.Property(m => m.Ucret).HasPrecision(10, 2);

            builder.HasOne(m => m.Hayvan)
                   .WithMany(h => h.Muayeneler)
                   .HasForeignKey(m => m.HayvanId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Veteriner)
                   .WithMany(v => v.Muayeneler)
                   .HasForeignKey(m => m.VeterinerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Bir randevudan en fazla bir muayene çıkar (bire-bir, isteğe bağlı).
            builder.HasOne(m => m.Randevu)
                   .WithOne(r => r.Muayene)
                   .HasForeignKey<Muayene>(m => m.RandevuId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(m => new { m.HayvanId, m.Tarih });
        }
    }

    public class IlacConfiguration : BaseEntityConfiguration<Ilac>
    {
        protected override void Yapilandir(EntityTypeBuilder<Ilac> builder)
        {
            builder.ToTable("Ilaclar");

            builder.Property(i => i.Ad).IsRequired().HasMaxLength(100);
            builder.Property(i => i.EtkenMadde).HasMaxLength(100);
            builder.Property(i => i.Birim).HasConversion<int>();
            builder.Property(i => i.BirimFiyat).HasPrecision(10, 2);

            builder.HasIndex(i => i.Ad);
        }
    }

    public class ReceteKalemiConfiguration : BaseEntityConfiguration<ReceteKalemi>
    {
        protected override void Yapilandir(EntityTypeBuilder<ReceteKalemi> builder)
        {
            builder.ToTable("ReceteKalemleri");

            builder.Property(k => k.Doz).HasMaxLength(200);
            builder.Property(k => k.BirimFiyat).HasPrecision(10, 2);

            // Muayene silinirse reçetesi de silinir; ilaç ise reçetede kullanıldıysa silinemez.
            builder.HasOne(k => k.Muayene)
                   .WithMany(m => m.ReceteKalemleri)
                   .HasForeignKey(k => k.MuayeneId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(k => k.Ilac)
                   .WithMany(i => i.ReceteKalemleri)
                   .HasForeignKey(k => k.IlacId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class AsiConfiguration : BaseEntityConfiguration<Asi>
    {
        protected override void Yapilandir(EntityTypeBuilder<Asi> builder)
        {
            builder.ToTable("Asilar");

            builder.Property(a => a.Ad).IsRequired().HasMaxLength(100);

            builder.HasOne(a => a.Tur)
                   .WithMany()
                   .HasForeignKey(a => a.TurId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class AsiKaydiConfiguration : BaseEntityConfiguration<AsiKaydi>
    {
        protected override void Yapilandir(EntityTypeBuilder<AsiKaydi> builder)
        {
            builder.ToTable("AsiKayitlari");

            builder.Property(k => k.SeriNo).HasMaxLength(50);

            builder.HasOne(k => k.Hayvan)
                   .WithMany(h => h.AsiKayitlari)
                   .HasForeignKey(k => k.HayvanId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(k => k.Asi)
                   .WithMany(a => a.AsiKayitlari)
                   .HasForeignKey(k => k.AsiId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(k => k.Veteriner)
                   .WithMany()
                   .HasForeignKey(k => k.VeterinerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // "Yaklaşan aşılar" listesi sonraki tarihe göre sorgulanır.
            builder.HasIndex(k => k.SonrakiTarih);
        }
    }
}
