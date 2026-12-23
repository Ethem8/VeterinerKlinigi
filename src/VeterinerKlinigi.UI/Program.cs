using DevExpress.LookAndFeel;
using VeterinerKlinigi.DataAccess.Context;

namespace VeterinerKlinigi.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            VeterinerKlinigi.UI.Yardimcilar.HataYonetimi.Baslat();
            VeterinerKlinigi.UI.Yardimcilar.Turkce.Uygula();

            // DevExpress görünümü: tüm formlarda modern Windows 11 tarzı tema ve biraz daha büyük,
            // okunaklı yazı tipi (kontroller oluşmadan önce ayarlanmalı).
            DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = new System.Drawing.Font("Segoe UI", 9.75F);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            if (!VeritabaniniHazirla())
            {
                return;
            }

            Application.Run(new AnaForm());
        }

        /// <summary>
        /// Veritabanını oluşturur/günceller ve gerekirse örnek verileri ekler.
        /// Hata olursa kullanıcıya anlaşılır bir mesaj gösterir.
        /// </summary>
        private static bool VeritabaniniHazirla()
        {
            try
            {
                using (var context = new KlinikDbContext())
                {
                    VeritabaniBaslatici.Baslat(context);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı hazırlanamadı. Uygulama kapatılacak.\n\n" +
                    "Konum: " + KlinikDbContext.VeritabaniYolu + "\n\n" +
                    "Ayrıntı: " + (ex.InnerException?.Message ?? ex.Message),
                    "Veteriner Kliniği", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
