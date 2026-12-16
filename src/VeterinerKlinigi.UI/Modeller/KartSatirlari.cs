using System.ComponentModel;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>Hasta kartındaki "Randevular" sekmesinde bir satır.</summary>
    public class RandevuSatiri
    {
        public RandevuSatiri(Randevu randevu)
        {
            Tarih = randevu.BaslangicZamani;
            Sure = randevu.SureDakika + " dk";
            Neden = randevu.Neden;
            Veteriner = randevu.Veteriner?.AdSoyad;
            Durum = DurumMetni(randevu.Durum);
        }

        [DisplayName("Tarih / Saat")]
        public DateTime Tarih { get; }

        [DisplayName("Süre")]
        public string Sure { get; }

        [DisplayName("Neden")]
        public string Neden { get; }

        [DisplayName("Veteriner")]
        public string Veteriner { get; }

        [DisplayName("Durum")]
        public string Durum { get; }

        public static string DurumMetni(RandevuDurumu durum)
        {
            switch (durum)
            {
                case RandevuDurumu.Planlandi: return "Planlandı";
                case RandevuDurumu.Geldi: return "Geldi";
                case RandevuDurumu.Tamamlandi: return "Tamamlandı";
                case RandevuDurumu.IptalEdildi: return "İptal edildi";
                case RandevuDurumu.Gelmedi: return "Gelmedi";
                default: return durum.ToString();
            }
        }
    }

    /// <summary>Hasta kartındaki "Muayeneler" sekmesinde bir satır.</summary>
    public class MuayeneSatiri
    {
        public MuayeneSatiri(Muayene muayene)
        {
            Tarih = muayene.Tarih;
            Veteriner = muayene.Veteriner?.AdSoyad;
            Sikayet = muayene.Sikayet;
            Tani = muayene.Tani;
            Tedavi = muayene.Tedavi;
            Ucret = muayene.Ucret;
            YapayZekaOzeti = muayene.YapayZekaOzeti;
        }

        [DisplayName("Tarih")]
        public DateTime Tarih { get; }

        [DisplayName("Veteriner")]
        public string Veteriner { get; }

        [DisplayName("Şikayet")]
        public string Sikayet { get; }

        [DisplayName("Tanı")]
        public string Tani { get; }

        [DisplayName("Tedavi")]
        public string Tedavi { get; }

        [DisplayName("Ücret (₺)")]
        public decimal Ucret { get; }

        [DisplayName("Yapay Zeka Özeti")]
        public string YapayZekaOzeti { get; }
    }

    /// <summary>Hasta kartındaki "Aşılar" sekmesinde bir satır.</summary>
    public class AsiSatiri
    {
        public AsiSatiri(AsiKaydi kayit)
        {
            Asi = kayit.Asi?.Ad;
            UygulamaTarihi = kayit.UygulamaTarihi;
            SonrakiTarih = kayit.SonrakiTarih;
            Durum = kayit.GecikmisMi ? "Gecikmiş!" : (kayit.SonrakiTarih.HasValue ? "Zamanında" : "-");
        }

        [DisplayName("Aşı")]
        public string Asi { get; }

        [DisplayName("Uygulama Tarihi")]
        public DateTime UygulamaTarihi { get; }

        [DisplayName("Sonraki Doz")]
        public DateTime? SonrakiTarih { get; }

        [DisplayName("Durum")]
        public string Durum { get; }
    }
}
