using System.IO;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Raporlar;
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

            btnRandevuRaporu.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.RandevuRaporu);
            btnMuayeneRaporu.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.MuayeneRaporu);
            btnExcel.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Excel);
            btnListeYazdir.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Yazdir);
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

        private TemelForm _sonSekme;

        /// <summary>Sekme değişince yeni açılan sekme güncel verilerle gösterilir (ör. reçeteden sonra stok).</summary>
        protected override void OnMdiChildActivate(EventArgs e)
        {
            base.OnMdiChildActivate(e);

            var yeniSekme = ActiveMdiChild as TemelForm;
            if (ReferenceEquals(yeniSekme, _sonSekme))
            {
                return;
            }
            _sonSekme?.SekmedenAyrildi();
            _sonSekme = yeniSekme;
            yeniSekme?.SekmeyeDonuldu();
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

        private void btnRandevuRaporu_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (var pencere = new RaporTarihFormu("Günlük Randevu Listesi", false, DateTime.Today, DateTime.Today))
            {
                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                using (var context = new KlinikDbContext())
                {
                    var sonuc = ServisFabrikasi.RandevuServisi(context).AralikListele(pencere.Baslangic, pencere.Baslangic.AddDays(1));
                    if (!sonuc.Basarili)
                    {
                        Mesaj.Hata(this, sonuc.Mesaj);
                        return;
                    }
                    var satirlar = sonuc.Veri.Select(r => new GunlukRandevuSatiri(r)).ToList();
                    Disari.Onizle(new RandevuListesiRaporu(pencere.Baslangic, satirlar));
                }
            }
        }

        private void btnMuayeneRaporu_ItemClick(object sender, ItemClickEventArgs e)
        {
            DateTime ayBasi = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            using (var pencere = new RaporTarihFormu("Muayene ve Ciro Raporu", true, ayBasi, DateTime.Today))
            {
                if (pencere.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                using (var context = new KlinikDbContext())
                {
                    var sonuc = ServisFabrikasi.MuayeneServisi(context).DetayliListele(pencere.Baslangic, pencere.Bitis.AddDays(1));
                    if (!sonuc.Basarili)
                    {
                        Mesaj.Hata(this, sonuc.Mesaj);
                        return;
                    }
                    var satirlar = sonuc.Veri.Select(m => new MuayeneListeSatiri(m)).ToList();
                    Disari.Onizle(new MuayeneListesiRaporu(pencere.Baslangic, pencere.Bitis, satirlar));
                }
            }
        }

        /// <summary>Açık olan ekrandaki listeyi Excel'e aktarır (tüm liste ekranlarında çalışır).</summary>
        private void btnExcel_ItemClick(object sender, ItemClickEventArgs e)
        {
            Form ekran = ActiveMdiChild;
            if (ekran == null)
            {
                Mesaj.Hata(this, "Önce bir liste ekranı açın (ör. Hastalar, Muayeneler).");
                return;
            }
            Disari.ExceleAktar(this, Disari.IlkListe(ekran), DosyaAdi(ekran.Text));
        }

        /// <summary>Açık olan ekrandaki listeyi yazdırma önizlemesinde açar.</summary>
        private void btnListeYazdir_ItemClick(object sender, ItemClickEventArgs e)
        {
            var liste = ActiveMdiChild == null ? null : Disari.IlkListe(ActiveMdiChild);
            if (liste == null)
            {
                Mesaj.Hata(this, "Açık ekranda yazdırılabilecek bir liste yok.");
                return;
            }
            liste.ShowRibbonPrintPreview();
        }

        private static string DosyaAdi(string baslik)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                baslik = baslik.Replace(c, '_');
            }
            return baslik.Replace(' ', '_');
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
