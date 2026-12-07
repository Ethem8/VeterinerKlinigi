namespace VeterinerKlinigi.Business.Sonuclar
{
    /// <summary>
    /// Bir servis işleminin sonucu: başarılı mı, kullanıcıya gösterilecek mesaj ne?
    /// Servisler hata durumunda istisna fırlatmak yerine bu nesneyi döndürür;
    /// böylece arayüz her işlemde try/catch yazmak zorunda kalmaz.
    /// </summary>
    public class IslemSonucu
    {
        protected IslemSonucu(bool basarili, string mesaj)
        {
            Basarili = basarili;
            Mesaj = mesaj;
        }

        public bool Basarili { get; }

        /// <summary>Kullanıcıya gösterilebilecek açıklama (başarı veya hata).</summary>
        public string Mesaj { get; }

        public static IslemSonucu Basari(string mesaj = "İşlem başarıyla tamamlandı.")
        {
            return new IslemSonucu(true, mesaj);
        }

        public static IslemSonucu Hata(string mesaj)
        {
            return new IslemSonucu(false, mesaj);
        }

        public override string ToString()
        {
            return (Basarili ? "Başarılı: " : "Hata: ") + Mesaj;
        }
    }

    /// <summary>
    /// Veri döndüren işlemlerin sonucu (generic). Örneğin "sahipleri listele"
    /// başarılıysa liste <see cref="Veri"/> içinde gelir.
    /// </summary>
    public class IslemSonucu<T> : IslemSonucu
    {
        private IslemSonucu(bool basarili, string mesaj, T veri) : base(basarili, mesaj)
        {
            Veri = veri;
        }

        public T Veri { get; }

        public static IslemSonucu<T> Basari(T veri, string mesaj = "İşlem başarıyla tamamlandı.")
        {
            return new IslemSonucu<T>(true, mesaj, veri);
        }

        public static new IslemSonucu<T> Hata(string mesaj)
        {
            return new IslemSonucu<T>(false, mesaj, default(T));
        }
    }
}
