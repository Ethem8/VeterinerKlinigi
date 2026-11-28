using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.DataAccess.Configurations
{
    /// <summary>
    /// Tüm tabloların ortak yapılandırması (generic soyut sınıf).
    /// Alt sınıflar sadece kendi tablosuna özgü ayarları <see cref="Yapilandir"/> içinde yapar.
    /// </summary>
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.OlusturulmaTarihi).IsRequired();

            // Soft delete: pasife alınmış kayıtlar sorgulara otomatik olarak gelmez.
            // Gerektiğinde IgnoreQueryFilters() ile görülebilir.
            builder.HasQueryFilter(e => e.AktifMi);

            Yapilandir(builder);
        }

        /// <summary>Tabloya özgü ayarlar (ad, uzunluklar, ilişkiler, indeksler).</summary>
        protected abstract void Yapilandir(EntityTypeBuilder<T> builder);
    }
}
