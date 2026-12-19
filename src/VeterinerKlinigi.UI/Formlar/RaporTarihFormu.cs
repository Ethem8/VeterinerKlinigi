using DevExpress.XtraEditors;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>Rapor için tarih (veya tarih aralığı) seçtiren küçük pencere.</summary>
    public class RaporTarihFormu : TemelForm
    {
        private readonly DateEdit dtBaslangic = new DateEdit();
        private readonly DateEdit dtBitis = new DateEdit();
        private readonly bool _aralik;

        /// <param name="aralik">true ise başlangıç ve bitiş, false ise tek gün sorulur.</param>
        public RaporTarihFormu(string baslik, bool aralik, DateTime baslangic, DateTime bitis)
        {
            _aralik = aralik;
            SuspendLayout();
            Text = baslik;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            ClientSize = new Size(400, aralik ? 160 : 120);

            int y = 18;
            Controls.Add(new LabelControl { Text = aralik ? "Başlangıç:" : "Tarih:", Location = new Point(18, y + 4) });
            dtBaslangic.Location = new Point(110, y);
            dtBaslangic.Size = new Size(270, 24);
            dtBaslangic.DateTime = baslangic;
            Controls.Add(dtBaslangic);

            if (aralik)
            {
                y += 36;
                Controls.Add(new LabelControl { Text = "Bitiş:", Location = new Point(18, y + 4) });
                dtBitis.Location = new Point(110, y);
                dtBitis.Size = new Size(270, 24);
                dtBitis.DateTime = bitis;
                Controls.Add(dtBitis);
            }

            y += 44;
            var btnTamam = new SimpleButton { Name = "btnRaporAl", Text = "Raporu Göster", Location = new Point(110, y), Size = new Size(150, 34) };
            var btnVazgec = new SimpleButton { Name = "btnVazgec", Text = "Vazgeç", Location = new Point(270, y), Size = new Size(110, 34), DialogResult = DialogResult.Cancel };
            btnTamam.Click += btnTamam_Click;
            Controls.Add(btnTamam);
            Controls.Add(btnVazgec);
            AcceptButton = btnTamam;
            CancelButton = btnVazgec;
            ResumeLayout(false); // ekran ölçeği (DPI) burada uygulanır
        }

        public DateTime Baslangic
        {
            get { return dtBaslangic.DateTime.Date; }
        }

        public DateTime Bitis
        {
            get { return _aralik ? dtBitis.DateTime.Date : dtBaslangic.DateTime.Date; }
        }

        private void btnTamam_Click(object sender, EventArgs e)
        {
            if (dtBaslangic.EditValue == null || (_aralik && dtBitis.EditValue == null))
            {
                Yardimcilar.Mesaj.Hata(this, "Tarih seçin.");
                return;
            }
            if (Bitis < Baslangic)
            {
                Yardimcilar.Mesaj.Hata(this, "Bitiş tarihi başlangıçtan önce olamaz.");
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
