namespace VeterinerKlinigi.UI.Formlar
{
    partial class AsiKaydiFormu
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
            layoutDetay = new DevExpress.XtraLayout.LayoutControl();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            lkpHayvan = new DevExpress.XtraEditors.LookUpEdit();
            lkpAsi = new DevExpress.XtraEditors.LookUpEdit();
            lkpVeteriner = new DevExpress.XtraEditors.LookUpEdit();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            txtSeriNo = new DevExpress.XtraEditors.TextEdit();
            lblSonraki = new DevExpress.XtraEditors.LabelControl();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)layoutDetay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            SuspendLayout();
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
            // Alanlar (LayoutControl'e AsiKaydiFormu_Load'da yerleştirilir)
            //
            lkpHayvan.Name = "lkpHayvan";
            lkpHayvan.EditValueChanged += lkpHayvan_EditValueChanged;
            lkpAsi.Name = "lkpAsi";
            lkpAsi.EditValueChanged += SecimDegisti;
            lkpVeteriner.Name = "lkpVeteriner";
            dtTarih.Name = "dtTarih";
            dtTarih.EditValueChanged += SecimDegisti;
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Properties.MaxLength = 50;
            lblSonraki.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            lblSonraki.Appearance.Options.UseFont = true;
            lblSonraki.Name = "lblSonraki";
            lblSonraki.Text = "Sonraki doz:";
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnVazgec);
            pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new System.Drawing.Size(480, 50);
            //
            // btnKaydet
            //
            btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKaydet.Location = new System.Drawing.Point(262, 10);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(100, 30);
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnVazgec
            //
            btnVazgec.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(368, 10);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(100, 30);
            btnVazgec.Text = "Vazgeç";
            //
            // AsiKaydiFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(480, 300);
            Controls.Add(layoutDetay);
            Controls.Add(pnlButonlar);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AsiKaydiFormu";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Aşı Kaydı";
            Load += AsiKaydiFormu_Load;
            ((System.ComponentModel.ISupportInitialize)layoutDetay).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutDetay;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.LookUpEdit lkpHayvan;
        private DevExpress.XtraEditors.LookUpEdit lkpAsi;
        private DevExpress.XtraEditors.LookUpEdit lkpVeteriner;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.TextEdit txtSeriNo;
        private DevExpress.XtraEditors.LabelControl lblSonraki;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
