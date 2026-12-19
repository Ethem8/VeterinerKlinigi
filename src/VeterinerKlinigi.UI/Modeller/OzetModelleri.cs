using System.ComponentModel;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>Günün randevuları (ana sayfa ve günlük randevu raporu) için bir satır.</summary>
    public class GunlukRandevuSatiri
    {
        public GunlukRandevuSatiri(Randevu randevu)
        {
            Saat = randevu.BaslangicZamani.ToString("HH:mm") + " - " + randevu.BitisZamani.ToString("HH:mm");
            Hasta = randevu.Hayvan?.Ad + (randevu.Hayvan?.Tur != null ? " (" + randevu.Hayvan.Tur.Ad + ")" : string.Empty);
            Sahip = randevu.Hayvan?.Sahip?.AdSoyad;
            Telefon = randevu.Hayvan?.Sahip?.Telefon;
            Veteriner = randevu.Veteriner?.AdSoyad;
            Neden = randevu.Neden;
            Durum = RandevuSatiri.DurumMetni(randevu.Durum);
        }

        [DisplayName("Saat")]
        public string Saat { get; }

        [DisplayName("Hasta")]
        public string Hasta { get; }

        [DisplayName("Sahibi")]
        public string Sahip { get; }

        [DisplayName("Telefon")]
        public string Telefon { get; }

        [DisplayName("Veteriner")]
        public string Veteriner { get; }

        [DisplayName("Neden")]
        public string Neden { get; }

        [DisplayName("Durum")]
        public string Durum { get; }
    }

    /// <summary>Ana sayfadaki "stokta dikkat" listesi için kısa ilaç satırı.</summary>
    public class StokUyariSatiri
    {
        public StokUyariSatiri(IlacSatiri ilac)
        {
            Ilac = ilac.Ad;
            Stok = ilac.Stok + " " + ilac.Birim;
            KritikSeviye = ilac.KritikSeviye;
            Skt = ilac.Skt;
            Durum = ilac.Durum;
        }

        [DisplayName("İlaç")]
        public string Ilac { get; }

        [DisplayName("Stok")]
        public string Stok { get; }

        [DisplayName("Kritik Seviye")]
        public int KritikSeviye { get; }

        [DisplayName("Son Kullanma")]
        public DateTime? Skt { get; }

        [DisplayName("Durum")]
        public string Durum { get; }
    }
}
