using System.IO;
using DevExpress.XtraEditors;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>
    /// Genel hata yönetimi: formlarda yakalanmayan bir hata olursa uygulama kapanmaz;
    /// kullanıcıya anlaşılır bir mesaj gösterilir ve ayrıntı günlük dosyasına yazılır.
    /// </summary>
    public static class HataYonetimi
    {
        private static readonly object Kilit = new object();

        public static string GunlukDosyasi
        {
            get
            {
                string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VeterinerKlinigi");
                return Path.Combine(klasor, "hatalar.log");
            }
        }

        /// <summary>Program.Main'de, ilk form açılmadan önce çağrılır.</summary>
        public static void Baslat()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Goster(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Kaydet(e.ExceptionObject as Exception);
        }

        public static void Goster(Exception hata)
        {
            Kaydet(hata);
            XtraMessageBox.Show(
                "Beklenmeyen bir hata oluştu, ancak uygulama çalışmaya devam ediyor.\n\n" +
                "Hata: " + (hata?.InnerException?.Message ?? hata?.Message) + "\n\n" +
                "Ayrıntılar şu dosyaya kaydedildi:\n" + GunlukDosyasi,
                "Veteriner Kliniği", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Hatayı tarihiyle birlikte günlük dosyasına ekler. Günlük yazılamazsa sessizce geçer.</summary>
        public static void Kaydet(Exception hata)
        {
            if (hata == null)
            {
                return;
            }

            try
            {
                lock (Kilit)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(GunlukDosyasi));
                    File.AppendAllText(GunlukDosyasi,
                        "[" + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "] " + hata + Environment.NewLine + Environment.NewLine);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
