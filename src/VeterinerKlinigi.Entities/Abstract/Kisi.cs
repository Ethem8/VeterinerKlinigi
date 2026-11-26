using System.Text.RegularExpressions;

namespace VeterinerKlinigi.Entities.Abstract
{
    /// <summary>
    /// Sahip ve Veteriner için ortak kişi bilgileri (kalıtım).
    /// Property'ler değer atanırken doğrulanır (kapsülleme).
    /// </summary>
    public abstract class Kisi : BaseEntity
    {
        private static readonly Regex TelefonDeseni = new Regex(@"^0?5\d{9}$");
        private static readonly Regex EpostaDeseni = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        private string _ad;
        private string _soyad;
        private string _telefon;
        private string _eposta;

        public string Ad
        {
            get { return _ad; }
            set { _ad = ZorunluMetin(value, "Ad"); }
        }

        public string Soyad
        {
            get { return _soyad; }
            set { _soyad = ZorunluMetin(value, "Soyad"); }
        }

        /// <summary>Cep telefonu, ör. 05321234567. Boşluk ve tireler temizlenir.</summary>
        public string Telefon
        {
            get { return _telefon; }
            set
            {
                string temiz = (value ?? string.Empty).Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
                if (!TelefonDeseni.IsMatch(temiz))
                {
                    throw new ArgumentException("Telefon numarası 05XXXXXXXXX biçiminde olmalıdır.", nameof(Telefon));
                }
                _telefon = temiz.StartsWith("0") ? temiz : "0" + temiz;
            }
        }

        /// <summary>İsteğe bağlı. Boş bırakılabilir, doluysa geçerli olmalıdır.</summary>
        public string Eposta
        {
            get { return _eposta; }
            set
            {
                string temiz = value?.Trim();
                if (!string.IsNullOrEmpty(temiz) && !EpostaDeseni.IsMatch(temiz))
                {
                    throw new ArgumentException("Geçerli bir e-posta adresi girin.", nameof(Eposta));
                }
                _eposta = string.IsNullOrEmpty(temiz) ? null : temiz;
            }
        }

        /// <summary>Veritabanında saklanmaz; listelerde gösterim içindir.</summary>
        public string AdSoyad
        {
            get { return Ad + " " + Soyad; }
        }

        /// <summary>Her kişi türü kendini farklı tanıtır (çok biçimlilik).</summary>
        public abstract string KisaTanim();

        public override string ToString()
        {
            return KisaTanim();
        }

        protected static string ZorunluMetin(string deger, string alanAdi)
        {
            if (string.IsNullOrWhiteSpace(deger))
            {
                throw new ArgumentException(alanAdi + " boş olamaz.", alanAdi);
            }
            return deger.Trim();
        }
    }
}
