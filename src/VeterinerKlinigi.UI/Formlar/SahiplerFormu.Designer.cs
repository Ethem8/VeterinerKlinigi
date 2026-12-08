namespace VeterinerKlinigi.UI.Formlar
{
    partial class SahiplerFormu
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
            gridSahipler = new DevExpress.XtraGrid.GridControl();
            gridViewSahipler = new DevExpress.XtraGrid.Views.Grid.GridView();
            grpDetay = new DevExpress.XtraEditors.GroupControl();
            layoutDetay = new DevExpress.XtraLayout.LayoutControl();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            txtEposta = new DevExpress.XtraEditors.TextEdit();
            memoAdres = new DevExpress.XtraEditors.MemoEdit();
            memoNotlar = new DevExpress.XtraEditors.MemoEdit();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridSahipler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSahipler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpDetay).BeginInit();
            grpDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)layoutDetay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            SuspendLayout();
            //
            // gridSahipler
            //
            gridSahipler.Dock = System.Windows.Forms.DockStyle.Fill;
            gridSahipler.MainView = gridViewSahipler;
            gridSahipler.Name = "gridSahipler";
            gridSahipler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewSahipler });
            //
            // gridViewSahipler
            //
            gridViewSahipler.GridControl = gridSahipler;
            gridViewSahipler.Name = "gridViewSahipler";
            gridViewSahipler.OptionsBehavior.Editable = false;
            gridViewSahipler.OptionsView.ShowAutoFilterRow = true;
            gridViewSahipler.OptionsView.ShowGroupPanel = false;
            gridViewSahipler.FocusedRowChanged += gridViewSahipler_FocusedRowChanged;
            //
            // grpDetay
            //
            grpDetay.Controls.Add(layoutDetay);
            grpDetay.Controls.Add(pnlButonlar);
            grpDetay.Dock = System.Windows.Forms.DockStyle.Right;
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new System.Drawing.Size(380, 560);
            grpDetay.Text = "Sahip Bilgileri";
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
            // txtAd, txtSoyad, txtTelefon, txtEposta, memoAdres, memoNotlar
            // (LayoutControl'e SahiplerFormu.DetayDuzeniniKur metodunda yerleştirilir)
            //
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Properties.MaxLength = 50;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Properties.MaxLength = 15;
            txtTelefon.Properties.NullValuePrompt = "05XXXXXXXXX";
            txtEposta.Name = "txtEposta";
            txtEposta.Properties.MaxLength = 100;
            memoAdres.Name = "memoAdres";
            memoNotlar.Name = "memoNotlar";
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnYeni);
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnSil);
            pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new System.Drawing.Size(376, 50);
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
            // SahiplerFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 560);
            Controls.Add(gridSahipler);
            Controls.Add(grpDetay);
            Name = "SahiplerFormu";
            Text = "Sahipler";
            Load += SahiplerFormu_Load;
            ((System.ComponentModel.ISupportInitialize)gridSahipler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSahipler).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpDetay).EndInit();
            grpDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)layoutDetay).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridSahipler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSahipler;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraLayout.LayoutControl layoutDetay;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.TextEdit txtEposta;
        private DevExpress.XtraEditors.MemoEdit memoAdres;
        private DevExpress.XtraEditors.MemoEdit memoNotlar;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnSil;
    }
}
