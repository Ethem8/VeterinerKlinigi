using VeterinerKlinigi.Entities.Abstract;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Hayvan için veterinerden alınan randevu.</summary>
    public class Randevu : BaseEntity
    {
        public const int VarsayilanSureDakika = 30;

        private int _sureDakika = VarsayilanSureDakika;

        public DateTime BaslangicZamani { get; set; }

        public int SureDakika
        {
            get { return _sureDakika; }
            set
            {
                if (value < 5 || value > 480)
                {
                    throw new ArgumentException("Randevu süresi 5 ile 480 dakika arasında olmalıdır.", nameof(SureDakika));
                }
                _sureDakika = value;
            }
        }

        /// <summary>Veritabanında saklanmaz; çakışma kontrolü ve takvim için hesaplanır.</summary>
        public DateTime BitisZamani
        {
            get { return BaslangicZamani.AddMinutes(SureDakika); }
        }

        /// <summary>Geliş nedeni, ör. "Aşı", "Kusma şikayeti".</summary>
        public string Neden { get; set; }

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Planlandi;

        public int HayvanId { get; set; }
        public Hayvan Hayvan { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner Veteriner { get; set; }

        /// <summary>Randevu tamamlandıysa yapılan muayene.</summary>
        public Muayene Muayene { get; set; }

        /// <summary>İki randevunun zaman aralığı çakışıyor mu?</summary>
        public bool CakisiyorMu(Randevu diger)
        {
            if (diger == null)
            {
                return false;
            }
            return BaslangicZamani < diger.BitisZamani && diger.BaslangicZamani < BitisZamani;
        }
    }
}
