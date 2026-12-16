using System.Text.Json;

namespace VeterinerKlinigi.Business.YapayZeka
{
    /// <summary>
    /// Yapay zeka ayarları. API anahtarı kaynak koda yazılmaz ve repoya girmez; şu sırayla aranır:
    /// 1) GEMINI_API_KEY ortam değişkeni
    /// 2) %LocalAppData%\VeterinerKlinigi\appsettings.Local.json
    /// 3) Programın klasöründeki appsettings.Local.json (.gitignore'da)
    /// Dosya biçimi: { "Gemini": { "ApiKey": "...", "Model": "gemini-3.5-flash-lite" } }
    /// </summary>
    public class YapayZekaAyarlari
    {
        public const string VarsayilanModel = "gemini-3.5-flash-lite";
        public const string DosyaAdi = "appsettings.Local.json";
        private const string YerTutucu = "BURAYA";

        public string ApiKey { get; private set; }
        public string Model { get; private set; } = VarsayilanModel;

        /// <summary>Anahtarın okunduğu yer (bilgi için; anahtarın kendisi gösterilmez).</summary>
        public string Kaynak { get; private set; }

        public bool AnahtarVarMi
        {
            get { return !string.IsNullOrWhiteSpace(ApiKey); }
        }

        /// <summary>Önerilen ayar dosyası yolu (kullanıcıya gösterilir).</summary>
        public static string OnerilenDosyaYolu
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                    "VeterinerKlinigi", DosyaAdi);
            }
        }

        public static YapayZekaAyarlari Yukle()
        {
            var ayarlar = new YapayZekaAyarlari();

            foreach (string yol in new[] { OnerilenDosyaYolu, Path.Combine(AppContext.BaseDirectory, DosyaAdi) })
            {
                if (ayarlar.DosyadanOku(yol))
                {
                    break;
                }
            }

            string ortam = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(ortam))
            {
                ayarlar.ApiKey = ortam.Trim();
                ayarlar.Kaynak = "GEMINI_API_KEY ortam değişkeni";
            }
            return ayarlar;
        }

        /// <summary>Dosya varsa ve geçerli bir anahtar içeriyorsa okur. Bozuk dosyada uygulama çökmez.</summary>
        private bool DosyadanOku(string yol)
        {
            if (!File.Exists(yol))
            {
                return false;
            }

            try
            {
                using (JsonDocument belge = JsonDocument.Parse(File.ReadAllText(yol)))
                {
                    if (!belge.RootElement.TryGetProperty("Gemini", out JsonElement gemini))
                    {
                        return false;
                    }

                    if (gemini.TryGetProperty("Model", out JsonElement model) && model.ValueKind == JsonValueKind.String
                        && !string.IsNullOrWhiteSpace(model.GetString()))
                    {
                        Model = model.GetString().Trim();
                    }

                    if (gemini.TryGetProperty("ApiKey", out JsonElement anahtar) && anahtar.ValueKind == JsonValueKind.String)
                    {
                        string deger = anahtar.GetString()?.Trim();
                        // Şablondaki "BURAYA_..." yer tutucusu anahtar sayılmaz.
                        if (!string.IsNullOrEmpty(deger) && !deger.StartsWith(YerTutucu, StringComparison.OrdinalIgnoreCase))
                        {
                            ApiKey = deger;
                            Kaynak = yol;
                            return true;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // Bozuk dosya: anahtar yokmuş gibi davranılır, asistan "anahtar tanımlı değil" der.
            }
            catch (IOException)
            {
            }
            return false;
        }
    }
}
