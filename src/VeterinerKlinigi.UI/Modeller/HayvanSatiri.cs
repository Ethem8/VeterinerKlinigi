using System.ComponentModel;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>Hastalar listesinde bir satır (Türkçe sütun başlıklarıyla).</summary>
    public class HayvanSatiri
    {
        public HayvanSatiri(Hayvan hayvan)
        {
            Kaynak = hayvan;
            Id = hayvan.Id;
            Ad = hayvan.Ad;
            Tur = hayvan.Tur?.Ad;
            Irk = hayvan.Irk != null ? hayvan.Irk.Ad : "-";
            Cinsiyet = CinsiyetMetni(hayvan.Cinsiyet);
            Yas = hayvan.Yas;
            Kilo = hayvan.KiloKg;
            Sahip = hayvan.Sahip?.AdSoyad;
            Telefon = hayvan.Sahip?.Telefon;
            Mikrocip = hayvan.MikrocipNo;
        }

        [Browsable(false)]
        public Hayvan Kaynak { get; }

        [DisplayName("No")]
        public int Id { get; }

        [DisplayName("Adı")]
        public string Ad { get; }

        [DisplayName("Türü")]
        public string Tur { get; }

        [DisplayName("Irkı")]
        public string Irk { get; }

        [DisplayName("Cinsiyeti")]
        public string Cinsiyet { get; }

        [DisplayName("Yaşı")]
        public string Yas { get; }

        [DisplayName("Kilo (kg)")]
        public decimal? Kilo { get; }

        [DisplayName("Sahibi")]
        public string Sahip { get; }

        [DisplayName("Sahip Telefonu")]
        public string Telefon { get; }

        [DisplayName("Mikroçip")]
        public string Mikrocip { get; }

        /// <summary>Enum adları Türkçe karakter içeremediği için ekranda gösterilecek metin.</summary>
        public static string CinsiyetMetni(Cinsiyet cinsiyet)
        {
            switch (cinsiyet)
            {
                case Entities.Enums.Cinsiyet.Erkek: return "Erkek";
                case Entities.Enums.Cinsiyet.Disi: return "Dişi";
                default: return "Belirsiz";
            }
        }
    }
}
