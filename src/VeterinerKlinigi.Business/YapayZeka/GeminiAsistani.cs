using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using VeterinerKlinigi.Business.Sonuclar;

namespace VeterinerKlinigi.Business.YapayZeka
{
    /// <summary>
    /// Google Gemini REST API ile konuşan asistan (HttpClient + async/await + System.Text.Json).
    /// POST https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent
    /// </summary>
    public class GeminiAsistani : IYapayZekaAsistani
    {
        // HttpClient her istekte yeniden oluşturulmaz (soket tükenmesi); tek örnek paylaşılır.
        private static readonly HttpClient Istemci = new HttpClient
        {
            BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/"),
            Timeout = TimeSpan.FromSeconds(90)
        };

        private readonly string _apiKey;
        private readonly string _model;

        public GeminiAsistani(string apiKey, string model)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("API anahtarı boş olamaz.", nameof(apiKey));
            }
            _apiKey = apiKey;
            _model = string.IsNullOrWhiteSpace(model) ? YapayZekaAyarlari.VarsayilanModel : model;
        }

        public string Ad
        {
            get { return "Gemini (" + _model + ")"; }
        }

        public bool HazirMi
        {
            get { return true; }
        }

        public async Task<IslemSonucu<string>> SorAsync(string istem, CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(istem))
            {
                return IslemSonucu<string>.Hata("Yapay zekaya gönderilecek bir metin yok.");
            }

            string govde = JsonSerializer.Serialize(new
            {
                contents = new[] { new { role = "user", parts = new[] { new { text = istem } } } }
            });

            // Sunucu kaynaklı geçici hatalarda (500, 502, 503, 504) kısa beklemelerle 2 kez daha denenir.
            int[] beklemeler = { 0, 1500, 4000 };
            string sonHata = null;
            foreach (int bekleme in beklemeler)
            {
                if (bekleme > 0)
                {
                    try
                    {
                        await Task.Delay(bekleme, iptal);
                    }
                    catch (OperationCanceledException)
                    {
                        return IslemSonucu<string>.Hata("İstek iptal edildi.");
                    }
                }

                IstekSonucu sonuc = await GonderAsync(govde, iptal);
                if (sonuc.Hata != null)
                {
                    return IslemSonucu<string>.Hata(sonuc.Hata); // bağlantı / zaman aşımı / iptal: tekrar denenmez
                }
                if (sonuc.Durum == HttpStatusCode.OK)
                {
                    return CevabiCozumle(sonuc.Json);
                }

                sonHata = HataMesaji(sonuc.Durum, sonuc.Json);
                if (!GeciciHataMi(sonuc.Durum))
                {
                    break;
                }
            }
            return IslemSonucu<string>.Hata(sonHata);
        }

        private static bool GeciciHataMi(HttpStatusCode durum)
        {
            int kod = (int)durum;
            return kod == 500 || kod == 502 || kod == 503 || kod == 504;
        }

        private sealed class IstekSonucu
        {
            public HttpStatusCode Durum { get; set; }
            public string Json { get; set; }
            public string Hata { get; set; }
        }

        private async Task<IstekSonucu> GonderAsync(string govde, CancellationToken iptal)
        {
            using (var istek = new HttpRequestMessage(HttpMethod.Post, "models/" + _model + ":generateContent"))
            {
                // Anahtar adres satırına değil başlığa yazılır (loglarda görünmesin).
                istek.Headers.Add("x-goog-api-key", _apiKey);
                istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");

                try
                {
                    using (HttpResponseMessage cevap = await Istemci.SendAsync(istek, iptal))
                    {
                        return new IstekSonucu
                        {
                            Durum = cevap.StatusCode,
                            Json = await cevap.Content.ReadAsStringAsync(iptal)
                        };
                    }
                }
                catch (OperationCanceledException) when (iptal.IsCancellationRequested)
                {
                    return new IstekSonucu { Hata = "İstek iptal edildi." };
                }
                catch (TaskCanceledException)
                {
                    return new IstekSonucu
                    {
                        Hata = "Yapay zeka servisi 90 saniye içinde cevap vermedi (model: " + _model + ").\n" +
                               "Tekrar deneyin; sürerse ayar dosyasında başka bir model seçin."
                    };
                }
                catch (HttpRequestException)
                {
                    return new IstekSonucu { Hata = "Yapay zeka servisine ulaşılamadı. İnternet bağlantınızı kontrol edin." };
                }
            }
        }

        /// <summary>
        /// Örnek cevap: { "candidates": [ { "content": { "parts": [ { "text": "..." } ] } } ] }
        /// </summary>
        private static IslemSonucu<string> CevabiCozumle(string json)
        {
            try
            {
                using (JsonDocument belge = JsonDocument.Parse(json))
                {
                    JsonElement kok = belge.RootElement;
                    if (!kok.TryGetProperty("candidates", out JsonElement adaylar) || adaylar.GetArrayLength() == 0)
                    {
                        string neden = kok.TryGetProperty("promptFeedback", out JsonElement geri)
                                       && geri.TryGetProperty("blockReason", out JsonElement blok)
                            ? " (" + blok.GetString() + ")"
                            : string.Empty;
                        return IslemSonucu<string>.Hata("Yapay zeka bu isteğe cevap vermedi" + neden + ".");
                    }

                    var metin = new StringBuilder();
                    if (adaylar[0].TryGetProperty("content", out JsonElement icerik)
                        && icerik.TryGetProperty("parts", out JsonElement parcalar))
                    {
                        foreach (JsonElement parca in parcalar.EnumerateArray())
                        {
                            if (parca.TryGetProperty("text", out JsonElement yazi))
                            {
                                metin.Append(yazi.GetString());
                            }
                        }
                    }

                    string sonuc = metin.ToString().Trim();
                    return sonuc.Length == 0
                        ? IslemSonucu<string>.Hata("Yapay zeka boş bir cevap döndürdü.")
                        : IslemSonucu<string>.Basari(sonuc, "");
                }
            }
            catch (JsonException)
            {
                return IslemSonucu<string>.Hata("Yapay zeka servisinden beklenmeyen bir cevap geldi.");
            }
            catch (InvalidOperationException)
            {
                return IslemSonucu<string>.Hata("Yapay zeka servisinden beklenmeyen bir cevap geldi.");
            }
        }

        private string HataMesaji(HttpStatusCode durum, string json)
        {
            string ayrinti = string.Empty;
            try
            {
                using (JsonDocument belge = JsonDocument.Parse(json))
                {
                    if (belge.RootElement.TryGetProperty("error", out JsonElement hata)
                        && hata.TryGetProperty("message", out JsonElement mesaj))
                    {
                        ayrinti = mesaj.GetString() ?? string.Empty;
                    }
                }
            }
            catch (JsonException)
            {
            }

            bool anahtarHatasi = (int)durum == 401 ||
                                 ((int)durum == 400 && ayrinti.IndexOf("API key", StringComparison.OrdinalIgnoreCase) >= 0);
            if (anahtarHatasi)
            {
                return "Gemini API anahtarı geçersiz. Ayar dosyasındaki anahtarı kontrol edin:\n" + YapayZekaAyarlari.OnerilenDosyaYolu;
            }

            switch ((int)durum)
            {
                case 403:
                    return "API anahtarının bu modeli kullanma izni yok.";
                case 404:
                    return "\"" + _model + "\" modeli bulunamadı. Ayar dosyasında \"Model\" değerini değiştirin.";
                case 429:
                    return "Gemini'nin ücretsiz kullanım sınırı doldu. Bir dakika sonra tekrar deneyin.";
                case 500:
                case 502:
                case 503:
                case 504:
                    return "Gemini servisi 3 denemede de cevap veremedi (HTTP " + (int)durum + ", model: " + _model + ")." +
                           (ayrinti.Length > 0 ? "\nServisin mesajı: " + ayrinti : string.Empty) +
                           "\nBiraz sonra tekrar deneyin veya ayar dosyasında başka bir model seçin.";
                default:
                    return "Yapay zeka isteği başarısız oldu (HTTP " + (int)durum + ")" +
                           (ayrinti.Length > 0 ? ": " + ayrinti : ".");
            }
        }
    }
}
