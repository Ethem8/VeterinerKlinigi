using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Muayene kaydı: şikayet, bulgular, tanı ve yazılan ilaçlar.</summary>
    public class Muayene : BaseEntity
    {
        private decimal _ucret;

        public DateTime Tarih { get; set; } = DateTime.Now;

        /// <summary>Sahibin anlattığı şikayet (anamnez).</summary>
        public string Sikayet { get; set; }

        /// <summary>Muayene bulguları: ateş, kilo, gözlem...</summary>
        public string Bulgular { get; set; }

        public string Tani { get; set; }

        public string Tedavi { get; set; }

        /// <summary>Yapay zeka asistanının ürettiği özet (isteğe bağlı, hekim onaylar).</summary>
        public string YapayZekaOzeti { get; set; }

        public decimal Ucret
        {
            get { return _ucret; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Ücret negatif olamaz.", nameof(Ucret));
                }
                _ucret = value;
            }
        }

        public int HayvanId { get; set; }
        public Hayvan Hayvan { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner Veteriner { get; set; }

        /// <summary>Randevusuz (acil) muayenelerde boş olabilir.</summary>
        public int? RandevuId { get; set; }
        public Randevu Randevu { get; set; }

        public List<ReceteKalemi> ReceteKalemleri { get; set; } = new List<ReceteKalemi>();

        /// <summary>Muayene ücreti + reçetedeki ilaçların toplamı.</summary>
        public decimal ToplamTutar
        {
            get { return Ucret + ReceteKalemleri.Sum(k => k.Tutar); }
        }
    }
}
