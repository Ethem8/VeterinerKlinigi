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
            gridHayvanlar = new DevExpress.XtraGrid.GridControl();
            gridViewHayvanlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridHayvanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHayvanlar).BeginInit();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            lblBaslik.Text = "Hastalar (Hayvanlar)";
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
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 600);
            Controls.Add(gridHayvanlar);
            Controls.Add(lblBaslik);
            Name = "AnaForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Veteriner Kliniği Yönetim Sistemi";
            Load += AnaForm_Load;
            FormClosed += AnaForm_FormClosed;
            ((System.ComponentModel.ISupportInitialize)gridHayvanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHayvanlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridHayvanlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewHayvanlar;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
    }
}
