using VeterinerKlinigi.Entities.Abstract;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Klinikteki hasta (hayvan).</summary>
    public class Hayvan : BaseEntity
    {
        private string _ad;
        private decimal? _kiloKg;
        private DateTime? _dogumTarihi;

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Hayvan adı boş olamaz.", nameof(Ad));
                }
                _ad = value.Trim();
            }
        }

        public Cinsiyet Cinsiyet { get; set; }

        public DateTime? DogumTarihi
        {
            get { return _dogumTarihi; }
            set
            {
                if (value.HasValue && value.Value.Date > DateTime.Today)
                {
                    throw new ArgumentException("Doğum tarihi gelecekte olamaz.", nameof(DogumTarihi));
                }
                _dogumTarihi = value;
            }
        }

        public decimal? KiloKg
        {
            get { return _kiloKg; }
            set
            {
                if (value.HasValue && (value.Value <= 0 || value.Value > 1000))
                {
                    throw new ArgumentException("Kilo 0 ile 1000 kg arasında olmalıdır.", nameof(KiloKg));
                }
                _kiloKg = value;
            }
        }

        /// <summary>15 haneli mikroçip numarası (isteğe bağlı).</summary>
        public string MikrocipNo { get; set; }

        public bool KisirlastirildiMi { get; set; }

        /// <summary>Alerjiler, kronik hastalıklar vb. önemli notlar.</summary>
        public string Notlar { get; set; }

        public int SahipId { get; set; }
        public Sahip Sahip { get; set; }

        public int TurId { get; set; }
        public Tur Tur { get; set; }

        public int? IrkId { get; set; }
        public Irk Irk { get; set; }

        public List<Randevu> Randevular { get; set; } = new List<Randevu>();
        public List<Muayene> Muayeneler { get; set; } = new List<Muayene>();
        public List<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();

        /// <summary>Doğum tarihinden hesaplanan yaş metni, ör. "2 yıl 3 ay". Veritabanında saklanmaz.</summary>
        public string Yas
        {
            get
            {
                if (!DogumTarihi.HasValue)
                {
                    return "Bilinmiyor";
                }

                DateTime bugun = DateTime.Today;
                int toplamAy = (bugun.Year - DogumTarihi.Value.Year) * 12 + bugun.Month - DogumTarihi.Value.Month;
                if (bugun.Day < DogumTarihi.Value.Day)
                {
                    toplamAy--;
                }

                int yil = toplamAy / 12;
                int ay = toplamAy % 12;
                if (yil == 0)
                {
                    return ay + " ay";
                }
                return ay == 0 ? yil + " yıl" : yil + " yıl " + ay + " ay";
            }
        }

        public override string ToString()
        {
            return Ad + (Tur != null ? " (" + Tur.Ad + ")" : "");
        }
    }
}
