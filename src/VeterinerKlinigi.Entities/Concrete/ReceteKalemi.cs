using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>
    /// Muayenede yazılan tek bir ilaç (Muayene ile İlaç arasındaki çoka-çok ilişkinin ara tablosu).
    /// </summary>
    public class ReceteKalemi : BaseEntity
    {
        private int _miktar = 1;

        public int MuayeneId { get; set; }
        public Muayene Muayene { get; set; }

        public int IlacId { get; set; }
        public Ilac Ilac { get; set; }

        public int Miktar
        {
            get { return _miktar; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Miktar en az 1 olmalıdır.", nameof(Miktar));
                }
                _miktar = value;
            }
        }

        /// <summary>Kullanım talimatı, ör. "Günde 2 kez, 5 gün".</summary>
        public string Doz { get; set; }

        /// <summary>Reçete anındaki birim fiyat; ilacın fiyatı sonradan değişse de geçmiş tutar korunur.</summary>
        public decimal BirimFiyat { get; set; }

        public decimal Tutar
        {
            get { return Miktar * BirimFiyat; }
        }
    }
}
