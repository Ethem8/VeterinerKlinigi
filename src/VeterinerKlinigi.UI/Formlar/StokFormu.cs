using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// İlaç ve sarf malzemesi stoğu. Kritik stoktaki ilaçlar turuncu, son kullanma tarihi geçenler kırmızı,
    /// 30 gün içinde geçecekler sarı görünür. Stok miktarı elle değiştirilmez: reçeteyle düşer,
    /// "Stok Girişi" ile artar (izlenebilirlik için).
    /// </summary>
    public partial class StokFormu : TemelForm
    {
        private int _seciliId;
        private int _seciliStok;
        private DateTime _seciliOlusturulmaTarihi;

        public StokFormu()
        {
            InitializeComponent();
        }

        private void StokFormu_Load(object sender, EventArgs e)
        {
            foreach (IlacBirimi birim in Enum.GetValues(typeof(IlacBirimi)))
            {
                cmbBirim.Properties.Items.Add(ReceteSatiri.BirimMetni(birim));
            }
            cmbBirim.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            spnFiyat.Properties.IsFloatValue = true;
            spnFiyat.Properties.MinValue = 0;
            spnFiyat.Properties.MaxValue = 1000000;
            spnFiyat.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            spnFiyat.Properties.DisplayFormat.FormatString = "N2";
            SayiAyarla(spnKritik, 0, 100000);
            SayiAyarla(spnStok, 0, 100000);
            SayiAyarla(spnGiris, 1, 100000);
            spnGiris.EditValue = 10;

            layoutDetay.BeginUpdate();
            try
            {
                Root.AddItem("İlaç Adı *", txtAd);
                Root.AddItem("Etken Madde", txtEtken);
                Root.AddItem("Birim", cmbBirim);
                Root.AddItem("Birim Fiyat (₺)", spnFiyat);
                Root.AddItem("Kritik Seviye", spnKritik);
                Root.AddItem("Son Kullanma", dtSkt);
                Root.AddItem("Stok", spnStok);
                Root.AddItem(new EmptySpaceItem());
            }
            finally
            {
                layoutDetay.EndUpdate();
            }

            gridViewIlaclar.OptionsView.ShowViewCaption = true;
            Listele(0);
        }

        private static void SayiAyarla(SpinEdit kutu, int min, int max)
        {
            kutu.Properties.IsFloatValue = false;
            kutu.Properties.MinValue = min;
            kutu.Properties.MaxValue = max;
        }

        // ---------- Listeleme ----------

        /// <summary>Yarım kalmış bir düzenleme yoksa liste yenilenir (yazılanlar kaybolmasın diye).</summary>
        protected override void VerileriYenile()
        {
            if (gridViewIlaclar.GetFocusedRow() is IlacSatiri secili && secili.Kaynak.Id == _seciliId && !DetayDegistiMi(secili.Kaynak))
            {
                Listele(_seciliId);
            }
        }

        private bool DetayDegistiMi(Ilac ilac)
        {
            return txtAd.Text != ilac.Ad
                || txtEtken.Text != (ilac.EtkenMadde ?? string.Empty)
                || cmbBirim.SelectedIndex != (int)ilac.Birim
                || spnFiyat.Value != ilac.BirimFiyat
                || Convert.ToInt32(spnKritik.Value) != ilac.KritikSeviye
                || !Equals(dtSkt.EditValue as DateTime?, ilac.SonKullanmaTarihi);
        }

        private void Listele(int secilecekId)
        {
            List<IlacSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.IlacServisi(context).Listele();
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "İlaçlar yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                satirlar = sonuc.Veri.Select(i => new IlacSatiri(i)).ToList();
            }

            gridIlaclar.DataSource = satirlar;
            Bicimle("BirimFiyat", FormatType.Numeric, "N2");
            Bicimle("Skt", FormatType.DateTime, "dd.MM.yyyy");
            gridViewIlaclar.BestFitColumns();

            int kritik = satirlar.Count(s => s.Durum == IlacSatiri.Kritik);
            int gecmis = satirlar.Count(s => s.Durum == IlacSatiri.SktGecmis);
            int yaklasan = satirlar.Count(s => s.Durum == IlacSatiri.SktYaklasiyor);
            gridViewIlaclar.ViewCaption = satirlar.Count + " ilaç   ·   " + kritik + " kritik stokta   ·   " +
                                          gecmis + " son kullanma tarihi geçmiş   ·   " + yaklasan + " SKT " +
                                          IlacSatiri.SktUyariGun + " gün içinde";

            int satirNo = gridViewIlaclar.LocateByValue("Id", secilecekId);
            if (secilecekId != 0 && satirNo >= 0)
            {
                gridViewIlaclar.FocusedRowHandle = satirNo;
            }

            if (gridViewIlaclar.GetFocusedRow() is IlacSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
            else
            {
                FormuTemizle();
            }
        }

        private void Bicimle(string alan, FormatType tip, string bicim)
        {
            GridColumn sutun = gridViewIlaclar.Columns.ColumnByFieldName(alan);
            if (sutun != null)
            {
                sutun.DisplayFormat.FormatType = tip;
                sutun.DisplayFormat.FormatString = bicim;
            }
        }

        /// <summary>Durumu sorunlu ilaçlar renklendirilir.</summary>
        private void gridViewIlaclar_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (!(gridViewIlaclar.GetRow(e.RowHandle) is IlacSatiri satir))
            {
                return;
            }
            switch (satir.Durum)
            {
                case IlacSatiri.SktGecmis:
                    e.Appearance.BackColor = Color.FromArgb(255, 205, 210);
                    break;
                case IlacSatiri.Kritik:
                    e.Appearance.BackColor = Color.FromArgb(255, 224, 178);
                    break;
                case IlacSatiri.SktYaklasiyor:
                    e.Appearance.BackColor = Color.FromArgb(255, 249, 196);
                    break;
                default:
                    return;
            }
            e.HighPriority = true; // dönüşümlü satır renginin üstüne çıksın
        }

        private void gridViewIlaclar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (gridViewIlaclar.GetFocusedRow() is IlacSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
        }

        private void DetayiDoldur(Ilac ilac)
        {
            _seciliId = ilac.Id;
            _seciliStok = ilac.StokMiktari;
            _seciliOlusturulmaTarihi = ilac.OlusturulmaTarihi;

            txtAd.Text = ilac.Ad;
            txtEtken.Text = ilac.EtkenMadde;
            cmbBirim.SelectedIndex = (int)ilac.Birim;
            spnFiyat.Value = ilac.BirimFiyat;
            spnKritik.Value = ilac.KritikSeviye;
            dtSkt.EditValue = ilac.SonKullanmaTarihi;
            spnStok.Value = ilac.StokMiktari;
            spnStok.Enabled = false; // mevcut ilaçta stok sadece "Stok Girişi" veya reçeteyle değişir

            grpDetay.Text = "İlaç Bilgileri — " + ilac.Ad;
            btnSil.Enabled = true;
            btnStokGirisi.Enabled = true;
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            _seciliStok = 0;
            _seciliOlusturulmaTarihi = DateTime.Now;

            txtAd.Text = string.Empty;
            txtEtken.Text = string.Empty;
            cmbBirim.SelectedIndex = (int)IlacBirimi.Adet;
            spnFiyat.Value = 0;
            spnKritik.Value = 10;
            dtSkt.EditValue = null;
            spnStok.Value = 0;
            spnStok.Enabled = true; // yeni ilaçta başlangıç stoğu girilir

            grpDetay.Text = "Yeni İlaç";
            btnSil.Enabled = false;
            btnStokGirisi.Enabled = false;
        }

        // ---------- Butonlar ----------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            txtAd.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Ilac ilac;
            try
            {
                ilac = new Ilac
                {
                    Id = _seciliId,
                    Ad = txtAd.Text,
                    EtkenMadde = string.IsNullOrWhiteSpace(txtEtken.Text) ? null : txtEtken.Text.Trim(),
                    Birim = (IlacBirimi)Math.Max(0, cmbBirim.SelectedIndex),
                    BirimFiyat = spnFiyat.Value,
                    KritikSeviye = Convert.ToInt32(spnKritik.Value),
                    SonKullanmaTarihi = dtSkt.EditValue is DateTime skt ? skt.Date : (DateTime?)null,
                    StokMiktari = _seciliId == 0 ? Convert.ToInt32(spnStok.Value) : _seciliStok
                };
                if (_seciliId != 0)
                {
                    ilac.OlusturulmaTarihi = _seciliOlusturulmaTarihi;
                }
            }
            catch (ArgumentException ex)
            {
                Mesaj.Hata(this, ex.Message.Split(" (Parameter")[0]);
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var servis = ServisFabrikasi.IlacServisi(context);
                var sonuc = ilac.Id == 0 ? servis.Ekle(ilac) : servis.Guncelle(ilac);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }
            Listele(ilac.Id);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == 0 || !Mesaj.Onay(this, txtAd.Text.Trim() + " stok listesinden kaldırılsın mı?\n" +
                                                    "(Geçmiş reçetelerdeki kayıtlar korunur.)"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.IlacServisi(context).Sil(_seciliId);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }
            Listele(0);
        }

        private void btnStokGirisi_Click(object sender, EventArgs e)
        {
            if (_seciliId == 0)
            {
                Mesaj.Hata(this, "Önce listeden stoğu artırılacak ilacı seçin.");
                return;
            }

            int miktar = Convert.ToInt32(spnGiris.Value);
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.IlacServisi(context).StokGirisi(_seciliId, miktar);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }
            Listele(_seciliId);
        }
    }
}
