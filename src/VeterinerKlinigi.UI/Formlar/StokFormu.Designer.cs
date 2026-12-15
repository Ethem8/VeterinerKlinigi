namespace VeterinerKlinigi.UI.Formlar
{
    partial class StokFormu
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
            gridIlaclar = new DevExpress.XtraGrid.GridControl();
            gridViewIlaclar = new DevExpress.XtraGrid.Views.Grid.GridView();
            grpDetay = new DevExpress.XtraEditors.GroupControl();
            layoutDetay = new DevExpress.XtraLayout.LayoutControl();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            txtEtken = new DevExpress.XtraEditors.TextEdit();
            cmbBirim = new DevExpress.XtraEditors.ComboBoxEdit();
            spnFiyat = new DevExpress.XtraEditors.SpinEdit();
            spnKritik = new DevExpress.XtraEditors.SpinEdit();
            dtSkt = new DevExpress.XtraEditors.DateEdit();
            spnStok = new DevExpress.XtraEditors.SpinEdit();
            spnGiris = new DevExpress.XtraEditors.SpinEdit();
            btnStokGirisi = new DevExpress.XtraEditors.SimpleButton();
            lblGiris = new DevExpress.XtraEditors.LabelControl();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridIlaclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewIlaclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpDetay).BeginInit();
            grpDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)layoutDetay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            SuspendLayout();
            //
            // gridIlaclar
            //
            gridIlaclar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridIlaclar.MainView = gridViewIlaclar;
            gridIlaclar.Name = "gridIlaclar";
            gridIlaclar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewIlaclar });
            //
            // gridViewIlaclar
            //
            gridViewIlaclar.GridControl = gridIlaclar;
            gridViewIlaclar.Name = "gridViewIlaclar";
            gridViewIlaclar.OptionsBehavior.Editable = false;
            gridViewIlaclar.OptionsView.ShowAutoFilterRow = true;
            gridViewIlaclar.OptionsView.ShowGroupPanel = false;
            gridViewIlaclar.FocusedRowChanged += gridViewIlaclar_FocusedRowChanged;
            gridViewIlaclar.RowStyle += gridViewIlaclar_RowStyle;
            //
            // grpDetay
            //
            grpDetay.Controls.Add(layoutDetay);
            grpDetay.Controls.Add(pnlButonlar);
            grpDetay.Dock = System.Windows.Forms.DockStyle.Right;
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new System.Drawing.Size(380, 560);
            grpDetay.Text = "İlaç Bilgileri";
            //
            // layoutDetay
            //
            layoutDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutDetay.Name = "layoutDetay";
            layoutDetay.Root = Root;
            //
            // Root
            //
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Name = "Root";
            //
            // Bilgi alanları (LayoutControl'e StokFormu_Load'da yerleştirilir)
            //
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 150;
            txtEtken.Name = "txtEtken";
            txtEtken.Properties.MaxLength = 150;
            cmbBirim.Name = "cmbBirim";
            spnFiyat.Name = "spnFiyat";
            spnKritik.Name = "spnKritik";
            dtSkt.Name = "dtSkt";
            spnStok.Name = "spnStok";
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnYeni);
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnSil);
            pnlButonlar.Controls.Add(lblGiris);
            pnlButonlar.Controls.Add(spnGiris);
            pnlButonlar.Controls.Add(btnStokGirisi);
            pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new System.Drawing.Size(376, 96);
            //
            // btnYeni
            //
            btnYeni.Location = new System.Drawing.Point(10, 10);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(110, 30);
            btnYeni.Text = "Yeni";
            btnYeni.Click += btnYeni_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new System.Drawing.Point(130, 10);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(110, 30);
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnSil
            //
            btnSil.Location = new System.Drawing.Point(250, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(110, 30);
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            //
            // lblGiris
            //
            lblGiris.Location = new System.Drawing.Point(10, 62);
            lblGiris.Name = "lblGiris";
            lblGiris.Text = "Depoya gelen:";
            //
            // spnGiris
            //
            spnGiris.Location = new System.Drawing.Point(100, 58);
            spnGiris.Name = "spnGiris";
            spnGiris.Size = new System.Drawing.Size(80, 24);
            //
            // btnStokGirisi
            //
            btnStokGirisi.Location = new System.Drawing.Point(188, 55);
            btnStokGirisi.Name = "btnStokGirisi";
            btnStokGirisi.Size = new System.Drawing.Size(172, 30);
            btnStokGirisi.Text = "Stoğa Ekle (Stok Girişi)";
            btnStokGirisi.Click += btnStokGirisi_Click;
            //
            // StokFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 560);
            Controls.Add(gridIlaclar);
            Controls.Add(grpDetay);
            Name = "StokFormu";
            Text = "İlaç Stoğu";
            Load += StokFormu_Load;
            ((System.ComponentModel.ISupportInitialize)gridIlaclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewIlaclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpDetay).EndInit();
            grpDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)layoutDetay).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridIlaclar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewIlaclar;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraLayout.LayoutControl layoutDetay;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.TextEdit txtEtken;
        private DevExpress.XtraEditors.ComboBoxEdit cmbBirim;
        private DevExpress.XtraEditors.SpinEdit spnFiyat;
        private DevExpress.XtraEditors.SpinEdit spnKritik;
        private DevExpress.XtraEditors.DateEdit dtSkt;
        private DevExpress.XtraEditors.SpinEdit spnStok;
        private DevExpress.XtraEditors.SpinEdit spnGiris;
        private DevExpress.XtraEditors.SimpleButton btnStokGirisi;
        private DevExpress.XtraEditors.LabelControl lblGiris;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnSil;
    }
}
