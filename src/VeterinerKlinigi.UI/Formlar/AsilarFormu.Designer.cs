namespace VeterinerKlinigi.UI.Formlar
{
    partial class AsilarFormu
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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            tabGenel = new DevExpress.XtraTab.XtraTabControl();
            tabTakip = new DevExpress.XtraTab.XtraTabPage();
            tabKayitlar = new DevExpress.XtraTab.XtraTabPage();
            tabTurler = new DevExpress.XtraTab.XtraTabPage();
            pnlTur = new DevExpress.XtraEditors.PanelControl();
            txtAsiAd = new DevExpress.XtraEditors.TextEdit();
            lkpAsiTur = new DevExpress.XtraEditors.LookUpEdit();
            spnTekrar = new DevExpress.XtraEditors.SpinEdit();
            lblGun = new DevExpress.XtraEditors.LabelControl();
            btnYeniKayit = new DevExpress.XtraEditors.SimpleButton();
            btnKayitSil = new DevExpress.XtraEditors.SimpleButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            btnAsiEkle = new DevExpress.XtraEditors.SimpleButton();
            btnAsiGuncelle = new DevExpress.XtraEditors.SimpleButton();
            btnAsiSil = new DevExpress.XtraEditors.SimpleButton();
            gridTakip = new DevExpress.XtraGrid.GridControl();
            gridViewTakip = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridKayitlar = new DevExpress.XtraGrid.GridControl();
            gridViewKayitlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridTurler = new DevExpress.XtraGrid.GridControl();
            gridViewTurler = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabGenel).BeginInit();
            tabGenel.SuspendLayout();
            tabTakip.SuspendLayout();
            tabKayitlar.SuspendLayout();
            tabTurler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlTur).BeginInit();
            pnlTur.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTakip).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTakip).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridKayitlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewKayitlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridTurler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTurler).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(btnYeniKayit);
            pnlUst.Controls.Add(btnKayitSil);
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1000, 50);
            //
            // lblOzet
            //
            lblOzet.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            lblOzet.Appearance.Options.UseFont = true;
            lblOzet.Location = new System.Drawing.Point(340, 17);
            lblOzet.Name = "lblOzet";
            lblOzet.Text = "";
            //
            // tabGenel
            //
            tabGenel.Dock = System.Windows.Forms.DockStyle.Fill;
            tabGenel.Name = "tabGenel";
            tabGenel.SelectedTabPage = tabTakip;
            tabGenel.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] { tabTakip, tabKayitlar, tabTurler });
            //
            // tabTakip
            //
            tabTakip.Controls.Add(gridTakip);
            tabTakip.Name = "tabTakip";
            tabTakip.Text = "Aşı Takibi";
            //
            // tabKayitlar
            //
            tabKayitlar.Controls.Add(gridKayitlar);
            tabKayitlar.Name = "tabKayitlar";
            tabKayitlar.Text = "Tüm Aşı Kayıtları";
            //
            // tabTurler
            //
            tabTurler.Controls.Add(gridTurler);
            tabTurler.Controls.Add(pnlTur);
            tabTurler.Name = "tabTurler";
            tabTurler.Text = "Aşı Türleri";
            //
            // gridTakip
            //
            gridTakip.Dock = System.Windows.Forms.DockStyle.Fill;
            gridTakip.MainView = gridViewTakip;
            gridTakip.Name = "gridTakip";
            gridTakip.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewTakip });
            gridViewTakip.GridControl = gridTakip;
            gridViewTakip.Name = "gridViewTakip";
            gridViewTakip.OptionsBehavior.Editable = false;
            gridViewTakip.OptionsView.ShowAutoFilterRow = true;
            gridViewTakip.OptionsView.ShowGroupPanel = false;
            //
            // gridKayitlar
            //
            gridKayitlar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridKayitlar.MainView = gridViewKayitlar;
            gridKayitlar.Name = "gridKayitlar";
            gridKayitlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewKayitlar });
            gridViewKayitlar.GridControl = gridKayitlar;
            gridViewKayitlar.Name = "gridViewKayitlar";
            gridViewKayitlar.OptionsBehavior.Editable = false;
            gridViewKayitlar.OptionsView.ShowAutoFilterRow = true;
            gridViewKayitlar.OptionsView.ShowGroupPanel = false;
            //
            // gridTurler
            //
            gridTurler.Dock = System.Windows.Forms.DockStyle.Fill;
            gridTurler.MainView = gridViewTurler;
            gridTurler.Name = "gridTurler";
            gridTurler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewTurler });
            gridViewTurler.GridControl = gridTurler;
            gridViewTurler.Name = "gridViewTurler";
            gridViewTurler.OptionsBehavior.Editable = false;
            gridViewTurler.OptionsView.ShowAutoFilterRow = true;
            gridViewTurler.OptionsView.ShowGroupPanel = false;
            gridViewTakip.RowStyle += gridViewTakip_RowStyle;
            gridViewTurler.FocusedRowChanged += gridViewTurler_FocusedRowChanged;
            //
            // pnlTur
            //
            pnlTur.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlTur.Controls.Add(txtAsiAd);
            pnlTur.Controls.Add(lkpAsiTur);
            pnlTur.Controls.Add(spnTekrar);
            pnlTur.Controls.Add(lblGun);
            pnlTur.Controls.Add(btnAsiEkle);
            pnlTur.Controls.Add(btnAsiGuncelle);
            pnlTur.Controls.Add(btnAsiSil);
            pnlTur.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlTur.Name = "pnlTur";
            pnlTur.Size = new System.Drawing.Size(1000, 50);
            //
            // txtAsiAd
            //
            txtAsiAd.Location = new System.Drawing.Point(10, 13);
            txtAsiAd.Name = "txtAsiAd";
            txtAsiAd.Properties.MaxLength = 100;
            txtAsiAd.Properties.NullValuePrompt = "Aşı adı";
            txtAsiAd.Size = new System.Drawing.Size(200, 24);
            //
            // lkpAsiTur
            //
            lkpAsiTur.Location = new System.Drawing.Point(216, 13);
            lkpAsiTur.Name = "lkpAsiTur";
            lkpAsiTur.Size = new System.Drawing.Size(140, 24);
            //
            // spnTekrar
            //
            spnTekrar.Location = new System.Drawing.Point(362, 13);
            spnTekrar.Name = "spnTekrar";
            spnTekrar.Size = new System.Drawing.Size(70, 24);
            //
            // lblGun
            //
            lblGun.Location = new System.Drawing.Point(438, 17);
            lblGun.Name = "lblGun";
            lblGun.Text = "gün";
            //
            // btnYeniKayit
            //
            btnYeniKayit.Location = new System.Drawing.Point(10, 10);
            btnYeniKayit.Name = "btnYeniKayit";
            btnYeniKayit.Size = new System.Drawing.Size(130, 30);
            btnYeniKayit.Text = "Yeni Aşı Kaydı";
            btnYeniKayit.Click += btnYeniKayit_Click;
            //
            // btnKayitSil
            //
            btnKayitSil.Location = new System.Drawing.Point(146, 10);
            btnKayitSil.Name = "btnKayitSil";
            btnKayitSil.Size = new System.Drawing.Size(90, 30);
            btnKayitSil.Text = "Kaydı Sil";
            btnKayitSil.Click += btnKayitSil_Click;
            //
            // btnYenile
            //
            btnYenile.Location = new System.Drawing.Point(242, 10);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new System.Drawing.Size(80, 30);
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            //
            // btnAsiEkle
            //
            btnAsiEkle.Location = new System.Drawing.Point(470, 10);
            btnAsiEkle.Name = "btnAsiEkle";
            btnAsiEkle.Size = new System.Drawing.Size(70, 30);
            btnAsiEkle.Text = "Ekle";
            btnAsiEkle.Click += btnAsiEkle_Click;
            //
            // btnAsiGuncelle
            //
            btnAsiGuncelle.Location = new System.Drawing.Point(546, 10);
            btnAsiGuncelle.Name = "btnAsiGuncelle";
            btnAsiGuncelle.Size = new System.Drawing.Size(80, 30);
            btnAsiGuncelle.Text = "Güncelle";
            btnAsiGuncelle.Click += btnAsiGuncelle_Click;
            //
            // btnAsiSil
            //
            btnAsiSil.Location = new System.Drawing.Point(632, 10);
            btnAsiSil.Name = "btnAsiSil";
            btnAsiSil.Size = new System.Drawing.Size(60, 30);
            btnAsiSil.Text = "Sil";
            btnAsiSil.Click += btnAsiSil_Click;
            //
            // AsilarFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 600);
            Controls.Add(tabGenel);
            Controls.Add(pnlUst);
            Name = "AsilarFormu";
            Text = "Aşılar";
            Load += AsilarFormu_Load;
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabGenel).EndInit();
            tabGenel.ResumeLayout(false);
            tabTakip.ResumeLayout(false);
            tabKayitlar.ResumeLayout(false);
            tabTurler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlTur).EndInit();
            pnlTur.ResumeLayout(false);
            pnlTur.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridTakip).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTakip).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridKayitlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewKayitlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridTurler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTurler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraTab.XtraTabControl tabGenel;
        private DevExpress.XtraTab.XtraTabPage tabTakip;
        private DevExpress.XtraTab.XtraTabPage tabKayitlar;
        private DevExpress.XtraTab.XtraTabPage tabTurler;
        private DevExpress.XtraEditors.PanelControl pnlTur;
        private DevExpress.XtraEditors.TextEdit txtAsiAd;
        private DevExpress.XtraEditors.LookUpEdit lkpAsiTur;
        private DevExpress.XtraEditors.SpinEdit spnTekrar;
        private DevExpress.XtraEditors.LabelControl lblGun;
        private DevExpress.XtraEditors.SimpleButton btnYeniKayit;
        private DevExpress.XtraEditors.SimpleButton btnKayitSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnAsiEkle;
        private DevExpress.XtraEditors.SimpleButton btnAsiGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnAsiSil;
        private DevExpress.XtraGrid.GridControl gridTakip;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewTakip;
        private DevExpress.XtraGrid.GridControl gridKayitlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewKayitlar;
        private DevExpress.XtraGrid.GridControl gridTurler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewTurler;
    }
}
