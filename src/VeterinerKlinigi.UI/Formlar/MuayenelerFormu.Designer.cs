namespace VeterinerKlinigi.UI.Formlar
{
    partial class MuayenelerFormu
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
            gridMuayeneler = new DevExpress.XtraGrid.GridControl();
            gridViewMuayeneler = new DevExpress.XtraGrid.Views.Grid.GridView();
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            dtBaslangic = new DevExpress.XtraEditors.DateEdit();
            dtBitis = new DevExpress.XtraEditors.DateEdit();
            btnListele = new DevExpress.XtraEditors.SimpleButton();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnAc = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            chkSilinenler = new DevExpress.XtraEditors.CheckEdit();
            btnGeriAl = new DevExpress.XtraEditors.SimpleButton();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridMuayeneler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMuayeneler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            SuspendLayout();
            //
            // gridMuayeneler
            //
            gridMuayeneler.Dock = System.Windows.Forms.DockStyle.Fill;
            gridMuayeneler.MainView = gridViewMuayeneler;
            gridMuayeneler.Name = "gridMuayeneler";
            gridMuayeneler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewMuayeneler });
            //
            // gridViewMuayeneler
            //
            gridViewMuayeneler.GridControl = gridMuayeneler;
            gridViewMuayeneler.Name = "gridViewMuayeneler";
            gridViewMuayeneler.OptionsBehavior.Editable = false;
            gridViewMuayeneler.OptionsView.ShowAutoFilterRow = true;
            gridViewMuayeneler.OptionsView.ShowGroupPanel = true;
            gridViewMuayeneler.DoubleClick += gridViewMuayeneler_DoubleClick;
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(dtBaslangic);
            pnlUst.Controls.Add(dtBitis);
            pnlUst.Controls.Add(btnListele);
            pnlUst.Controls.Add(btnYeni);
            pnlUst.Controls.Add(btnAc);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(chkSilinenler);
            pnlUst.Controls.Add(btnGeriAl);
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1100, 50);
            //
            // dtBaslangic
            //
            dtBaslangic.Location = new System.Drawing.Point(10, 13);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Size = new System.Drawing.Size(130, 24);
            //
            // dtBitis
            //
            dtBitis.Location = new System.Drawing.Point(150, 13);
            dtBitis.Name = "dtBitis";
            dtBitis.Size = new System.Drawing.Size(130, 24);
            //
            // btnListele
            //
            btnListele.Location = new System.Drawing.Point(290, 10);
            btnListele.Name = "btnListele";
            btnListele.Size = new System.Drawing.Size(80, 30);
            btnListele.Text = "Listele";
            btnListele.Click += btnListele_Click;
            //
            // btnYeni
            //
            btnYeni.Location = new System.Drawing.Point(390, 10);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(110, 30);
            btnYeni.Text = "Yeni Muayene";
            btnYeni.Click += btnYeni_Click;
            //
            // btnAc
            //
            btnAc.Location = new System.Drawing.Point(506, 10);
            btnAc.Name = "btnAc";
            btnAc.Size = new System.Drawing.Size(100, 30);
            btnAc.Text = "Aç / Düzenle";
            btnAc.Click += btnAc_Click;
            //
            // btnSil
            //
            btnSil.Location = new System.Drawing.Point(612, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(70, 30);
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            //
            // chkSilinenler
            //
            chkSilinenler.Location = new System.Drawing.Point(692, 15);
            chkSilinenler.Name = "chkSilinenler";
            chkSilinenler.Properties.Caption = "Silinenleri göster";
            chkSilinenler.Size = new System.Drawing.Size(130, 20);
            chkSilinenler.CheckedChanged += chkSilinenler_CheckedChanged;
            //
            // btnGeriAl
            //
            btnGeriAl.Location = new System.Drawing.Point(826, 10);
            btnGeriAl.Name = "btnGeriAl";
            btnGeriAl.Size = new System.Drawing.Size(90, 30);
            btnGeriAl.Text = "Geri Al";
            btnGeriAl.Visible = false;
            btnGeriAl.Click += btnGeriAl_Click;
            //
            // lblOzet
            //
            lblOzet.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            lblOzet.Appearance.Options.UseFont = true;
            lblOzet.Location = new System.Drawing.Point(930, 17);
            lblOzet.Name = "lblOzet";
            lblOzet.Text = "";
            //
            // MuayenelerFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 600);
            Controls.Add(gridMuayeneler);
            Controls.Add(pnlUst);
            Name = "MuayenelerFormu";
            Text = "Muayeneler";
            Load += MuayenelerFormu_Load;
            ((System.ComponentModel.ISupportInitialize)gridMuayeneler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMuayeneler).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridMuayeneler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewMuayeneler;
        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.DateEdit dtBaslangic;
        private DevExpress.XtraEditors.DateEdit dtBitis;
        private DevExpress.XtraEditors.SimpleButton btnListele;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnAc;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.CheckEdit chkSilinenler;
        private DevExpress.XtraEditors.SimpleButton btnGeriAl;
        private DevExpress.XtraEditors.LabelControl lblOzet;
    }
}
