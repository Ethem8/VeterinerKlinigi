using System.ComponentModel;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>
    /// Sahipler listesinde bir satır. Grid sütun başlıkları DisplayName'den gelir;
    /// Browsable(false) olan alanlar listede görünmez.
    /// </summary>
    public class SahipSatiri
    {
        public SahipSatiri(Sahip sahip)
        {
            Kaynak = sahip;
            Id = sahip.Id;
            Ad = sahip.Ad;
            Soyad = sahip.Soyad;
            Telefon = sahip.Telefon;
            Eposta = sahip.Eposta;
            Adres = sahip.Adres;
            HayvanSayisi = sahip.Hayvanlar.Count;
        }

        [Browsable(false)]
        public Sahip Kaynak { get; }

        [DisplayName("No")]
        public int Id { get; }

        [DisplayName("Adı")]
        public string Ad { get; }

        [DisplayName("Soyadı")]
        public string Soyad { get; }

        [DisplayName("Telefon")]
        public string Telefon { get; }

        [DisplayName("E-posta")]
        public string Eposta { get; }

        [DisplayName("Adres")]
        public string Adres { get; }

        [DisplayName("Hayvan Sayısı")]
        public int HayvanSayisi { get; }
    }
}
