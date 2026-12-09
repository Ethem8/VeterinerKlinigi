namespace VeterinerKlinigi.UI.Formlar
{
    partial class HastalarFormu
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
            gridHayvanlar = new DevExpress.XtraGrid.GridControl();
            gridViewHayvanlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            grpDetay = new DevExpress.XtraEditors.GroupControl();
            layoutDetay = new DevExpress.XtraLayout.LayoutControl();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            lkpSahip = new DevExpress.XtraEditors.LookUpEdit();
            lkpTur = new DevExpress.XtraEditors.LookUpEdit();
            lkpIrk = new DevExpress.XtraEditors.LookUpEdit();
            cmbCinsiyet = new DevExpress.XtraEditors.ComboBoxEdit();
            dtDogum = new DevExpress.XtraEditors.DateEdit();
            spnKilo = new DevExpress.XtraEditors.SpinEdit();
            txtMikrocip = new DevExpress.XtraEditors.TextEdit();
            chkKisir = new DevExpress.XtraEditors.CheckEdit();
            memoNotlar = new DevExpress.XtraEditors.MemoEdit();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnKart = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridHayvanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHayvanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpDetay).BeginInit();
            grpDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)layoutDetay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            SuspendLayout();
            //
            // gridHayvanlar
            //
            gridHayvanlar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridHayvanlar.MainView = gridViewHayvanlar;
            gridHayvanlar.Name = "gridHayvanlar";
            gridHayvanlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewHayvanlar });
            //
            // gridViewHayvanlar
            //
            gridViewHayvanlar.GridControl = gridHayvanlar;
            gridViewHayvanlar.Name = "gridViewHayvanlar";
            gridViewHayvanlar.OptionsBehavior.Editable = false;
            gridViewHayvanlar.OptionsView.ShowAutoFilterRow = true;
            gridViewHayvanlar.OptionsView.ShowGroupPanel = true;
            gridViewHayvanlar.FocusedRowChanged += gridViewHayvanlar_FocusedRowChanged;
            gridViewHayvanlar.DoubleClick += gridViewHayvanlar_DoubleClick;
            //
            // grpDetay
            //
            grpDetay.Controls.Add(layoutDetay);
            grpDetay.Controls.Add(pnlButonlar);
            grpDetay.Dock = System.Windows.Forms.DockStyle.Right;
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new System.Drawing.Size(380, 560);
            grpDetay.Text = "Hasta Bilgileri";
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
            // Bilgi alanları (LayoutControl'e HastalarFormu.DetayDuzeniniKur metodunda yerleştirilir)
            //
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            lkpSahip.Name = "lkpSahip";
            lkpTur.Name = "lkpTur";
            lkpTur.EditValueChanged += lkpTur_EditValueChanged;
            lkpIrk.Name = "lkpIrk";
            cmbCinsiyet.Name = "cmbCinsiyet";
            dtDogum.Name = "dtDogum";
            spnKilo.Name = "spnKilo";
            txtMikrocip.Name = "txtMikrocip";
            txtMikrocip.Properties.MaxLength = 15;
            txtMikrocip.Properties.NullValuePrompt = "15 haneli numara (isteğe bağlı)";
            chkKisir.Name = "chkKisir";
            chkKisir.Properties.Caption = "Kısırlaştırıldı";
            memoNotlar.Name = "memoNotlar";
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnYeni);
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnSil);
            pnlButonlar.Controls.Add(btnKart);
            pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new System.Drawing.Size(376, 50);
            //
            // btnYeni
            //
            btnYeni.Location = new System.Drawing.Point(10, 10);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(80, 30);
            btnYeni.Text = "Yeni";
            btnYeni.Click += btnYeni_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new System.Drawing.Point(96, 10);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(80, 30);
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnSil
            //
            btnSil.Location = new System.Drawing.Point(182, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(80, 30);
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            //
            // btnKart
            //
            btnKart.Location = new System.Drawing.Point(268, 10);
            btnKart.Name = "btnKart";
            btnKart.Size = new System.Drawing.Size(98, 30);
            btnKart.Text = "Hasta Kartı";
            btnKart.Click += btnKart_Click;
            //
            // HastalarFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 560);
            Controls.Add(gridHayvanlar);
            Controls.Add(grpDetay);
            Name = "HastalarFormu";
            Text = "Hastalar";
            Load += HastalarFormu_Load;
            Activated += HastalarFormu_Activated;
            ((System.ComponentModel.ISupportInitialize)gridHayvanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHayvanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpDetay).EndInit();
            grpDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)layoutDetay).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridHayvanlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewHayvanlar;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraLayout.LayoutControl layoutDetay;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LookUpEdit lkpSahip;
        private DevExpress.XtraEditors.LookUpEdit lkpTur;
        private DevExpress.XtraEditors.LookUpEdit lkpIrk;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCinsiyet;
        private DevExpress.XtraEditors.DateEdit dtDogum;
        private DevExpress.XtraEditors.SpinEdit spnKilo;
        private DevExpress.XtraEditors.TextEdit txtMikrocip;
        private DevExpress.XtraEditors.CheckEdit chkKisir;
        private DevExpress.XtraEditors.MemoEdit memoNotlar;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnKart;
    }
}
