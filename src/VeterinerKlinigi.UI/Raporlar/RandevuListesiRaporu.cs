using DevExpress.XtraPrinting;
using VeterinerKlinigi.UI.Modeller;

namespace VeterinerKlinigi.UI.Raporlar
{
    /// <summary>Seçilen günün randevu listesi (resepsiyon için çıktı).</summary>
    public class RandevuListesiRaporu : RaporTemeli
    {
        public RandevuListesiRaporu(DateTime gun, List<GunlukRandevuSatiri> randevular)
            : base("Günlük Randevu Listesi",
                   gun.ToString("d MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR")))
        {
            TabloOlustur(
                new RaporSutunu("Saat", nameof(GunlukRandevuSatiri.Saat), 1.1f),
                new RaporSutunu("Hasta", nameof(GunlukRandevuSatiri.Hasta), 1.6f),
                new RaporSutunu("Sahibi", nameof(GunlukRandevuSatiri.Sahip), 1.5f),
                new RaporSutunu("Telefon", nameof(GunlukRandevuSatiri.Telefon), 1.2f),
                new RaporSutunu("Veteriner", nameof(GunlukRandevuSatiri.Veteriner), 1.4f),
                new RaporSutunu("Neden", nameof(GunlukRandevuSatiri.Neden), 2f),
                new RaporSutunu("Durum", nameof(GunlukRandevuSatiri.Durum), 1.1f, null, TextAlignment.MiddleCenter));

            DataSource = randevular;
            OzetSatiriEkle("Toplam " + randevular.Count + " randevu", true);
        }
    }
}
