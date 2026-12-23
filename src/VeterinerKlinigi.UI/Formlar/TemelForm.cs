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

        private bool _eskimisOlabilir;

        /// <summary>Kullanıcı başka sekmeye geçti; veriler orada değişmiş olabilir.</summary>
        public void SekmedenAyrildi()
        {
            _eskimisOlabilir = true;
        }

        /// <summary>Açık sekmeye geri dönüldü: ekran güncel verilerle yenilenir.</summary>
        public void SekmeyeDonuldu()
        {
            if (_eskimisOlabilir)
            {
                _eskimisOlabilir = false;
                VerileriYenile();
            }
        }

        /// <summary>Başka ekranlardaki işlemlerden etkilenen formlar bu metodu ezerek listesini yeniler.</summary>
        protected virtual void VerileriYenile()
        {
        }
    }
}
