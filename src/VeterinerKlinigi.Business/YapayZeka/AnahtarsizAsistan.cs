using VeterinerKlinigi.Business.Sonuclar;

namespace VeterinerKlinigi.Business.YapayZeka
{
    /// <summary>
    /// API anahtarı tanımlı değilken kullanılan asistan (Null Object deseni):
    /// formlar "asistan var mı?" diye kontrol etmek zorunda kalmaz, sadece anlaşılır bir mesaj alır.
    /// </summary>
    public class AnahtarsizAsistan : IYapayZekaAsistani
    {
        public string Ad
        {
            get { return "Yapay zeka kapalı (API anahtarı yok)"; }
        }

        public bool HazirMi
        {
            get { return false; }
        }

        public Task<IslemSonucu<string>> SorAsync(string istem, CancellationToken iptal = default)
        {
            return Task.FromResult(IslemSonucu<string>.Hata(
                "Yapay zeka asistanı için Gemini API anahtarı tanımlı değil.\n\n" +
                "Anahtarı şu dosyaya yazın ve programı yeniden başlatın:\n" + YapayZekaAyarlari.OnerilenDosyaYolu));
        }
    }
}
