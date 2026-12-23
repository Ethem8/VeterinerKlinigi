using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Aşı ekranı: takip listesi (geciken ve 30 gün içinde yaklaşan aşılar), tüm aşı kayıtları
    /// ve aşı türleri tanımları.
    /// </summary>
    public partial class AsilarFormu : TemelForm
    {
        private const int TakipGunu = 30;

        public AsilarFormu()
        {
            InitializeComponent();
        }

        private void AsilarFormu_Load(object sender, EventArgs e)
        {
            lkpAsiTur.Properties.DisplayMember = "Ad";
            lkpAsiTur.Properties.ValueMember = "Id";
            lkpAsiTur.Properties.Columns.Clear();
            lkpAsiTur.Properties.Columns.Add(new LookUpColumnInfo("Ad"));
            lkpAsiTur.Properties.ShowHeader = false;
            lkpAsiTur.Properties.ShowFooter = false;
            lkpAsiTur.Properties.NullText = "Tüm türler";

            spnTekrar.Properties.IsFloatValue = false;
            spnTekrar.Properties.MinValue = 0;
            spnTekrar.Properties.MaxValue = 3650;
            spnTekrar.EditValue = 365;

            HepsiniYukle();
        }

        private void HepsiniYukle()
        {
            TakipListele();
            KayitlariListele();
            TurleriListele(0);
        }

        protected override void VerileriYenile()
        {
            TakipListele();
            KayitlariListele();
        }

        // ---------- Takip ----------

        private void TakipListele()
        {
            List<AsiTakipSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.AsiKaydiServisi(context).TakipListesi(TakipGunu);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Aşı takip listesi yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                satirlar = sonuc.Veri.Select(k => new AsiTakipSatiri(k)).ToList();
            }

            gridTakip.DataSource = satirlar;
            TarihBicimi(gridViewTakip, "SonUygulama");
            TarihBicimi(gridViewTakip, "SonrakiDoz");
            gridViewTakip.BestFitColumns();

            int geciken = satirlar.Count(s => s.Durum == AsiTakipSatiri.Gecikmis);
            int yaklasan = satirlar.Count - geciken;
            tabTakip.Text = "Aşı Takibi (" + satirlar.Count + ")";
            lblOzet.Text = geciken + " gecikmiş aşı  ·  " + yaklasan + " aşı " + TakipGunu + " gün içinde";
        }

        /// <summary>Gecikmiş aşılar kırmızı, yaklaşanlar turuncu.</summary>
        private void gridViewTakip_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (!(gridViewTakip.GetRow(e.RowHandle) is AsiTakipSatiri satir))
            {
                return;
            }
            e.Appearance.BackColor = satir.Durum == AsiTakipSatiri.Gecikmis
                ? Color.FromArgb(255, 205, 210)
                : Color.FromArgb(255, 236, 179);
            e.HighPriority = true; // dönüşümlü satır renginin üstüne çıksın
        }

        // ---------- Tüm kayıtlar ----------

        private void KayitlariListele()
        {
            List<AsiKayitSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.AsiKaydiServisi(context).DetayliListele();
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Aşı kayıtları yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                satirlar = sonuc.Veri.Select(k => new AsiKayitSatiri(k)).ToList();
            }

            gridKayitlar.DataSource = satirlar;
            TarihBicimi(gridViewKayitlar, "Tarih");
            TarihBicimi(gridViewKayitlar, "SonrakiDoz");
            gridViewKayitlar.BestFitColumns();
            tabKayitlar.Text = "Tüm Aşı Kayıtları (" + satirlar.Count + ")";
        }

        private void btnYeniKayit_Click(object sender, EventArgs e)
        {
            // Takip listesinde seçili hasta varsa forma önerilir (ör. gecikmiş aşıyı yapmak için).
            int hayvanId = tabGenel.SelectedTabPage == tabTakip && gridViewTakip.GetFocusedRow() is AsiTakipSatiri satir
                ? satir.HayvanId
                : 0;

            using (var form = new AsiKaydiFormu(hayvanId))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    TakipListele();
                    KayitlariListele();
                }
            }
        }

        private void btnKayitSil_Click(object sender, EventArgs e)
        {
            if (tabGenel.SelectedTabPage != tabKayitlar || !(gridViewKayitlar.GetFocusedRow() is AsiKayitSatiri secili))
            {
                Mesaj.Hata(this, "Silmek için \"Tüm Aşı Kayıtları\" sekmesinden bir kayıt seçin.");
                return;
            }
            if (!Mesaj.Onay(this, secili.Hasta + " hastasının " + secili.Tarih.ToString("dd.MM.yyyy") + " tarihli " +
                                  secili.Asi + " kaydı silinsin mi?"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.AsiKaydiServisi(context).Sil(secili.Id);
                Mesaj.Sonuc(this, sonuc);
            }
            TakipListele();
            KayitlariListele();
        }

        // ---------- Aşı türleri ----------

        private void TurleriListele(int secilecekId)
        {
            List<AsiTuruSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var asilar = ServisFabrikasi.AsiServisi(context).Listele();
                var turler = ServisFabrikasi.TurServisi(context).Listele();
                if (!asilar.Basarili || !turler.Basarili)
                {
                    Mesaj.Hata(this, "Aşı türleri yüklenemedi.");
                    return;
                }

                Dictionary<int, string> turAdlari = turler.Veri.ToDictionary(t => t.Id, t => t.Ad);
                satirlar = asilar.Veri.OrderBy(a => a.Ad)
                    .Select(a => new AsiTuruSatiri(a, a.TurId.HasValue && turAdlari.TryGetValue(a.TurId.Value, out string ad) ? ad : null))
                    .ToList();

                // 0 = "Tüm türler" (aşı türe bağlı değil)
                var turSecenekleri = new List<SecimOgesi> { new SecimOgesi(0, "Tüm türler") };
                turSecenekleri.AddRange(turler.Veri.Select(t => new SecimOgesi(t.Id, t.Ad)));
                lkpAsiTur.Properties.DataSource = turSecenekleri;
            }

            gridTurler.DataSource = satirlar;
            gridViewTurler.BestFitColumns();
            if (secilecekId != 0)
            {
                int satirNo = gridViewTurler.LocateByValue("Id", secilecekId);
                if (satirNo >= 0)
                {
                    gridViewTurler.FocusedRowHandle = satirNo;
                }
            }
            TurDetayiniDoldur();
        }

        private void gridViewTurler_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            TurDetayiniDoldur();
        }

        private void TurDetayiniDoldur()
        {
            if (gridViewTurler.GetFocusedRow() is AsiTuruSatiri satir)
            {
                txtAsiAd.Text = satir.Ad;
                lkpAsiTur.EditValue = satir.TurId ?? 0;
                spnTekrar.EditValue = satir.TekrarGun;
            }
        }

        private Asi FormdanAsi(int id, DateTime olusturulma)
        {
            int secilen = lkpAsiTur.EditValue == null || lkpAsiTur.EditValue == DBNull.Value
                ? 0
                : Convert.ToInt32(lkpAsiTur.EditValue);
            int? turId = secilen == 0 ? (int?)null : secilen;
            var asi = new Asi
            {
                Id = id,
                Ad = txtAsiAd.Text,
                TurId = turId,
                TekrarGun = Convert.ToInt32(spnTekrar.Value)
            };
            if (id != 0)
            {
                asi.OlusturulmaTarihi = olusturulma;
            }
            return asi;
        }

        private void btnAsiEkle_Click(object sender, EventArgs e)
        {
            Asi asi = FormdanAsi(0, DateTime.Now);
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.AsiServisi(context).Ekle(asi);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }
            TurleriListele(asi.Id);
        }

        private void btnAsiGuncelle_Click(object sender, EventArgs e)
        {
            if (!(gridViewTurler.GetFocusedRow() is AsiTuruSatiri secili))
            {
                Mesaj.Hata(this, "Önce listeden bir aşı türü seçin.");
                return;
            }

            Asi asi = FormdanAsi(secili.Id, secili.OlusturulmaTarihi);
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.AsiServisi(context).Guncelle(asi);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }
            TurleriListele(asi.Id);
        }

        private void btnAsiSil_Click(object sender, EventArgs e)
        {
            if (!(gridViewTurler.GetFocusedRow() is AsiTuruSatiri secili) || !Mesaj.Onay(this, secili.Ad + " aşı türü silinsin mi?"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.AsiServisi(context).Sil(secili.Id);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }
            TurleriListele(0);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            HepsiniYukle();
        }

        private static void TarihBicimi(GridView gorunum, string alan)
        {
            GridColumn sutun = gorunum.Columns.ColumnByFieldName(alan);
            if (sutun != null)
            {
                sutun.DisplayFormat.FormatType = FormatType.DateTime;
                sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
            }
        }
    }
}
