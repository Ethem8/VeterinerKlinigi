using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>
    /// Takvimde (SchedulerControl) gösterilen bir randevu. DevExpress takvimi bu sınıfın
    /// alanlarını "mapping" ile okur: Baslangic, Bitis, Konu, Aciklama, VeterinerId.
    /// </summary>
    public class TakvimOgesi
    {
        public TakvimOgesi(Randevu randevu)
        {
            Id = randevu.Id;
            Baslangic = randevu.BaslangicZamani;
            Bitis = randevu.BitisZamani;
            VeterinerId = randevu.VeterinerId;
            Durum = (int)randevu.Durum;

            string sahip = randevu.Hayvan?.Sahip != null ? " · " + randevu.Hayvan.Sahip.AdSoyad : string.Empty;
            string tur = randevu.Hayvan?.Tur != null ? " (" + randevu.Hayvan.Tur.Ad + ")" : string.Empty;
            Konu = randevu.Hayvan?.Ad + tur + sahip;
            Aciklama = randevu.Neden + "  [" + RandevuSatiri.DurumMetni(randevu.Durum) + "]";
        }

        public int Id { get; }
        public DateTime Baslangic { get; }
        public DateTime Bitis { get; }
        public string Konu { get; }
        public string Aciklama { get; }
        public int VeterinerId { get; }
        public int Durum { get; }
    }

    /// <summary>Takvimde bir sütun (kaynak): veteriner.</summary>
    public class TakvimKaynagi
    {
        public TakvimKaynagi(int id, string ad)
        {
            Id = id;
            Ad = ad;
        }

        public int Id { get; }
        public string Ad { get; }
    }
}
