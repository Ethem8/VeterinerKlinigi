using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;

namespace VeterinerKlinigi.UI.Raporlar
{
    /// <summary>
    /// Tek bir muayenenin çıktısı: hasta ve sahip bilgileri, muayene notları ve reçete tablosu.
    /// Hasta sahibine verilebilir.
    /// </summary>
    public class MuayeneRaporu : RaporTemeli
    {
        public MuayeneRaporu(Muayene muayene)
            : base("Muayene ve Reçete", muayene.Tarih.ToString("dd.MM.yyyy HH:mm") + "  ·  Veteriner: " + muayene.Veteriner?.AdSoyad)
        {
            float y = RaporBasligi.HeightF;
            Hayvan hasta = muayene.Hayvan;
            string hastaBilgisi = hasta?.Ad + (hasta?.Tur != null ? " · " + hasta.Tur.Ad : string.Empty)
                                  + (hasta?.Irk != null ? " / " + hasta.Irk.Ad : string.Empty);

            y = BilgiSatiri("Hasta", hastaBilgisi, y);
            y = BilgiSatiri("Sahibi", hasta?.Sahip?.AdSoyad + (string.IsNullOrEmpty(hasta?.Sahip?.Telefon) ? "" : " · " + hasta.Sahip.Telefon), y);
            y += 8;
            y = BilgiSatiri("Şikayet", muayene.Sikayet, y);
            y = BilgiSatiri("Bulgular", muayene.Bulgular, y);
            y = BilgiSatiri("Tanı", muayene.Tani, y);
            y = BilgiSatiri("Tedavi", muayene.Tedavi, y);
            y += 10;
            RaporBasligi.Controls.Add(Etiket(muayene.ReceteKalemleri.Count > 0 ? "Reçete" : "Reçete yazılmadı.",
                                             0, y, SayfaGenisligi, 22, 11F, true, AnaRenk));
            RaporBasligi.HeightF = y + 28;

            List<ReceteSatiri> recete = muayene.ReceteKalemleri
                .Select(k => new ReceteSatiri(k.IlacId, k.Ilac?.Ad, k.Ilac?.Birim ?? default, k.Miktar, k.Doz, k.BirimFiyat))
                .ToList();

            if (recete.Count > 0)
            {
                TabloOlustur(
                    new RaporSutunu("İlaç", nameof(ReceteSatiri.Ilac), 2f),
                    new RaporSutunu("Miktar", nameof(ReceteSatiri.Miktar), 0.7f, null, TextAlignment.MiddleRight),
                    new RaporSutunu("Birim", nameof(ReceteSatiri.Birim), 0.7f),
                    new RaporSutunu("Kullanım", nameof(ReceteSatiri.Doz), 2.2f),
                    RaporSutunu.Para("Birim Fiyat", nameof(ReceteSatiri.BirimFiyat), 1f),
                    RaporSutunu.Para("Tutar", nameof(ReceteSatiri.Tutar), 1f));
                DataSource = recete;
            }
            else
            {
                // Veri kaynağı yoksa detay bandı bir kez basılır; boş kalması için yüksekliği sıfır.
                DataSource = new List<ReceteSatiri>();
            }

            OzetSatiriEkle("Muayene ücreti: " + muayene.Ucret.ToString("N2") + " ₺  ·  İlaçlar: " +
                           recete.Sum(r => r.Tutar).ToString("N2") + " ₺", false);
            OzetSatiriEkle("Toplam: " + muayene.ToplamTutar.ToString("N2") + " ₺", true);
        }

        /// <summary>Sol tarafta kalın başlık, sağda (gerekirse çok satırlı) değer.</summary>
        private float BilgiSatiri(string baslik, string deger, float y)
        {
            if (string.IsNullOrWhiteSpace(deger))
            {
                return y;
            }

            RaporBasligi.Controls.Add(Etiket(baslik + ":", 0, y, 90, 20, 9.5F, true, Color.Black));
            XRLabel degerEtiketi = Etiket(deger.Trim(), 95, y, SayfaGenisligi - 95, 20, 9.5F, false, Color.Black);
            degerEtiketi.Multiline = true;
            RaporBasligi.Controls.Add(degerEtiketi);
            int satirSayisi = Math.Max(1, (deger.Length / 95) + deger.Count(c => c == '\n') + 1);
            return y + 20 * satirSayisi + 2;
        }
    }
}
