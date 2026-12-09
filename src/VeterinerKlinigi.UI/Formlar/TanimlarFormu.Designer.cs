namespace VeterinerKlinigi.UI.Formlar
{
    partial class TanimlarFormu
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
            grpTurler = new DevExpress.XtraEditors.GroupControl();
            gridTurler = new DevExpress.XtraGrid.GridControl();
            gridViewTurler = new DevExpress.XtraGrid.Views.Grid.GridView();
            pnlTur = new DevExpress.XtraEditors.PanelControl();
            txtTurAd = new DevExpress.XtraEditors.TextEdit();
            btnTurEkle = new DevExpress.XtraEditors.SimpleButton();
            btnTurGuncelle = new DevExpress.XtraEditors.SimpleButton();
            btnTurSil = new DevExpress.XtraEditors.SimpleButton();
            grpIrklar = new DevExpress.XtraEditors.GroupControl();
            gridIrklar = new DevExpress.XtraGrid.GridControl();
            gridViewIrklar = new DevExpress.XtraGrid.Views.Grid.GridView();
            pnlIrk = new DevExpress.XtraEditors.PanelControl();
            txtIrkAd = new DevExpress.XtraEditors.TextEdit();
            btnIrkEkle = new DevExpress.XtraEditors.SimpleButton();
            btnIrkGuncelle = new DevExpress.XtraEditors.SimpleButton();
            btnIrkSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)grpTurler).BeginInit();
            grpTurler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTurler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTurler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlTur).BeginInit();
            pnlTur.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtTurAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpIrklar).BeginInit();
            grpIrklar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridIrklar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewIrklar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlIrk).BeginInit();
            pnlIrk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtIrkAd.Properties).BeginInit();
            SuspendLayout();
            //
            // grpTurler
            //
            grpTurler.Controls.Add(gridTurler);
            grpTurler.Controls.Add(pnlTur);
            grpTurler.Dock = System.Windows.Forms.DockStyle.Left;
            grpTurler.Name = "grpTurler";
            grpTurler.Size = new System.Drawing.Size(420, 520);
            grpTurler.Text = "Türler";
            //
            // gridTurler
            //
            gridTurler.Dock = System.Windows.Forms.DockStyle.Fill;
            gridTurler.MainView = gridViewTurler;
            gridTurler.Name = "gridTurler";
            gridTurler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewTurler });
            //
            // gridViewTurler
            //
            gridViewTurler.GridControl = gridTurler;
            gridViewTurler.Name = "gridViewTurler";
            gridViewTurler.OptionsBehavior.Editable = false;
            gridViewTurler.OptionsView.ShowGroupPanel = false;
            gridViewTurler.OptionsView.ShowAutoFilterRow = true;
            gridViewTurler.FocusedRowChanged += gridViewTurler_FocusedRowChanged;
            //
            // pnlTur
            //
            pnlTur.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlTur.Controls.Add(txtTurAd);
            pnlTur.Controls.Add(btnTurEkle);
            pnlTur.Controls.Add(btnTurGuncelle);
            pnlTur.Controls.Add(btnTurSil);
            pnlTur.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlTur.Name = "pnlTur";
            pnlTur.Size = new System.Drawing.Size(416, 50);
            //
            // txtTurAd
            //
            txtTurAd.Location = new System.Drawing.Point(10, 13);
            txtTurAd.Name = "txtTurAd";
            txtTurAd.Properties.MaxLength = 50;
            txtTurAd.Properties.NullValuePrompt = "Tür adı";
            txtTurAd.Size = new System.Drawing.Size(150, 24);
            //
            // btnTurEkle
            //
            btnTurEkle.Location = new System.Drawing.Point(168, 10);
            btnTurEkle.Name = "btnTurEkle";
            btnTurEkle.Size = new System.Drawing.Size(70, 30);
            btnTurEkle.Text = "Ekle";
            btnTurEkle.Click += btnTurEkle_Click;
            //
            // btnTurGuncelle
            //
            btnTurGuncelle.Location = new System.Drawing.Point(244, 10);
            btnTurGuncelle.Name = "btnTurGuncelle";
            btnTurGuncelle.Size = new System.Drawing.Size(90, 30);
            btnTurGuncelle.Text = "Adı Değiştir";
            btnTurGuncelle.Click += btnTurGuncelle_Click;
            //
            // btnTurSil
            //
            btnTurSil.Location = new System.Drawing.Point(340, 10);
            btnTurSil.Name = "btnTurSil";
            btnTurSil.Size = new System.Drawing.Size(66, 30);
            btnTurSil.Text = "Sil";
            btnTurSil.Click += btnTurSil_Click;
            //
            // grpIrklar
            //
            grpIrklar.Controls.Add(gridIrklar);
            grpIrklar.Controls.Add(pnlIrk);
            grpIrklar.Dock = System.Windows.Forms.DockStyle.Fill;
            grpIrklar.Name = "grpIrklar";
            grpIrklar.Text = "Irklar";
            //
            // gridIrklar
            //
            gridIrklar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridIrklar.MainView = gridViewIrklar;
            gridIrklar.Name = "gridIrklar";
            gridIrklar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewIrklar });
            //
            // gridViewIrklar
            //
            gridViewIrklar.GridControl = gridIrklar;
            gridViewIrklar.Name = "gridViewIrklar";
            gridViewIrklar.OptionsBehavior.Editable = false;
            gridViewIrklar.OptionsView.ShowGroupPanel = false;
            gridViewIrklar.OptionsView.ShowAutoFilterRow = true;
            gridViewIrklar.FocusedRowChanged += gridViewIrklar_FocusedRowChanged;
            //
            // pnlIrk
            //
            pnlIrk.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlIrk.Controls.Add(txtIrkAd);
            pnlIrk.Controls.Add(btnIrkEkle);
            pnlIrk.Controls.Add(btnIrkGuncelle);
            pnlIrk.Controls.Add(btnIrkSil);
            pnlIrk.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlIrk.Name = "pnlIrk";
            pnlIrk.Size = new System.Drawing.Size(416, 50);
            //
            // txtIrkAd
            //
            txtIrkAd.Location = new System.Drawing.Point(10, 13);
            txtIrkAd.Name = "txtIrkAd";
            txtIrkAd.Properties.MaxLength = 50;
            txtIrkAd.Properties.NullValuePrompt = "Irk adı";
            txtIrkAd.Size = new System.Drawing.Size(150, 24);
            //
            // btnIrkEkle
            //
            btnIrkEkle.Location = new System.Drawing.Point(168, 10);
            btnIrkEkle.Name = "btnIrkEkle";
            btnIrkEkle.Size = new System.Drawing.Size(70, 30);
            btnIrkEkle.Text = "Ekle";
            btnIrkEkle.Click += btnIrkEkle_Click;
            //
            // btnIrkGuncelle
            //
            btnIrkGuncelle.Location = new System.Drawing.Point(244, 10);
            btnIrkGuncelle.Name = "btnIrkGuncelle";
            btnIrkGuncelle.Size = new System.Drawing.Size(90, 30);
            btnIrkGuncelle.Text = "Adı Değiştir";
            btnIrkGuncelle.Click += btnIrkGuncelle_Click;
            //
            // btnIrkSil
            //
            btnIrkSil.Location = new System.Drawing.Point(340, 10);
            btnIrkSil.Name = "btnIrkSil";
            btnIrkSil.Size = new System.Drawing.Size(66, 30);
            btnIrkSil.Text = "Sil";
            btnIrkSil.Click += btnIrkSil_Click;
            //
            // TanimlarFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 520);
            Controls.Add(grpIrklar);
            Controls.Add(grpTurler);
            Name = "TanimlarFormu";
            Text = "Tür ve Irk Tanımları";
            Load += TanimlarFormu_Load;
            ((System.ComponentModel.ISupportInitialize)grpTurler).EndInit();
            grpTurler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTurler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTurler).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlTur).EndInit();
            pnlTur.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtTurAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpIrklar).EndInit();
            grpIrklar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridIrklar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewIrklar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlIrk).EndInit();
            pnlIrk.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtIrkAd.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpTurler;
        private DevExpress.XtraGrid.GridControl gridTurler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewTurler;
        private DevExpress.XtraEditors.PanelControl pnlTur;
        private DevExpress.XtraEditors.TextEdit txtTurAd;
        private DevExpress.XtraEditors.SimpleButton btnTurEkle;
        private DevExpress.XtraEditors.SimpleButton btnTurGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnTurSil;
        private DevExpress.XtraEditors.GroupControl grpIrklar;
        private DevExpress.XtraGrid.GridControl gridIrklar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewIrklar;
        private DevExpress.XtraEditors.PanelControl pnlIrk;
        private DevExpress.XtraEditors.TextEdit txtIrkAd;
        private DevExpress.XtraEditors.SimpleButton btnIrkEkle;
        private DevExpress.XtraEditors.SimpleButton btnIrkGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnIrkSil;
    }
}
