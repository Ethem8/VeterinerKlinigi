using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Entities.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.DataAccess.Context
{
    /// <summary>
    /// Uygulamanın SQLite veritabanıyla konuşan EF Core bağlamı.
    /// Her DbSet bir tabloya karşılık gelir.
    /// </summary>
    public class KlinikDbContext : DbContext
    {
        public KlinikDbContext()
        {
        }

        /// <summary>Testlerde veya farklı bir bağlantıyla kullanmak için.</summary>
        public KlinikDbContext(DbContextOptions<KlinikDbContext> options) : base(options)
        {
        }

        public DbSet<Sahip> Sahipler { get; set; }
        public DbSet<Hayvan> Hayvanlar { get; set; }
        public DbSet<Tur> Turler { get; set; }
        public DbSet<Irk> Irklar { get; set; }
        public DbSet<Veteriner> Veterinerler { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<Muayene> Muayeneler { get; set; }
        public DbSet<Ilac> Ilaclar { get; set; }
        public DbSet<ReceteKalemi> ReceteKalemleri { get; set; }
        public DbSet<Asi> Asilar { get; set; }
        public DbSet<AsiKaydi> AsiKayitlari { get; set; }

        /// <summary>
        /// Veritabanı dosyası: %LocalAppData%\VeterinerKlinigi\klinik.db
        /// Kullanıcı klasöründe olduğu için kurulum ve yazma izni gerektirmez.
        /// </summary>
        public static string VeritabaniYolu
        {
            get
            {
                string klasor = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "VeterinerKlinigi");
                Directory.CreateDirectory(klasor);
                return Path.Combine(klasor, "klinik.db");
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Dışarıdan seçenek verilmediyse varsayılan SQLite dosyası kullanılır.
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=" + VeritabaniYolu);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurations klasöründeki tüm IEntityTypeConfiguration sınıflarını otomatik uygular.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(KlinikDbContext).Assembly);
        }

        /// <summary>
        /// Kaydetmeden önce oluşturulma/güncellenme tarihlerini otomatik doldurur.
        /// Böylece her serviste bu kodu tekrar yazmak gerekmez.
        /// </summary>
        public override int SaveChanges()
        {
            TarihleriGuncelle();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            TarihleriGuncelle();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void TarihleriGuncelle()
        {
            DateTime simdi = DateTime.Now;
            foreach (var kayit in ChangeTracker.Entries<BaseEntity>())
            {
                if (kayit.State == EntityState.Added)
                {
                    kayit.Entity.OlusturulmaTarihi = simdi;
                }
                else if (kayit.State == EntityState.Modified)
                {
                    kayit.Entity.GuncellenmeTarihi = simdi;
                }
            }
        }
    }
}
