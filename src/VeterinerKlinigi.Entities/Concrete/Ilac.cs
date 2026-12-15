using VeterinerKlinigi.Entities.Abstract;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Klinik stoğundaki ilaç / sarf malzemesi.</summary>
    public class Ilac : BaseEntity
    {
        private string _ad;
        private int _stokMiktari;
        private int _kritikSeviye;
        private decimal _birimFiyat;

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("İlaç adı boş olamaz.", nameof(Ad));
                }
                _ad = value.Trim();
            }
        }

        /// <summary>Etken madde, ör. "Amoksisilin".</summary>
        public string EtkenMadde { get; set; }

        public IlacBirimi Birim { get; set; }

        public int StokMiktari
        {
            get { return _stokMiktari; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Stok miktarı negatif olamaz.", nameof(StokMiktari));
                }
                _stokMiktari = value;
            }
        }

        /// <summary>Stok bu değerin altına inince uyarı verilir.</summary>
        public int KritikSeviye
        {
            get { return _kritikSeviye; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Kritik seviye negatif olamaz.", nameof(KritikSeviye));
                }
                _kritikSeviye = value;
            }
        }

        public decimal BirimFiyat
        {
            get { return _birimFiyat; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Birim fiyat negatif olamaz.", nameof(BirimFiyat));
                }
                _birimFiyat = value;
            }
        }

        public DateTime? SonKullanmaTarihi { get; set; }

        public bool StokKritikMi
        {
            get { return StokMiktari <= KritikSeviye; }
        }

        public bool SuresiDolmusMu
        {
            get { return SonKullanmaTarihi.HasValue && SonKullanmaTarihi.Value.Date < DateTime.Today; }
        }

        public List<ReceteKalemi> ReceteKalemleri { get; set; } = new List<ReceteKalemi>();

        /// <summary>Stoktan düşer. Yeterli stok yoksa hata verir.</summary>
        public void StoktanDus(int miktar)
        {
            if (miktar <= 0)
            {
                throw new ArgumentException("Düşülecek miktar pozitif olmalıdır.", nameof(miktar));
            }
            if (miktar > StokMiktari)
            {
                throw new InvalidOperationException(
                    Ad + " için yeterli stok yok. Mevcut: " + StokMiktari + ", istenen: " + miktar + ".");
            }
            StokMiktari -= miktar;
        }

        /// <summary>Stoğa geri ekler (ör. iptal edilen reçetedeki ilaçlar iade edilince).</summary>
        public void StogaEkle(int miktar)
        {
            if (miktar <= 0)
            {
                throw new ArgumentException("Eklenecek miktar pozitif olmalıdır.", nameof(miktar));
            }
            StokMiktari += miktar;
        }

        public override string ToString()
        {
            return Ad;
        }
    }
}
