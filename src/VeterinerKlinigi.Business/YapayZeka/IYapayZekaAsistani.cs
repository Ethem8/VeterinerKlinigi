using VeterinerKlinigi.Business.Sonuclar;

namespace VeterinerKlinigi.Business.YapayZeka
{
    /// <summary>
    /// Bir yapay zeka modeline metin gönderip cevap alan servislerin ortak sözleşmesi.
    /// Uygulama sadece bu arayüzü bilir; Gemini yerine başka bir sağlayıcı kullanmak için
    /// yeni bir sınıf yazmak yeterlidir.
    /// </summary>
    public interface IYapayZekaAsistani
    {
        /// <summary>Ekranda gösterilecek ad, ör. "Gemini (gemini-flash-latest)".</summary>
        string Ad { get; }

        /// <summary>API anahtarı tanımlı ve kullanıma hazır mı?</summary>
        bool HazirMi { get; }

        /// <summary>İstemi modele gönderir; cevabı veya anlaşılır bir hata mesajını döndürür (hata fırlatmaz).</summary>
        Task<IslemSonucu<string>> SorAsync(string istem, CancellationToken iptal = default);
    }
}
