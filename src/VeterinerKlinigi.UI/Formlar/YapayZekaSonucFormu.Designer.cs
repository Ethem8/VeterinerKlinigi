namespace VeterinerKlinigi.UI.Formlar
{
    partial class YapayZekaSonucFormu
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
            lblUyari = new DevExpress.XtraEditors.LabelControl();
            memoSonuc = new DevExpress.XtraEditors.MemoEdit();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnKopyala = new DevExpress.XtraEditors.SimpleButton();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            SuspendLayout();
            //
            // lblUyari
            //
            lblUyari.Appearance.ForeColor = System.Drawing.Color.FromArgb(150, 80, 0);
            lblUyari.Appearance.Options.UseForeColor = true;
            lblUyari.Appearance.Options.UseTextOptions = true;
            lblUyari.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblUyari.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            lblUyari.Dock = System.Windows.Forms.DockStyle.Top;
            lblUyari.Name = "lblUyari";
            lblUyari.Padding = new System.Windows.Forms.Padding(8);
            lblUyari.Size = new System.Drawing.Size(640, 40);
            //
            // memoSonuc
            //
            memoSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            memoSonuc.Name = "memoSonuc";
            memoSonuc.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            memoSonuc.Properties.Appearance.Options.UseFont = true;
            memoSonuc.Properties.ReadOnly = true;
            memoSonuc.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnKopyala);
            pnlButonlar.Controls.Add(btnKapat);
            pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new System.Drawing.Size(640, 50);
            //
            // btnKopyala
            //
            btnKopyala.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKopyala.Location = new System.Drawing.Point(414, 10);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new System.Drawing.Size(110, 30);
            btnKopyala.Text = "Kopyala";
            btnKopyala.Click += btnKopyala_Click;
            //
            // btnKapat
            //
            btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(530, 10);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(100, 30);
            btnKapat.Text = "Kapat";
            //
            // YapayZekaSonucFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(640, 560);
            Controls.Add(memoSonuc);
            Controls.Add(lblUyari);
            Controls.Add(pnlButonlar);
            MinimizeBox = false;
            Name = "YapayZekaSonucFormu";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yapay Zeka";
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblUyari;
        private DevExpress.XtraEditors.MemoEdit memoSonuc;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnKopyala;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
