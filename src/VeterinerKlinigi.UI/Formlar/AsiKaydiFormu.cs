using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Yapılan aşıyı kaydeder. Hasta seçilince aşı listesinde sadece o türe uygun aşılar görünür;
    /// sonraki doz tarihi seçime göre önizlenir (kesin hesap AsiKaydiServisi'nde).
    /// </summary>
    public partial class AsiKaydiFormu : TemelForm
    {
        private readonly int _onerilenHayvanId;
        private Dictionary<int, int> _hayvanTurleri = new Dictionary<int, int>();
        private Dictionary<int, Asi> _asilar = new Dictionary<int, Asi>();
        private List<SecimOgesi> _tumAsilar = new List<SecimOgesi>();

        public AsiKaydiFormu(int onerilenHayvanId = 0)
        {
            _onerilenHayvanId = onerilenHayvanId;
            InitializeComponent();
        }

        private void AsiKaydiFormu_Load(object sender, EventArgs e)
        {
            LookUpAyarla(lkpHayvan, "Hasta seçin");
            LookUpAyarla(lkpAsi, "Önce hastayı seçin");
            LookUpAyarla(lkpVeteriner, "Veteriner seçin");
            dtTarih.Properties.MaxValue = DateTime.Today;
            dtTarih.DateTime = DateTime.Today;

            layoutDetay.BeginUpdate();
            try
            {
                Root.AddItem("Hasta *", lkpHayvan);
                Root.AddItem("Aşı *", lkpAsi);
                Root.AddItem("Veteriner *", lkpVeteriner);
                Root.AddItem("Uygulama Tarihi *", dtTarih);
                Root.AddItem("Seri / Lot No", txtSeriNo);
                LayoutControlItem sonraki = Root.AddItem(string.Empty, lblSonraki);
                sonraki.TextVisible = false;
                Root.AddItem(new EmptySpaceItem());
            }
            finally
            {
                layoutDetay.EndUpdate();
            }

            using (var context = new KlinikDbContext())
            {
                var hayvanlar = ServisFabrikasi.HayvanServisi(context).DetayliListele();
                var asilar = ServisFabrikasi.AsiServisi(context).Listele();
                var veterinerler = ServisFabrikasi.VeterinerServisi(context).Listele();
                if (!hayvanlar.Basarili || !asilar.Basarili || !veterinerler.Basarili)
                {
                    Mesaj.Hata(this, "Hasta, aşı veya veteriner listesi yüklenemedi.");
                    BeginInvoke(new Action(Close));
                    return;
                }

                _hayvanTurleri = hayvanlar.Veri.ToDictionary(h => h.Id, h => h.TurId);
                lkpHayvan.Properties.DataSource = hayvanlar.Veri.OrderBy(h => h.Ad)
                    .Select(h => new SecimOgesi(h.Id, h.Ad + " (" + h.Tur?.Ad + ")  ·  " + h.Sahip?.AdSoyad))
                    .ToList();

                _asilar = asilar.Veri.ToDictionary(a => a.Id);
                _tumAsilar = asilar.Veri.OrderBy(a => a.Ad)
                    .Select(a => new SecimOgesi(a.Id, a.Ad + (a.TekrarGun > 0 ? "  (her " + a.TekrarGun + " günde)" : "  (tek seferlik)"),
                                                a.TurId ?? 0))
                    .ToList();

                lkpVeteriner.Properties.DataSource = veterinerler.Veri.OrderBy(v => v.Ad)
                    .Select(v => new SecimOgesi(v.Id, v.KisaTanim()))
                    .ToList();
            }

            if (_onerilenHayvanId != 0)
            {
                lkpHayvan.EditValue = _onerilenHayvanId;
            }
            AsilariSuz();
            SonrakiTarihiGoster();
        }

        private static void LookUpAyarla(LookUpEdit liste, string bosMetin)
        {
            liste.Properties.DisplayMember = "Ad";
            liste.Properties.ValueMember = "Id";
            liste.Properties.Columns.Clear();
            liste.Properties.Columns.Add(new LookUpColumnInfo("Ad"));
            liste.Properties.ShowHeader = false;
            liste.Properties.ShowFooter = false;
            liste.Properties.NullText = bosMetin;
        }

        /// <summary>Sadece hastanın türüne uygun (veya tüm türlere uygulanan) aşılar listelenir.</summary>
        private void AsilariSuz()
        {
            int hayvanId = SeciliId(lkpHayvan);
            if (!_hayvanTurleri.TryGetValue(hayvanId, out int turId))
            {
                lkpAsi.Properties.DataSource = null;
                lkpAsi.EditValue = null;
                return;
            }

            List<SecimOgesi> uygun = _tumAsilar.Where(a => a.UstId == 0 || a.UstId == turId).ToList();
            lkpAsi.Properties.DataSource = uygun;
            lkpAsi.Properties.NullText = "Aşı seçin";
            if (!uygun.Any(a => a.Id == SeciliId(lkpAsi)))
            {
                lkpAsi.EditValue = null;
            }
        }

        private void lkpHayvan_EditValueChanged(object sender, EventArgs e)
        {
            AsilariSuz();
        }

        private void SecimDegisti(object sender, EventArgs e)
        {
            SonrakiTarihiGoster();
        }

        private void SonrakiTarihiGoster()
        {
            if (!_asilar.TryGetValue(SeciliId(lkpAsi), out Asi asi) || dtTarih.EditValue == null)
            {
                lblSonraki.Text = "Sonraki doz: aşı ve tarih seçilince hesaplanır.";
                return;
            }
            lblSonraki.Text = asi.TekrarGun > 0
                ? "Sonraki doz: " + dtTarih.DateTime.Date.AddDays(asi.TekrarGun).ToString("dd.MM.yyyy")
                : "Tek seferlik aşı, sonraki doz yok.";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            var kayit = new AsiKaydi
            {
                HayvanId = SeciliId(lkpHayvan),
                AsiId = SeciliId(lkpAsi),
                VeterinerId = SeciliId(lkpVeteriner),
                UygulamaTarihi = dtTarih.EditValue == null ? DateTime.Today : dtTarih.DateTime.Date,
                SeriNo = string.IsNullOrWhiteSpace(txtSeriNo.Text) ? null : txtSeriNo.Text.Trim()
            };

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.AsiKaydiServisi(context).Ekle(kayit);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    return;
                }
            }

            Mesaj.Bilgi(this, "Aşı kaydedildi." + (kayit.SonrakiTarih.HasValue
                ? " Sonraki doz: " + kayit.SonrakiTarih.Value.ToString("dd.MM.yyyy")
                : string.Empty));
            DialogResult = DialogResult.OK;
            Close();
        }

        private static int SeciliId(LookUpEdit liste)
        {
            return liste.EditValue == null || liste.EditValue == DBNull.Value ? 0 : Convert.ToInt32(liste.EditValue);
        }
    }
}
