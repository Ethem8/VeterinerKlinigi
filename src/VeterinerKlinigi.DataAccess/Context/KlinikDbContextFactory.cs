using Microsoft.EntityFrameworkCore.Design;

namespace VeterinerKlinigi.DataAccess.Context
{
    /// <summary>
    /// Visual Studio'daki Add-Migration / Update-Database komutları (tasarım zamanı)
    /// DbContext'i bu sınıf üzerinden oluşturur.
    /// </summary>
    public class KlinikDbContextFactory : IDesignTimeDbContextFactory<KlinikDbContext>
    {
        public KlinikDbContext CreateDbContext(string[] args)
        {
            // Parametresiz kurucu, OnConfiguring içinde varsayılan SQLite dosyasını kullanır.
            return new KlinikDbContext();
        }
    }
}
