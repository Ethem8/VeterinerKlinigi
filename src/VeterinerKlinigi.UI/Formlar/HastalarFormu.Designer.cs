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
            ((System.ComponentModel.ISupportInitialize)gridHayvanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHayvanlar).BeginInit();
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
            //
            // HastalarFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 500);
            Controls.Add(gridHayvanlar);
            Name = "HastalarFormu";
            Text = "Hastalar";
            Load += HastalarFormu_Load;
            ((System.ComponentModel.ISupportInitialize)gridHayvanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHayvanlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridHayvanlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewHayvanlar;
    }
}
