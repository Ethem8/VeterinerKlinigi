namespace VeterinerKlinigi.UI.Formlar
{
    partial class MuayeneFormu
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
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            memoSikayet = new DevExpress.XtraEditors.MemoEdit();
            memoBulgular = new DevExpress.XtraEditors.MemoEdit();
            txtTani = new DevExpress.XtraEditors.TextEdit();
            memoTedavi = new DevExpress.XtraEditors.MemoEdit();
            spnUcret = new DevExpress.XtraEditors.SpinEdit();
            memoAiOzet = new DevExpress.XtraEditors.MemoEdit();
            btnAiDegerlendir = new DevExpress.XtraEditors.SimpleButton();
            btnAiOzet = new DevExpress.XtraEditors.SimpleButton();
            lblAi = new DevExpress.XtraEditors.LabelControl();
            grpRecete = new DevExpress.XtraEditors.GroupControl();
            gridRecete = new DevExpress.XtraGrid.GridControl();
            gridViewRecete = new DevExpress.XtraGrid.Views.Grid.GridView();
            pnlIlacEkle = new DevExpress.XtraEditors.PanelControl();
            lkpIlac = new DevExpress.XtraEditors.LookUpEdit();
            spnMiktar = new DevExpress.XtraEditors.SpinEdit();
            txtDoz = new DevExpress.XtraEditors.TextEdit();
            btnIlacEkle = new DevExpress.XtraEditors.SimpleButton();
            pnlReceteAlt = new DevExpress.XtraEditors.PanelControl();
            btnIlacCikar = new DevExpress.XtraEditors.SimpleButton();
            btnReceteDuzelt = new DevExpress.XtraEditors.SimpleButton();
            lblToplam = new DevExpress.XtraEditors.LabelControl();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnYazdir = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)layoutDetay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpRecete).BeginInit();
            grpRecete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRecete).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRecete).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlIlacEkle).BeginInit();
            pnlIlacEkle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlReceteAlt).BeginInit();
            pnlReceteAlt.SuspendLayout();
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
            // Muayene alanları (LayoutControl'e MuayeneFormu.DuzeniKur metodunda yerleştirilir)
            //
            lkpHayvan.Name = "lkpHayvan";
            lkpVeteriner.Name = "lkpVeteriner";
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Tarih:";
            memoSikayet.Name = "memoSikayet";
            memoBulgular.Name = "memoBulgular";
            memoBulgular.Properties.NullValuePrompt = "Ateş, kilo, gözlem, muayene bulguları...";
            txtTani.Name = "txtTani";
            txtTani.Properties.MaxLength = 200;
            memoTedavi.Name = "memoTedavi";
            spnUcret.Name = "spnUcret";
            spnUcret.EditValueChanged += spnUcret_EditValueChanged;
            memoAiOzet.Name = "memoAiOzet";
            memoAiOzet.Properties.NullValuePrompt = "\"Yapay Zeka: Özetle\" ile doldurulabilir, elle de düzenlenebilir.";
            //
            // grpRecete
            //
            grpRecete.Controls.Add(gridRecete);
            grpRecete.Controls.Add(pnlIlacEkle);
            grpRecete.Controls.Add(pnlReceteAlt);
            grpRecete.Dock = System.Windows.Forms.DockStyle.Right;
            grpRecete.Name = "grpRecete";
            grpRecete.Size = new System.Drawing.Size(460, 560);
            grpRecete.Text = "Reçete";
            //
            // gridRecete
            //
            gridRecete.Dock = System.Windows.Forms.DockStyle.Fill;
            gridRecete.MainView = gridViewRecete;
            gridRecete.Name = "gridRecete";
            gridRecete.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewRecete });
            //
            // gridViewRecete
            //
            gridViewRecete.GridControl = gridRecete;
            gridViewRecete.Name = "gridViewRecete";
            gridViewRecete.OptionsBehavior.Editable = false;
            gridViewRecete.OptionsView.ShowGroupPanel = false;
            gridViewRecete.OptionsView.ShowIndicator = false;
            //
            // pnlIlacEkle
            //
            pnlIlacEkle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlIlacEkle.Controls.Add(lkpIlac);
            pnlIlacEkle.Controls.Add(spnMiktar);
            pnlIlacEkle.Controls.Add(txtDoz);
            pnlIlacEkle.Controls.Add(btnIlacEkle);
            pnlIlacEkle.Dock = System.Windows.Forms.DockStyle.Top;
            pnlIlacEkle.Name = "pnlIlacEkle";
            pnlIlacEkle.Size = new System.Drawing.Size(456, 72);
            //
            // lkpIlac
            //
            lkpIlac.Location = new System.Drawing.Point(8, 8);
            lkpIlac.Name = "lkpIlac";
            lkpIlac.Size = new System.Drawing.Size(438, 24);
            //
            // spnMiktar
            //
            spnMiktar.Location = new System.Drawing.Point(8, 40);
            spnMiktar.Name = "spnMiktar";
            spnMiktar.Size = new System.Drawing.Size(70, 24);
            //
            // txtDoz
            //
            txtDoz.Location = new System.Drawing.Point(84, 40);
            txtDoz.Name = "txtDoz";
            txtDoz.Properties.MaxLength = 100;
            txtDoz.Properties.NullValuePrompt = "Kullanım, ör. günde 2 kez, 5 gün";
            txtDoz.Size = new System.Drawing.Size(266, 24);
            //
            // btnIlacEkle
            //
            btnIlacEkle.Location = new System.Drawing.Point(356, 38);
            btnIlacEkle.Name = "btnIlacEkle";
            btnIlacEkle.Size = new System.Drawing.Size(90, 28);
            btnIlacEkle.Text = "Reçeteye Ekle";
            btnIlacEkle.Click += btnIlacEkle_Click;
            //
            // pnlReceteAlt
            //
            pnlReceteAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlReceteAlt.Controls.Add(btnIlacCikar);
            pnlReceteAlt.Controls.Add(btnReceteDuzelt);
            pnlReceteAlt.Controls.Add(lblToplam);
            pnlReceteAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlReceteAlt.Name = "pnlReceteAlt";
            pnlReceteAlt.Size = new System.Drawing.Size(456, 70);
            //
            // btnIlacCikar
            //
            btnIlacCikar.Location = new System.Drawing.Point(8, 6);
            btnIlacCikar.Name = "btnIlacCikar";
            btnIlacCikar.Size = new System.Drawing.Size(130, 28);
            btnIlacCikar.Text = "Seçili İlacı Çıkar";
            btnIlacCikar.Click += btnIlacCikar_Click;
            //
            // btnReceteDuzelt
            //
            btnReceteDuzelt.Location = new System.Drawing.Point(146, 6);
            btnReceteDuzelt.Name = "btnReceteDuzelt";
            btnReceteDuzelt.Size = new System.Drawing.Size(130, 28);
            btnReceteDuzelt.Text = "Reçeteyi Düzelt";
            btnReceteDuzelt.Visible = false;
            btnReceteDuzelt.Click += btnReceteDuzelt_Click;
            //
            // lblToplam
            //
            lblToplam.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            lblToplam.Appearance.Options.UseFont = true;
            lblToplam.Location = new System.Drawing.Point(8, 44);
            lblToplam.Name = "lblToplam";
            lblToplam.Text = "Toplam";
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnAiDegerlendir);
            pnlButonlar.Controls.Add(btnAiOzet);
            pnlButonlar.Controls.Add(lblAi);
            pnlButonlar.Controls.Add(btnYazdir);
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnVazgec);
            pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new System.Drawing.Size(1000, 50);
            //
            // btnAiDegerlendir
            //
            btnAiDegerlendir.Location = new System.Drawing.Point(12, 10);
            btnAiDegerlendir.Name = "btnAiDegerlendir";
            btnAiDegerlendir.Size = new System.Drawing.Size(200, 30);
            btnAiDegerlendir.Text = "Yapay Zeka: Ön Değerlendirme";
            btnAiDegerlendir.Click += btnAiDegerlendir_Click;
            //
            // btnAiOzet
            //
            btnAiOzet.Location = new System.Drawing.Point(218, 10);
            btnAiOzet.Name = "btnAiOzet";
            btnAiOzet.Size = new System.Drawing.Size(150, 30);
            btnAiOzet.Text = "Yapay Zeka: Özetle";
            btnAiOzet.Click += btnAiOzet_Click;
            //
            // lblAi
            //
            lblAi.Appearance.ForeColor = System.Drawing.Color.Gray;
            lblAi.Appearance.Options.UseForeColor = true;
            lblAi.Location = new System.Drawing.Point(378, 18);
            lblAi.Name = "lblAi";
            lblAi.Text = "";
            //
            // btnYazdir
            //
            btnYazdir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnYazdir.Location = new System.Drawing.Point(658, 10);
            btnYazdir.Name = "btnYazdir";
            btnYazdir.Size = new System.Drawing.Size(110, 30);
            btnYazdir.Text = "Yazdır";
            btnYazdir.Visible = false;
            btnYazdir.Click += btnYazdir_Click;
            //
            // btnKaydet
            //
            btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKaydet.Location = new System.Drawing.Point(774, 10);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(110, 30);
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnVazgec
            //
            btnVazgec.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(890, 10);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(100, 30);
            btnVazgec.Text = "Vazgeç";
            //
            // MuayeneFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(1000, 610);
            Controls.Add(layoutDetay);
            Controls.Add(grpRecete);
            Controls.Add(pnlButonlar);
            MinimizeBox = false;
            Name = "MuayeneFormu";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Muayene";
            Load += MuayeneFormu_Load;
            FormClosing += MuayeneFormu_FormClosing;
            ((System.ComponentModel.ISupportInitialize)layoutDetay).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpRecete).EndInit();
            grpRecete.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRecete).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRecete).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlIlacEkle).EndInit();
            pnlIlacEkle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlReceteAlt).EndInit();
            pnlReceteAlt.ResumeLayout(false);
            pnlReceteAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutDetay;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.LookUpEdit lkpHayvan;
        private DevExpress.XtraEditors.LookUpEdit lkpVeteriner;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.MemoEdit memoSikayet;
        private DevExpress.XtraEditors.MemoEdit memoBulgular;
        private DevExpress.XtraEditors.TextEdit txtTani;
        private DevExpress.XtraEditors.MemoEdit memoTedavi;
        private DevExpress.XtraEditors.SpinEdit spnUcret;
        private DevExpress.XtraEditors.MemoEdit memoAiOzet;
        private DevExpress.XtraEditors.SimpleButton btnAiDegerlendir;
        private DevExpress.XtraEditors.SimpleButton btnAiOzet;
        private DevExpress.XtraEditors.LabelControl lblAi;
        private DevExpress.XtraEditors.GroupControl grpRecete;
        private DevExpress.XtraGrid.GridControl gridRecete;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewRecete;
        private DevExpress.XtraEditors.PanelControl pnlIlacEkle;
        private DevExpress.XtraEditors.LookUpEdit lkpIlac;
        private DevExpress.XtraEditors.SpinEdit spnMiktar;
        private DevExpress.XtraEditors.TextEdit txtDoz;
        private DevExpress.XtraEditors.SimpleButton btnIlacEkle;
        private DevExpress.XtraEditors.PanelControl pnlReceteAlt;
        private DevExpress.XtraEditors.SimpleButton btnIlacCikar;
        private DevExpress.XtraEditors.SimpleButton btnReceteDuzelt;
        private DevExpress.XtraEditors.LabelControl lblToplam;
        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnYazdir;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
