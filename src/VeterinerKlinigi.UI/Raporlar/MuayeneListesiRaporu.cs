using VeterinerKlinigi.UI.Modeller;

namespace VeterinerKlinigi.UI.Raporlar
{
    /// <summary>Tarih aralığındaki muayeneler ve ciro özeti.</summary>
    public class MuayeneListesiRaporu : RaporTemeli
    {
        public MuayeneListesiRaporu(DateTime baslangic, DateTime bitis, List<MuayeneListeSatiri> muayeneler)
            : base("Muayene ve Ciro Raporu", baslangic.ToString("dd.MM.yyyy") + " – " + bitis.ToString("dd.MM.yyyy"))
        {
            TabloOlustur(
                new RaporSutunu("Tarih", nameof(MuayeneListeSatiri.Tarih), 1.3f, "{0:dd.MM.yyyy HH:mm}"),
                new RaporSutunu("Hasta", nameof(MuayeneListeSatiri.Hasta), 1.5f),
                new RaporSutunu("Sahibi", nameof(MuayeneListeSatiri.Sahip), 1.4f),
                new RaporSutunu("Veteriner", nameof(MuayeneListeSatiri.Veteriner), 1.4f),
                new RaporSutunu("Tanı", nameof(MuayeneListeSatiri.Tani), 1.8f),
                RaporSutunu.Para("Muayene", nameof(MuayeneListeSatiri.Ucret), 1f),
                RaporSutunu.Para("İlaç", nameof(MuayeneListeSatiri.IlacTutari), 0.9f),
                RaporSutunu.Para("Toplam", nameof(MuayeneListeSatiri.Toplam), 1f));

            DataSource = muayeneler;
            OzetSatiriEkle(muayeneler.Count + " muayene  ·  Muayene ücretleri: " + muayeneler.Sum(m => m.Ucret).ToString("N2") +
                           " ₺  ·  İlaç: " + muayeneler.Sum(m => m.IlacTutari).ToString("N2") + " ₺", false);
            OzetSatiriEkle("Toplam ciro: " + muayeneler.Sum(m => m.Toplam).ToString("N2") + " ₺", true);
        }
    }
}
