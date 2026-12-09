using System.ComponentModel;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>Tanımlar ekranında bir tür veya ırk satırı.</summary>
    public class TanimSatiri
    {
        public TanimSatiri(int id, string ad, int hayvanSayisi, DateTime olusturulmaTarihi)
        {
            Id = id;
            Ad = ad;
            HayvanSayisi = hayvanSayisi;
            OlusturulmaTarihi = olusturulmaTarihi;
        }

        [Browsable(false)]
        public int Id { get; }

        [DisplayName("Adı")]
        public string Ad { get; }

        [DisplayName("Kayıtlı Hayvan")]
        public int HayvanSayisi { get; }

        /// <summary>Ad değiştirilirken korunur.</summary>
        [Browsable(false)]
        public DateTime OlusturulmaTarihi { get; }
    }
}
