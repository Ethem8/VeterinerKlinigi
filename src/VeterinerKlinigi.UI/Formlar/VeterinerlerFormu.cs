using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraLayout;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Klinikteki veteriner hekimlerin listelendiği, eklendiği, güncellendiği ve silindiği ekran.
    /// Veteriner de Sahip gibi soyut Kisi sınıfından türer; ad/telefon/e-posta doğrulaması ortak.
    /// </summary>
    public partial class VeterinerlerFormu : TemelForm
    {
        private int _seciliId;
        private DateTime _seciliOlusturulmaTarihi;

        public VeterinerlerFormu()
        {
            InitializeComponent();
        }

        private void VeterinerlerFormu_Load(object sender, EventArgs e)
        {
            layoutDetay.BeginUpdate();
            try
            {
                Root.AddItem("Adı *", txtAd);
                Root.AddItem("Soyadı *", txtSoyad);
                Root.AddItem("Telefon *", txtTelefon);
                Root.AddItem("E-posta", txtEposta);
                Root.AddItem("Diploma No *", txtDiploma);
                Root.AddItem("Uzmanlık Alanı", txtUzmanlik);
                Root.AddItem(new EmptySpaceItem());
            }
            finally
            {
                layoutDetay.EndUpdate();
            }

            Listele(0);
        }

        private void Listele(int secilecekId)
        {
            List<VeterinerSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.VeterinerServisi(context).Listele();
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Veterinerler yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                satirlar = sonuc.Veri.OrderBy(v => v.Ad).ThenBy(v => v.Soyad)
                                .Select(v => new VeterinerSatiri(v)).ToList();
            }

            gridVeterinerler.DataSource = satirlar;
            gridViewVeterinerler.BestFitColumns();

            int satirNo = gridViewVeterinerler.LocateByValue("Id", secilecekId);
            if (secilecekId != 0 && satirNo >= 0)
            {
                gridViewVeterinerler.FocusedRowHandle = satirNo;
            }

            if (gridViewVeterinerler.GetFocusedRow() is VeterinerSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
            else
            {
                FormuTemizle();
            }
        }

        private void gridViewVeterinerler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (gridViewVeterinerler.GetFocusedRow() is VeterinerSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
        }

        private void DetayiDoldur(Veteriner veteriner)
        {
            _seciliId = veteriner.Id;
            _seciliOlusturulmaTarihi = veteriner.OlusturulmaTarihi;

            txtAd.Text = veteriner.Ad;
            txtSoyad.Text = veteriner.Soyad;
            txtTelefon.Text = veteriner.Telefon;
            txtEposta.Text = veteriner.Eposta;
            txtDiploma.Text = veteriner.DiplomaNo;
            txtUzmanlik.Text = veteriner.UzmanlikAlani;

            grpDetay.Text = "Veteriner Bilgileri — " + veteriner.AdSoyad;
            btnSil.Enabled = true;
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            _seciliOlusturulmaTarihi = DateTime.Now;

            txtAd.Text = string.Empty;
            txtSoyad.Text = string.Empty;
            txtTelefon.Text = string.Empty;
            txtEposta.Text = string.Empty;
            txtDiploma.Text = string.Empty;
            txtUzmanlik.Text = string.Empty;

            grpDetay.Text = "Yeni Veteriner";
            btnSil.Enabled = false;
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            txtAd.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Veteriner veteriner;
            try
            {
                veteriner = new Veteriner
                {
                    Id = _seciliId,
                    Ad = txtAd.Text,
                    Soyad = txtSoyad.Text,
                    Telefon = txtTelefon.Text,
                    Eposta = txtEposta.Text,
                    DiplomaNo = txtDiploma.Text,
                    UzmanlikAlani = string.IsNullOrWhiteSpace(txtUzmanlik.Text) ? null : txtUzmanlik.Text.Trim()
                };
                if (_seciliId != 0)
                {
                    veteriner.OlusturulmaTarihi = _seciliOlusturulmaTarihi;
                }
            }
            catch (ArgumentException ex)
            {
                Mesaj.Hata(this, ex.Message.Split(" (Parameter")[0]);
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var servis = ServisFabrikasi.VeterinerServisi(context);
                var sonuc = veteriner.Id == 0 ? servis.Ekle(veteriner) : servis.Guncelle(veteriner);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }

            Listele(veteriner.Id);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == 0)
            {
                Mesaj.Hata(this, "Önce listeden silinecek veterineri seçin.");
                return;
            }
            if (!Mesaj.Onay(this, txtAd.Text.Trim() + " " + txtSoyad.Text.Trim() + " adlı veteriner silinsin mi?"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.VeterinerServisi(context).Sil(_seciliId);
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
