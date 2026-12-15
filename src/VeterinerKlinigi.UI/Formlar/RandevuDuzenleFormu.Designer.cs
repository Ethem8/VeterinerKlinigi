namespace VeterinerKlinigi.UI.Formlar
{
    partial class RandevuDuzenleFormu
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
            lkpVeteriner = new DevExpress.XtraEditors.LookUpEdit();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            cmbSaat = new DevExpress.XtraEditors.ComboBoxEdit();
            cmbSure = new DevExpress.XtraEditors.ComboBoxEdit();
            txtNeden = new DevExpress.XtraEditors.TextEdit();
            cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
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
            // Bilgi alanları (LayoutControl'e RandevuDuzenleFormu.DuzeniKur metodunda yerleştirilir)
            //
            lkpHayvan.Name = "lkpHayvan";
            lkpVeteriner.Name = "lkpVeteriner";
            dtTarih.Name = "dtTarih";
            cmbSaat.Name = "cmbSaat";
            cmbSure.Name = "cmbSure";
            txtNeden.Name = "txtNeden";
            txtNeden.Properties.MaxLength = 200;
            txtNeden.Properties.NullValuePrompt = "ör. Aşı, kusma şikayeti, kontrol";
            cmbDurum.Name = "cmbDurum";
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnSil);
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnVazgec);
            pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new System.Drawing.Size(480, 50);
            //
            // btnSil
            //
            btnSil.Location = new System.Drawing.Point(12, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(90, 30);
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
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
            // RandevuDuzenleFormu
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(480, 330);
            Controls.Add(layoutDetay);
            Controls.Add(pnlButonlar);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RandevuDuzenleFormu";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Randevu";
            Load += RandevuDuzenleFormu_Load;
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
        private DevExpress.XtraEditors.LookUpEdit lkpVeteriner;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSaat;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSure;
        private DevExpress.XtraEditors.TextEdit txtNeden;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
