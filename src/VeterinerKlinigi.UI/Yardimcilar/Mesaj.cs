using DevExpress.XtraEditors;
using VeterinerKlinigi.Business.Sonuclar;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>Tüm formlarda aynı görünümde mesaj kutuları göstermek için.</summary>
    public static class Mesaj
    {
        private const string Baslik = "Veteriner Kliniği";

        public static void Bilgi(IWin32Window sahip, string metin)
        {
            XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Hata(IWin32Window sahip, string metin)
        {
            XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Onay(IWin32Window sahip, string soru)
        {
            return XtraMessageBox.Show(sahip, soru, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }

        /// <summary>Servisten gelen sonucu başarılıysa bilgi, değilse uyarı olarak gösterir.</summary>
        public static void Sonuc(IWin32Window sahip, IslemSonucu sonuc)
        {
            if (sonuc.Basarili)
            {
                Bilgi(sahip, sonuc.Mesaj);
            }
            else
            {
                Hata(sahip, sonuc.Mesaj);
            }
        }
    }
}
