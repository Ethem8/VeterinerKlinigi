using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Bir hastanın kartı: kimlik bilgileri, sahibi ve geçmişi (randevular, muayeneler, aşılar).
    /// Hastalar ekranında satıra çift tıklanınca veya "Hasta Kartı" butonuyla açılır.
    /// </summary>
    public partial class HayvanKartiFormu : TemelForm
    {
        private readonly int _hayvanId;

        public HayvanKartiFormu(int hayvanId)
        {
            _hayvanId = hayvanId;
            InitializeComponent();
        }

        private void HayvanKartiFormu_Load(object sender, EventArgs e)
        {
            Hayvan hayvan;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.HayvanServisi(context).GecmisiyleGetir(_hayvanId);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    BeginInvoke(new Action(Close));
                    return;
                }
                hayvan = sonuc.Veri;
            }

            BilgileriGoster(hayvan);
            GecmisiGoster(hayvan);
        }

        private void BilgileriGoster(Hayvan hayvan)
        {
            string irk = hayvan.Irk != null ? " · " + hayvan.Irk.Ad : string.Empty;
            Text = "Hasta Kartı — " + hayvan.Ad;
            lblBaslik.Text = hayvan.Ad + "  (" + hayvan.Tur?.Ad + irk + ")";

            // LabelControl basit HTML etiketlerini (<b>, <br>) destekler.
            lblBilgi.Text =
                Satir("Sahibi", hayvan.Sahip?.AdSoyad + "  ·  " + hayvan.Sahip?.Telefon) +
                Satir("Cinsiyeti", HayvanSatiri.CinsiyetMetni(hayvan.Cinsiyet) +
                                   (hayvan.KisirlastirildiMi ? " (kısırlaştırılmış)" : string.Empty)) +
                Satir("Yaşı", hayvan.Yas +
                              (hayvan.DogumTarihi.HasValue ? "  ·  " + hayvan.DogumTarihi.Value.ToString("dd.MM.yyyy") : string.Empty)) +
                Satir("Kilo", hayvan.KiloKg.HasValue ? hayvan.KiloKg.Value.ToString("0.##") + " kg" : "-") +
                Satir("Mikroçip", string.IsNullOrEmpty(hayvan.MikrocipNo) ? "-" : hayvan.MikrocipNo);

            lblNotlar.Text = "<b>Notlar (alerji, kronik hastalık vb.)</b><br>" +
                             (string.IsNullOrWhiteSpace(hayvan.Notlar) ? "-" : Html(hayvan.Notlar).Replace("\n", "<br>"));
        }

        private void GecmisiGoster(Hayvan hayvan)
        {
            var randevular = hayvan.Randevular.OrderByDescending(r => r.BaslangicZamani)
                                              .Select(r => new RandevuSatiri(r)).ToList();
            var muayeneler = hayvan.Muayeneler.OrderByDescending(m => m.Tarih)
                                              .Select(m => new MuayeneSatiri(m)).ToList();
            var asilar = hayvan.AsiKayitlari.OrderByDescending(k => k.UygulamaTarihi)
                                            .Select(k => new AsiSatiri(k)).ToList();

            SekmeyiDoldur(tabRandevular, "Randevular", gridRandevular, gridViewRandevular, randevular);
            SekmeyiDoldur(tabMuayeneler, "Muayeneler", gridMuayeneler, gridViewMuayeneler, muayeneler);
            SekmeyiDoldur(tabAsilar, "Aşılar", gridAsilar, gridViewAsilar, asilar);

            TarihBiciminiAyarla(gridViewRandevular, "Tarih", "dd.MM.yyyy HH:mm");
            TarihBiciminiAyarla(gridViewMuayeneler, "Tarih", "dd.MM.yyyy HH:mm");
            TarihBiciminiAyarla(gridViewAsilar, "UygulamaTarihi", "dd.MM.yyyy");
            TarihBiciminiAyarla(gridViewAsilar, "SonrakiTarih", "dd.MM.yyyy");
        }

        /// <summary>Generic: her sekme kendi satır tipinin listesini alır; başlıkta kayıt sayısı görünür.</summary>
        private static void SekmeyiDoldur<TSatir>(DevExpress.XtraTab.XtraTabPage sekme, string baslik,
                                                  DevExpress.XtraGrid.GridControl grid, GridView gorunum,
                                                  List<TSatir> satirlar)
        {
            sekme.Text = baslik + " (" + satirlar.Count + ")";
            grid.DataSource = satirlar;
            gorunum.OptionsView.ShowViewCaption = satirlar.Count == 0;
            gorunum.ViewCaption = "Henüz kayıt yok.";
            gorunum.BestFitColumns();
        }

        private static void TarihBiciminiAyarla(GridView gorunum, string alan, string bicim)
        {
            GridColumn sutun = gorunum.Columns.ColumnByFieldName(alan);
            if (sutun != null)
            {
                sutun.DisplayFormat.FormatType = FormatType.DateTime;
                sutun.DisplayFormat.FormatString = bicim;

                // Tarih sütunu daralıp kesilmesin; uzun metinler kalan yere sığar.
                sutun.Width = TextRenderer.MeasureText(DateTime.Now.ToString(bicim), gorunum.GridControl.Font).Width + 24;
                sutun.OptionsColumn.FixedWidth = true;
            }
        }

        private static string Satir(string baslik, string deger)
        {
            return "<b>" + baslik + ":</b> " + Html(deger) + "<br>";
        }

        /// <summary>
        /// Kullanıcının yazdığı metindeki "&lt;" işareti etiket sanılmasın diye benzer bir karakterle değiştirilir.
        /// </summary>
        private static string Html(string metin)
        {
            return (metin ?? string.Empty).Replace("<", "‹").Replace(">", "›");
        }
    }
}
