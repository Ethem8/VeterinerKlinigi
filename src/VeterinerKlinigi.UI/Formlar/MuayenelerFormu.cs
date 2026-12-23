using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>Seçilen tarih aralığındaki muayeneler; yeni muayene, açma ve silme.</summary>
    public partial class MuayenelerFormu : TemelForm
    {
        public MuayenelerFormu()
        {
            InitializeComponent();
        }

        private void MuayenelerFormu_Load(object sender, EventArgs e)
        {
            dtBaslangic.DateTime = DateTime.Today.AddMonths(-6);
            dtBitis.DateTime = DateTime.Today;
            Listele(0);
        }

        protected override void VerileriYenile()
        {
            Listele(gridViewMuayeneler.GetFocusedRow() is MuayeneListeSatiri secili ? secili.Id : 0);
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele(0);
        }

        private void Listele(int secilecekId)
        {
            DateTime baslangic = dtBaslangic.DateTime.Date;
            DateTime bitis = dtBitis.DateTime.Date.AddDays(1); // bitiş günü dahil
            if (bitis <= baslangic)
            {
                Mesaj.Hata(this, "Bitiş tarihi başlangıçtan önce olamaz.");
                return;
            }

            List<MuayeneListeSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var servis = ServisFabrikasi.MuayeneServisi(context);
                var sonuc = chkSilinenler.Checked
                    ? servis.SilinenleriListele(baslangic, bitis)
                    : servis.DetayliListele(baslangic, bitis);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Muayeneler yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                satirlar = sonuc.Veri.Select(m => new MuayeneListeSatiri(m)).ToList();
            }

            gridMuayeneler.DataSource = satirlar;
            Bicimle("Tarih", FormatType.DateTime, "dd.MM.yyyy HH:mm");
            Bicimle("Ucret", FormatType.Numeric, "N2");
            Bicimle("IlacTutari", FormatType.Numeric, "N2");
            Bicimle("Toplam", FormatType.Numeric, "N2");
            gridViewMuayeneler.BestFitColumns();

            if (secilecekId != 0)
            {
                int satirNo = gridViewMuayeneler.LocateByValue("Id", secilecekId);
                if (satirNo >= 0)
                {
                    gridViewMuayeneler.FocusedRowHandle = satirNo;
                }
            }

            lblOzet.Text = chkSilinenler.Checked
                ? satirlar.Count + " silinmiş muayene"
                : satirlar.Count + " muayene  ·  Toplam ciro: " + satirlar.Sum(s => s.Toplam).ToString("N2") + " ₺";
        }

        private void Bicimle(string alan, FormatType tip, string bicim)
        {
            GridColumn sutun = gridViewMuayeneler.Columns.ColumnByFieldName(alan);
            if (sutun != null)
            {
                sutun.DisplayFormat.FormatType = tip;
                sutun.DisplayFormat.FormatString = bicim;
            }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            using (var form = new MuayeneFormu())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    Listele(0);
                }
            }
        }

        private void btnAc_Click(object sender, EventArgs e)
        {
            SeciliyiAc();
        }

        private void gridViewMuayeneler_DoubleClick(object sender, EventArgs e)
        {
            var bilgi = gridViewMuayeneler.CalcHitInfo(gridMuayeneler.PointToClient(MousePosition));
            if (bilgi.InRow && !chkSilinenler.Checked)
            {
                SeciliyiAc();
            }
        }

        private void SeciliyiAc()
        {
            if (!(gridViewMuayeneler.GetFocusedRow() is MuayeneListeSatiri secili))
            {
                Mesaj.Hata(this, "Önce listeden bir muayene seçin.");
                return;
            }

            using (var form = new MuayeneFormu(secili.Id))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    Listele(secili.Id);
                }
            }
        }

        /// <summary>Silinenler görünümünde sadece "Geri Al" kullanılabilir.</summary>
        private void chkSilinenler_CheckedChanged(object sender, EventArgs e)
        {
            bool silinenler = chkSilinenler.Checked;
            btnGeriAl.Visible = silinenler;
            btnYeni.Enabled = !silinenler;
            btnAc.Enabled = !silinenler;
            btnSil.Enabled = !silinenler;
            Listele(0);
        }

        private void btnGeriAl_Click(object sender, EventArgs e)
        {
            if (!(gridViewMuayeneler.GetFocusedRow() is MuayeneListeSatiri secili))
            {
                Mesaj.Hata(this, "Önce listeden geri alınacak muayeneyi seçin.");
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.MuayeneServisi(context).GeriYukle(secili.Id);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }

            // Geri alınan kayıt normal listede seçili gelsin.
            chkSilinenler.Checked = false;
            Listele(secili.Id);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!(gridViewMuayeneler.GetFocusedRow() is MuayeneListeSatiri secili))
            {
                Mesaj.Hata(this, "Önce listeden bir muayene seçin.");
                return;
            }
            if (!Mesaj.Onay(this, secili.Hasta + " hastasının " + secili.Tarih.ToString("dd.MM.yyyy") + " tarihli muayenesi silinsin mi?"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.MuayeneServisi(context).Sil(secili.Id);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }
            Listele(0);
        }
    }
}
