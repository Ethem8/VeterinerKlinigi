using System.ComponentModel;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>Veterinerler listesinde bir satır.</summary>
    public class VeterinerSatiri
    {
        public VeterinerSatiri(Veteriner veteriner)
        {
            Kaynak = veteriner;
            Id = veteriner.Id;
            Ad = veteriner.Ad;
            Soyad = veteriner.Soyad;
            Telefon = veteriner.Telefon;
            Eposta = veteriner.Eposta;
            DiplomaNo = veteriner.DiplomaNo;
            Uzmanlik = veteriner.UzmanlikAlani;
        }

        [Browsable(false)]
        public Veteriner Kaynak { get; }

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

        [DisplayName("Diploma No")]
        public string DiplomaNo { get; }

        [DisplayName("Uzmanlık Alanı")]
        public string Uzmanlik { get; }
    }
}
