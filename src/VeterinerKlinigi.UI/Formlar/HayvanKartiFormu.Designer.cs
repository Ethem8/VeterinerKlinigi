namespace VeterinerKlinigi.UI.Formlar
{
    partial class HayvanKartiFormu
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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            lblNotlar = new DevExpress.XtraEditors.LabelControl();
            tabGecmis = new DevExpress.XtraTab.XtraTabControl();
            tabRandevular = new DevExpress.XtraTab.XtraTabPage();
            gridRandevular = new DevExpress.XtraGrid.GridControl();
            gridViewRandevular = new DevExpress.XtraGrid.Views.Grid.GridView();
            tabMuayeneler = new DevExpress.XtraTab.XtraTabPage();
            gridMuayeneler = new DevExpress.XtraGrid.GridControl();
            gridViewMuayeneler = new DevExpress.XtraGrid.Views.Grid.GridView();
            tabAsilar = new DevExpress.XtraTab.XtraTabPage();
            gridAsilar = new DevExpress.XtraGrid.GridControl();
            gridViewAsilar = new DevExpress.XtraGrid.Views.Grid.GridView();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabGecmis).BeginInit();
            tabGecmis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRandevular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRandevular).BeginInit();
            tabRandevular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridMuayeneler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMuayeneler).BeginInit();
            tabMuayeneler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridAsilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewAsilar).BeginInit();
            tabAsilar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblBilgi);
            pnlUst.Controls.Add(lblNotlar);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(900, 170);
            //
            // lblBaslik
            //
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(16, 12);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Hasta";
            //
            // lblBilgi
            //
            lblBilgi.AllowHtmlString = true;
            lblBilgi.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblBilgi.Appearance.Options.UseFont = true;
            lblBilgi.Appearance.Options.UseTextOptions = true;
            lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblBilgi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBilgi.Location = new System.Drawing.Point(16, 54);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new System.Drawing.Size(420, 110);
            //
            // lblNotlar
            //
            lblNotlar.AllowHtmlString = true;
            lblNotlar.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblNotlar.Appearance.Options.UseFont = true;
            lblNotlar.Appearance.Options.UseTextOptions = true;
            lblNotlar.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblNotlar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblNotlar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblNotlar.Location = new System.Drawing.Point(450, 54);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Size = new System.Drawing.Size(430, 110);
            //
            // tabGecmis
            //
            tabGecmis.Dock = System.Windows.Forms.DockStyle.Fill;
            tabGecmis.Name = "tabGecmis";
            tabGecmis.SelectedTabPage = tabRandevular;
            tabGecmis.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] { tabRandevular, tabMuayeneler, tabAsilar });
            //
            // tabRandevular
            //
            tabRandevular.Controls.Add(gridRandevular);
            tabRandevular.Name = "tabRandevular";
            tabRandevular.Text = "Randevular";
            //
            // gridRandevular
            //
            gridRandevular.Dock = System.Windows.Forms.DockStyle.Fill;
            gridRandevular.MainView = gridViewRandevular;
            gridRandevular.Name = "gridRandevular";
            gridRandevular.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewRandevular });
            //
            // gridViewRandevular
            //
            gridViewRandevular.GridControl = gridRandevular;
            gridViewRandevular.Name = "gridViewRandevular";
            gridViewRandevular.OptionsBehavior.Editable = false;
            gridViewRandevular.OptionsView.ShowGroupPanel = false;
            gridViewRandevular.OptionsView.ShowIndicator = false;
            //
            // tabMuayeneler
            //
            tabMuayeneler.Controls.Add(gridMuayeneler);
            tabMuayeneler.Name = "tabMuayeneler";
            tabMuayeneler.Text = "Muayeneler";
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
            gridViewMuayeneler.OptionsView.ShowGroupPanel = false;
            gridViewMuayeneler.OptionsView.ShowIndicator = false;
            //
            // tabAsilar
            //
            tabAsilar.Controls.Add(gridAsilar);
            tabAsilar.Name = "tabAsilar";
            tabAsilar.Text = "Aşılar";
            //
            // gridAsilar
            //
            gridAsilar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridAsilar.MainView = gridViewAsilar;
            gridAsilar.Name = "gridAsilar";
            gridAsilar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewAsilar });
            //
            // gridViewAsilar
            //
            gridViewAsilar.GridControl = gridAsilar;
            gridViewAsilar.Name = "gridViewAsilar";
            gridViewAsilar.OptionsBehavior.Editable = false;
            gridViewAsilar.OptionsView.ShowGroupPanel = false;
            gridViewAsilar.OptionsView.ShowIndicator = false;
            //
            // pnlAlt
            //
            pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAlt.Controls.Add(btnKapat);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new System.Drawing.Size(900, 50);
            //
            // btnKapat
            //
            btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(778, 10);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(110, 30);
            btnKapat.Text = "Kapat";
            //
            // HayvanKartiFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(900, 560);
            Controls.Add(tabGecmis);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            MinimizeBox = false;
            Name = "HayvanKartiFormu";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Hasta Kartı";
            Load += HayvanKartiFormu_Load;
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabGecmis).EndInit();
            tabGecmis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRandevular).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRandevular).EndInit();
            tabRandevular.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridMuayeneler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMuayeneler).EndInit();
            tabMuayeneler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridAsilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewAsilar).EndInit();
            tabAsilar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            pnlAlt.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.LabelControl lblNotlar;
        private DevExpress.XtraTab.XtraTabControl tabGecmis;
        private DevExpress.XtraTab.XtraTabPage tabRandevular;
        private DevExpress.XtraGrid.GridControl gridRandevular;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewRandevular;
        private DevExpress.XtraTab.XtraTabPage tabMuayeneler;
        private DevExpress.XtraGrid.GridControl gridMuayeneler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewMuayeneler;
        private DevExpress.XtraTab.XtraTabPage tabAsilar;
        private DevExpress.XtraGrid.GridControl gridAsilar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewAsilar;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
