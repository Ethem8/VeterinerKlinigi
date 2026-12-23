using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Ana sayfa (özet paneli): günün randevuları, son 14 günün cirosu, stokta dikkat edilecek
    /// ilaçlar ve geciken/yaklaşan aşılar tek ekranda. Uygulama açılınca ilk bu ekran gelir.
    /// </summary>
    public class OzetFormu : TemelForm
    {
        private const int AsiTakipGunu = 7;
        private const int GrafikGunu = 14;

        private readonly LabelControl lblKarsilama = new LabelControl();
        private readonly SimpleButton btnYenile = new SimpleButton();
        private readonly OzetKarti kartRandevu = new OzetKarti("Bugünkü randevular", Color.FromArgb(0, 103, 192));
        private readonly OzetKarti kartMuayene = new OzetKarti("Bu ay muayene", Color.FromArgb(16, 124, 16));
        private readonly OzetKarti kartCiro = new OzetKarti("Bu ay ciro", Color.FromArgb(135, 100, 184));
        private readonly OzetKarti kartStok = new OzetKarti("Stokta dikkat", Color.FromArgb(202, 80, 16));
        private readonly OzetKarti kartAsi = new OzetKarti("Geciken aşı", Color.FromArgb(196, 43, 28));

        private readonly GridControl gridRandevular = new GridControl();
        private readonly GridView viewRandevular;
        private readonly GridControl gridStok = new GridControl();
        private readonly GridView viewStok;
        private readonly GridControl gridAsilar = new GridControl();
        private readonly GridView viewAsilar;
        private readonly ChartControl grafik = new ChartControl();

        public OzetFormu()
        {
            Text = "Ana Sayfa";
            viewRandevular = GridHazirla(gridRandevular);
            viewStok = GridHazirla(gridStok);
            viewAsilar = GridHazirla(gridAsilar);
            viewAsilar.RowStyle += viewAsilar_RowStyle;
            EkraniKur();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Yukle();
        }

        protected override void VerileriYenile()
        {
            Yukle();
        }

        /// <summary>Ekranı kodla oluşturur: üstte karşılama ve 5 özet kartı, altta 2x2 panel.</summary>
        private void EkraniKur()
        {
            SuspendLayout();

            var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(8) };
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            govde.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            govde.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            govde.Controls.Add(Grup("Günün randevuları", gridRandevular), 0, 0);
            govde.Controls.Add(Grup("Son " + GrafikGunu + " gün · günlük ciro (₺)", grafik), 1, 0);
            govde.Controls.Add(Grup("Geciken ve " + AsiTakipGunu + " gün içinde yapılacak aşılar", gridAsilar), 0, 1);
            govde.Controls.Add(Grup("Stokta dikkat edilecek ilaçlar", gridStok), 1, 1);

            var kartlar = new TableLayoutPanel { Dock = DockStyle.Top, Height = Olcekle(112), ColumnCount = 5, RowCount = 1, Padding = new Padding(8, 0, 8, 0) };
            kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            OzetKarti[] tumKartlar = { kartRandevu, kartMuayene, kartCiro, kartStok, kartAsi };
            for (int i = 0; i < tumKartlar.Length; i++)
            {
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
                kartlar.Controls.Add(tumKartlar[i], i, 0);
            }

            var ust = new PanelControl { Dock = DockStyle.Top, Height = Olcekle(56), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            lblKarsilama.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblKarsilama.Appearance.Options.UseFont = true;
            lblKarsilama.Location = new Point(18, 14);
            btnYenile.Name = "btnYenile";
            btnYenile.Text = "Yenile";
            btnYenile.Size = new Size(110, 32);
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Location = new Point(ust.Width - 128, 12);
            btnYenile.Click += (s, e) => Yukle();
            ust.Controls.Add(lblKarsilama);
            ust.Controls.Add(btnYenile);

            grafik.Dock = DockStyle.Fill;
            grafik.Legend.Visibility = DefaultBoolean.False;

            // Dock sırası: en son eklenen en üste yerleşir.
            Controls.Add(govde);
            Controls.Add(kartlar);
            Controls.Add(ust);
            ClientSize = new Size(1100, 700);
            ResumeLayout(true);
        }

        /// <summary>Kodla verilen piksel ölçülerini ekran ölçeğine (DPI) göre büyütür.</summary>
        private int Olcekle(int piksel)
        {
            return (int)(piksel * DeviceDpi / 96f);
        }

        private static GridView GridHazirla(GridControl grid)
        {
            var view = new GridView(grid);
            grid.MainView = view;
            grid.ViewCollection.Add(view);
            grid.Dock = DockStyle.Fill;
            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ColumnAutoWidth = true;
            return view;
        }

        private static GroupControl Grup(string baslik, Control icerik)
        {
            var grup = new GroupControl { Text = baslik, Dock = DockStyle.Fill, Margin = new Padding(6) };
            grup.Controls.Add(icerik);
            return grup;
        }

        /// <summary>Tüm özet verilerini tek bir veritabanı bağlantısıyla yükler.</summary>
        private void Yukle()
        {
            lblKarsilama.Text = "Hoş geldiniz · " + DateTime.Today.ToString("d MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR"));

            try
            {
                DateTime bugun = DateTime.Today;
                DateTime ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
                DateTime grafikBasi = bugun.AddDays(-(GrafikGunu - 1));

                using (var context = new KlinikDbContext())
                {
                    List<Randevu> randevular = Veri(ServisFabrikasi.RandevuServisi(context).AralikListele(bugun, bugun.AddDays(1)));
                    List<Muayene> muayeneler = Veri(ServisFabrikasi.MuayeneServisi(context)
                        .DetayliListele(ayBasi < grafikBasi ? ayBasi : grafikBasi, bugun.AddDays(1)));
                    List<IlacSatiri> ilaclar = Veri(ServisFabrikasi.IlacServisi(context).Listele())
                        .Select(i => new IlacSatiri(i)).Where(i => i.Durum != "Normal").ToList();
                    List<AsiTakipSatiri> asilar = Veri(ServisFabrikasi.AsiKaydiServisi(context).TakipListesi(AsiTakipGunu))
                        .Select(k => new AsiTakipSatiri(k)).ToList();

                    List<Muayene> buAy = muayeneler.Where(m => m.Tarih >= ayBasi).ToList();
                    int bekleyen = randevular.Count(r => r.Durum == Entities.Enums.RandevuDurumu.Planlandi);
                    int geciken = asilar.Count(a => a.Durum == AsiTakipSatiri.Gecikmis);

                    kartRandevu.Guncelle(randevular.Count.ToString(), bekleyen + " tanesi bekliyor");
                    kartMuayene.Guncelle(buAy.Count.ToString(), ayBasi.ToString("MMMM", new System.Globalization.CultureInfo("tr-TR")) + " ayı");
                    kartCiro.Guncelle(buAy.Sum(m => m.ToplamTutar).ToString("N0") + " ₺", "muayene + ilaç");
                    kartStok.Guncelle(ilaclar.Count.ToString(), "kritik stok veya SKT");
                    kartAsi.Guncelle(geciken.ToString(), (asilar.Count - geciken) + " aşı yaklaşıyor");

                    gridRandevular.DataSource = randevular.Select(r => new GunlukRandevuSatiri(r)).ToList();
                    gridStok.DataSource = ilaclar.Select(i => new StokUyariSatiri(i)).ToList();
                    gridAsilar.DataSource = asilar;
                    SutunGizle(viewAsilar, "SonUygulama");

                    GrafigiDoldur(muayeneler.Where(m => m.Tarih >= grafikBasi).ToList(), grafikBasi);
                }
            }
            catch (Exception ex)
            {
                HataYonetimi.Kaydet(ex);
                Mesaj.Hata(this, "Özet bilgileri yüklenemedi:\n" + ex.Message);
            }
        }

        /// <summary>Servis sonucu başarısızsa mesajı hata olarak fırlatır; Yukle'deki catch tek yerden gösterir.</summary>
        private static List<T> Veri<T>(Business.Sonuclar.IslemSonucu<List<T>> sonuc)
        {
            if (!sonuc.Basarili)
            {
                throw new InvalidOperationException(sonuc.Mesaj);
            }
            return sonuc.Veri;
        }

        private static void SutunGizle(GridView view, string alan)
        {
            var sutun = view.Columns.ColumnByFieldName(alan);
            if (sutun != null)
            {
                sutun.Visible = false;
            }
        }

        private void GrafigiDoldur(List<Muayene> muayeneler, DateTime baslangic)
        {
            grafik.Series.Clear();
            var seri = new Series("Ciro", ViewType.Bar);
            seri.ArgumentScaleType = ScaleType.Qualitative;
            seri.LabelsVisibility = DefaultBoolean.True;
            seri.Label.TextPattern = "{V:N0}";

            for (DateTime gun = baslangic; gun <= DateTime.Today; gun = gun.AddDays(1))
            {
                double ciro = (double)muayeneler.Where(m => m.Tarih.Date == gun).Sum(m => m.ToplamTutar);
                seri.Points.Add(new SeriesPoint(gun.ToString("dd.MM"), new double[] { ciro }));
            }

            grafik.Series.Add(seri);
        }

        private void viewAsilar_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (viewAsilar.GetRow(e.RowHandle) is AsiTakipSatiri satir && satir.Durum == AsiTakipSatiri.Gecikmis)
            {
                e.Appearance.ForeColor = Color.FromArgb(196, 43, 28);
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
        }

        /// <summary>Ana sayfadaki renkli özet kartı: başlık, büyük sayı ve küçük açıklama.</summary>
        private sealed class OzetKarti : Panel
        {
            private readonly Label lblDeger = new Label();
            private readonly Label lblAciklama = new Label();

            public OzetKarti(string baslik, Color renk)
            {
                float olcek = DeviceDpi / 96f;
                Dock = DockStyle.Fill;
                Margin = new Padding(6);
                BackColor = renk;
                Padding = new Padding(14, 8, 8, 8);

                var lblBaslik = new Label
                {
                    Text = baslik.ToUpper(new System.Globalization.CultureInfo("tr-TR")),
                    Dock = DockStyle.Top, Height = (int)(20 * olcek), ForeColor = Color.FromArgb(235, 240, 250),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };
                lblDeger.Dock = DockStyle.Top;
                lblDeger.Height = (int)(42 * olcek);
                lblDeger.ForeColor = Color.White;
                lblDeger.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
                lblAciklama.Dock = DockStyle.Top;
                lblAciklama.Height = (int)(20 * olcek);
                lblAciklama.ForeColor = Color.FromArgb(225, 232, 245);
                lblAciklama.Font = new Font("Segoe UI", 8.5F);

                Controls.Add(lblAciklama);
                Controls.Add(lblDeger);
                Controls.Add(lblBaslik);
            }

            public void Guncelle(string deger, string aciklama)
            {
                lblDeger.Text = deger;
                lblAciklama.Text = aciklama;
            }
        }
    }
}
