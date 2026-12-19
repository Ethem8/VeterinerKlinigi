using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.UI.Formlar;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI
{
    /// <summary>
    /// Uygulamanın ana penceresi: üstte menü şeridi (Ribbon), altta durum çubuğu.
    /// Ekranlar ana formun içinde sekme olarak açılır (XtraTabbedMdiManager).
    /// </summary>
    public partial class AnaForm : RibbonForm
    {
        public AnaForm()
        {
            InitializeComponent();

            btnAnaSayfa.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.AnaSayfa);
            btnSahipler.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Sahipler);
            btnHastalar.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Hastalar);
            btnTanimlar.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Tanimlar);
            btnRandevular.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Randevular);
            btnVeterinerler.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Veterinerler);
            btnMuayeneler.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Muayeneler);
            btnAsilar.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Asilar);
            btnStok.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Stok);
            bsiVeritabani.Caption = "Veritabanı: " + KlinikDbContext.VeritabaniYolu;
            bsiTarih.Caption = DateTime.Today.ToString("d MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR"));

            var asistan = VeterinerKlinigi.Business.YapayZeka.YapayZekaFabrikasi.Olustur();
            bsiAi.Caption = asistan.HazirMi ? "Yapay zeka: " + asistan.Ad + " hazır" : "Yapay zeka kapalı (API anahtarı yok)";
            bsiAi.ImageOptions.SvgImage = Simgeler.Getir("SvgImages/Icon Builder/Business_Idea.svg");
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            // Uygulama açılınca günün özeti (ana sayfa) gelsin.
            FormuAc<OzetFormu>();
        }

        private void btnAnaSayfa_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<OzetFormu>();
        }

        private void btnSahipler_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<SahiplerFormu>();
        }

        private void btnHastalar_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<HastalarFormu>();
        }

        private void btnRandevular_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<RandevularFormu>();
        }

        private void btnMuayeneler_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<MuayenelerFormu>();
        }

        private void btnAsilar_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<AsilarFormu>();
        }

        private void btnStok_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<StokFormu>();
        }

        private void btnVeterinerler_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<VeterinerlerFormu>();
        }

        private void btnTanimlar_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormuAc<TanimlarFormu>();
        }

        /// <summary>
        /// Verilen türdeki ekran zaten açıksa o sekmeye geçer, değilse yeni sekmede açar.
        /// Generic metot sayesinde her ekran için ayrı "aç" kodu yazmak gerekmez.
        /// </summary>
        private void FormuAc<TForm>() where TForm : Form, new()
        {
            foreach (Form acikForm in MdiChildren)
            {
                if (acikForm is TForm)
                {
                    acikForm.Activate();
                    return;
                }
            }

            var form = new TForm();
            form.MdiParent = this;
            form.Show();
        }
    }
}
