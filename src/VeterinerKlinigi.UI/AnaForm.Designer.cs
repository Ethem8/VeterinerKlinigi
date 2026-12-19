namespace VeterinerKlinigi.UI
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnAnaSayfa = new DevExpress.XtraBars.BarButtonItem();
            btnRandevuRaporu = new DevExpress.XtraBars.BarButtonItem();
            btnMuayeneRaporu = new DevExpress.XtraBars.BarButtonItem();
            btnExcel = new DevExpress.XtraBars.BarButtonItem();
            btnListeYazdir = new DevExpress.XtraBars.BarButtonItem();
            btnSahipler = new DevExpress.XtraBars.BarButtonItem();
            btnHastalar = new DevExpress.XtraBars.BarButtonItem();
            bsiVeritabani = new DevExpress.XtraBars.BarStaticItem();
            bsiTarih = new DevExpress.XtraBars.BarStaticItem();
            bsiAi = new DevExpress.XtraBars.BarStaticItem();
            btnTanimlar = new DevExpress.XtraBars.BarButtonItem();
            btnRandevular = new DevExpress.XtraBars.BarButtonItem();
            btnMuayeneler = new DevExpress.XtraBars.BarButtonItem();
            btnAsilar = new DevExpress.XtraBars.BarButtonItem();
            btnStok = new DevExpress.XtraBars.BarButtonItem();
            btnVeterinerler = new DevExpress.XtraBars.BarButtonItem();
            pageKlinik = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpGenel = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpRaporlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpKayitlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpAyarlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpStok = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            statusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            tabbedMdi = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(components);
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tabbedMdi).BeginInit();
            SuspendLayout();
            //
            // ribbon
            //
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { btnSahipler, btnHastalar, bsiVeritabani, btnTanimlar, btnRandevular, btnVeterinerler, btnMuayeneler, btnAsilar, btnStok, bsiTarih, bsiAi, btnAnaSayfa, btnRandevuRaporu, btnMuayeneRaporu, btnExcel, btnListeYazdir });
            ribbon.MaxItemId = 17;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { pageKlinik });
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            ribbon.StatusBar = statusBar;
            //
            // btnRandevuRaporu
            //
            btnRandevuRaporu.Caption = "Günlük Randevu Listesi";
            btnRandevuRaporu.Id = 13;
            btnRandevuRaporu.Name = "btnRandevuRaporu";
            btnRandevuRaporu.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRandevuRaporu.ItemClick += btnRandevuRaporu_ItemClick;
            //
            // btnMuayeneRaporu
            //
            btnMuayeneRaporu.Caption = "Muayene ve Ciro Raporu";
            btnMuayeneRaporu.Id = 14;
            btnMuayeneRaporu.Name = "btnMuayeneRaporu";
            btnMuayeneRaporu.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMuayeneRaporu.ItemClick += btnMuayeneRaporu_ItemClick;
            //
            // btnExcel
            //
            btnExcel.Caption = "Excel'e Aktar";
            btnExcel.Id = 15;
            btnExcel.Name = "btnExcel";
            btnExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            btnExcel.ItemClick += btnExcel_ItemClick;
            //
            // btnListeYazdir
            //
            btnListeYazdir.Caption = "Listeyi Yazdır";
            btnListeYazdir.Id = 16;
            btnListeYazdir.Name = "btnListeYazdir";
            btnListeYazdir.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
            btnListeYazdir.ItemClick += btnListeYazdir_ItemClick;
            //
            // btnAnaSayfa
            //
            btnAnaSayfa.Caption = "Ana Sayfa";
            btnAnaSayfa.Id = 12;
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAnaSayfa.ItemClick += btnAnaSayfa_ItemClick;
            //
            // btnSahipler
            //
            btnSahipler.Caption = "Sahipler";
            btnSahipler.Id = 1;
            btnSahipler.Name = "btnSahipler";
            btnSahipler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSahipler.ItemClick += btnSahipler_ItemClick;
            //
            // btnHastalar
            //
            btnHastalar.Caption = "Hastalar";
            btnHastalar.Id = 2;
            btnHastalar.Name = "btnHastalar";
            btnHastalar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnHastalar.ItemClick += btnHastalar_ItemClick;
            //
            // btnRandevular
            //
            btnRandevular.Caption = "Randevular";
            btnRandevular.Id = 5;
            btnRandevular.Name = "btnRandevular";
            btnRandevular.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRandevular.ItemClick += btnRandevular_ItemClick;
            //
            // btnMuayeneler
            //
            btnMuayeneler.Caption = "Muayeneler";
            btnMuayeneler.Id = 7;
            btnMuayeneler.Name = "btnMuayeneler";
            btnMuayeneler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMuayeneler.ItemClick += btnMuayeneler_ItemClick;
            //
            // btnAsilar
            //
            btnAsilar.Caption = "Aşılar";
            btnAsilar.Id = 8;
            btnAsilar.Name = "btnAsilar";
            btnAsilar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAsilar.ItemClick += btnAsilar_ItemClick;
            //
            // btnStok
            //
            btnStok.Caption = "İlaç Stoğu";
            btnStok.Id = 9;
            btnStok.Name = "btnStok";
            btnStok.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnStok.ItemClick += btnStok_ItemClick;
            //
            // btnVeterinerler
            //
            btnVeterinerler.Caption = "Veterinerler";
            btnVeterinerler.Id = 6;
            btnVeterinerler.Name = "btnVeterinerler";
            btnVeterinerler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnVeterinerler.ItemClick += btnVeterinerler_ItemClick;
            //
            // btnTanimlar
            //
            btnTanimlar.Caption = "Tür ve Irklar";
            btnTanimlar.Id = 4;
            btnTanimlar.Name = "btnTanimlar";
            btnTanimlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnTanimlar.ItemClick += btnTanimlar_ItemClick;
            //
            // bsiTarih
            //
            bsiTarih.Id = 10;
            bsiTarih.Name = "bsiTarih";
            //
            // bsiAi
            //
            bsiAi.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            bsiAi.Id = 11;
            bsiAi.Name = "bsiAi";
            //
            // bsiVeritabani
            //
            bsiVeritabani.Caption = "Veritabanı";
            bsiVeritabani.Id = 3;
            bsiVeritabani.Name = "bsiVeritabani";
            //
            // pageKlinik
            //
            pageKlinik.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpGenel, grpKayitlar, grpStok, grpRaporlar, grpAyarlar });
            pageKlinik.Name = "pageKlinik";
            pageKlinik.Text = "Klinik";
            //
            // grpGenel
            //
            grpGenel.ItemLinks.Add(btnAnaSayfa);
            grpGenel.Name = "grpGenel";
            grpGenel.Text = "Genel";
            //
            // grpRaporlar
            //
            grpRaporlar.ItemLinks.Add(btnRandevuRaporu);
            grpRaporlar.ItemLinks.Add(btnMuayeneRaporu);
            grpRaporlar.ItemLinks.Add(btnExcel);
            grpRaporlar.ItemLinks.Add(btnListeYazdir);
            grpRaporlar.Name = "grpRaporlar";
            grpRaporlar.Text = "Raporlar";
            //
            // grpKayitlar
            //
            grpKayitlar.ItemLinks.Add(btnSahipler);
            grpKayitlar.ItemLinks.Add(btnHastalar);
            grpKayitlar.ItemLinks.Add(btnRandevular);
            grpKayitlar.ItemLinks.Add(btnMuayeneler);
            grpKayitlar.ItemLinks.Add(btnAsilar);
            grpKayitlar.Name = "grpKayitlar";
            grpKayitlar.Text = "Kayıtlar";
            //
            // grpStok
            //
            grpStok.ItemLinks.Add(btnStok);
            grpStok.Name = "grpStok";
            grpStok.Text = "Stok";
            //
            // grpAyarlar
            //
            grpAyarlar.ItemLinks.Add(btnVeterinerler);
            grpAyarlar.ItemLinks.Add(btnTanimlar);
            grpAyarlar.Name = "grpAyarlar";
            grpAyarlar.Text = "Tanımlar";
            //
            // statusBar
            //
            statusBar.ItemLinks.Add(bsiTarih);
            statusBar.ItemLinks.Add(bsiVeritabani);
            statusBar.ItemLinks.Add(bsiAi);
            statusBar.Name = "statusBar";
            statusBar.Ribbon = ribbon;
            //
            // tabbedMdi
            //
            tabbedMdi.MdiParent = this;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 720);
            Controls.Add(statusBar);
            Controls.Add(ribbon);
            IsMdiContainer = true;
            Name = "AnaForm";
            Ribbon = ribbon;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            StatusBar = statusBar;
            Text = "Veteriner Kliniği Yönetim Sistemi";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)tabbedMdi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.BarButtonItem btnAnaSayfa;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpGenel;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpRaporlar;
        private DevExpress.XtraBars.BarButtonItem btnRandevuRaporu;
        private DevExpress.XtraBars.BarButtonItem btnMuayeneRaporu;
        private DevExpress.XtraBars.BarButtonItem btnExcel;
        private DevExpress.XtraBars.BarButtonItem btnListeYazdir;
        private DevExpress.XtraBars.BarButtonItem btnSahipler;
        private DevExpress.XtraBars.BarButtonItem btnHastalar;
        private DevExpress.XtraBars.BarStaticItem bsiVeritabani;
        private DevExpress.XtraBars.BarStaticItem bsiTarih;
        private DevExpress.XtraBars.BarStaticItem bsiAi;
        private DevExpress.XtraBars.Ribbon.RibbonPage pageKlinik;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpKayitlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpAyarlar;
        private DevExpress.XtraBars.BarButtonItem btnTanimlar;
        private DevExpress.XtraBars.BarButtonItem btnRandevular;
        private DevExpress.XtraBars.BarButtonItem btnMuayeneler;
        private DevExpress.XtraBars.BarButtonItem btnAsilar;
        private DevExpress.XtraBars.BarButtonItem btnStok;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpStok;
        private DevExpress.XtraBars.BarButtonItem btnVeterinerler;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar statusBar;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager tabbedMdi;
    }
}
