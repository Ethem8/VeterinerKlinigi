using DevExpress.XtraEditors;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Uygulamadaki tüm ekranların temel sınıfı (kalıtım): açılırken ortak görünüm
    /// (liste stili, buton simgeleri ve renkleri, başlıklar) otomatik uygulanır.
    /// </summary>
    public class TemelForm : XtraForm
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e); // önce formun kendi Load işlemleri (veriler yüklenir)
            if (!DesignMode)
            {
                Gorunum.FormuDuzenle(this);
            }
        }
    }
}
