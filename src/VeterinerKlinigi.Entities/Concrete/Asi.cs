using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Aşı türü, ör. "Kuduz" (365 günde bir), "Karma" (365 gün).</summary>
    public class Asi : BaseEntity
    {
        private int _tekrarGun;

        public string Ad { get; set; }

        /// <summary>Hangi türe uygulandığı; boşsa tüm türler.</summary>
        public int? TurId { get; set; }
        public Tur Tur { get; set; }

        /// <summary>Tekrar aralığı (gün). 0 ise tek seferlik.</summary>
        public int TekrarGun
        {
            get { return _tekrarGun; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Tekrar aralığı negatif olamaz.", nameof(TekrarGun));
                }
                _tekrarGun = value;
            }
        }

        public List<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();

        public override string ToString()
        {
            return Ad;
        }
    }

    /// <summary>Bir hayvana yapılmış aşı ve bir sonraki aşı tarihi.</summary>
    public class AsiKaydi : BaseEntity
    {
        public int HayvanId { get; set; }
        public Hayvan Hayvan { get; set; }

        public int AsiId { get; set; }
        public Asi Asi { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner Veteriner { get; set; }

        public DateTime UygulamaTarihi { get; set; } = DateTime.Today;

        /// <summary>Aşının tekrar aralığından hesaplanır; tek seferlik aşıda boştur.</summary>
        public DateTime? SonrakiTarih { get; set; }

        public string SeriNo { get; set; }

        /// <summary>Sonraki aşı tarihini aşı türüne göre hesaplar.</summary>
        public void SonrakiTarihiHesapla()
        {
            if (Asi == null)
            {
                throw new InvalidOperationException("Sonraki tarihi hesaplamak için aşı türü yüklenmiş olmalıdır.");
            }
            SonrakiTarih = Asi.TekrarGun > 0 ? UygulamaTarihi.AddDays(Asi.TekrarGun) : (DateTime?)null;
        }

        /// <summary>Sonraki aşının yapılması gereken gün geçti mi?</summary>
        public bool GecikmisMi
        {
            get { return SonrakiTarih.HasValue && SonrakiTarih.Value.Date < DateTime.Today; }
        }
    }
}
