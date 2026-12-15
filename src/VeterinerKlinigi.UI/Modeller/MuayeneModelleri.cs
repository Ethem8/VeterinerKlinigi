using System.ComponentModel;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>Muayeneler listesinde bir satır.</summary>
    public class MuayeneListeSatiri
    {
        public MuayeneListeSatiri(Muayene muayene)
        {
            Id = muayene.Id;
            Tarih = muayene.Tarih;
            Hasta = muayene.Hayvan?.Ad + (muayene.Hayvan?.Tur != null ? " (" + muayene.Hayvan.Tur.Ad + ")" : string.Empty);
            Sahip = muayene.Hayvan?.Sahip?.AdSoyad;
            Veteriner = muayene.Veteriner?.AdSoyad;
            Sikayet = muayene.Sikayet;
            Tani = muayene.Tani;
            Ucret = muayene.Ucret;
            IlacTutari = muayene.ReceteKalemleri.Sum(k => k.Tutar);
            Toplam = muayene.ToplamTutar;
        }

        [Browsable(false)]
        public int Id { get; }

        [DisplayName("Tarih")]
        public DateTime Tarih { get; }

        [DisplayName("Hasta")]
        public string Hasta { get; }

        [DisplayName("Sahibi")]
        public string Sahip { get; }

        [DisplayName("Veteriner")]
        public string Veteriner { get; }

        [DisplayName("Şikayet")]
        public string Sikayet { get; }

        [DisplayName("Tanı")]
        public string Tani { get; }

        [DisplayName("Muayene Ücreti")]
        public decimal Ucret { get; }

        [DisplayName("İlaç Tutarı")]
        public decimal IlacTutari { get; }

        [DisplayName("Toplam (₺)")]
        public decimal Toplam { get; }
    }

    /// <summary>Muayene formundaki reçete listesinde bir ilaç satırı.</summary>
    public class ReceteSatiri
    {
        public ReceteSatiri(int ilacId, string ilac, IlacBirimi birim, int miktar, string doz, decimal birimFiyat)
        {
            IlacId = ilacId;
            Ilac = ilac;
            Miktar = miktar;
            Birim = BirimMetni(birim);
            Doz = doz;
            BirimFiyat = birimFiyat;
        }

        [Browsable(false)]
        public int IlacId { get; }

        [DisplayName("İlaç")]
        public string Ilac { get; }

        [DisplayName("Miktar")]
        public int Miktar { get; }

        [DisplayName("Birim")]
        public string Birim { get; }

        [DisplayName("Kullanım")]
        public string Doz { get; }

        [DisplayName("Birim Fiyat")]
        public decimal BirimFiyat { get; }

        [DisplayName("Tutar")]
        public decimal Tutar
        {
            get { return Miktar * BirimFiyat; }
        }

        public static string BirimMetni(IlacBirimi birim)
        {
            switch (birim)
            {
                case IlacBirimi.Kutu: return "kutu";
                case IlacBirimi.Ml: return "ml";
                case IlacBirimi.Tablet: return "tablet";
                case IlacBirimi.Doz: return "doz";
                default: return "adet";
            }
        }
    }
}
