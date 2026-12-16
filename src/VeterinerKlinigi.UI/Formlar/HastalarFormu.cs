using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraLayout;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Hastaların (hayvanların) listelendiği, eklendiği, güncellendiği ve silindiği ekran.
    /// Sahip, tür ve ırk açılır listelerden (LookUpEdit) seçilir; tür değişince
    /// ırk listesi sadece o türün ırklarını gösterir.
    /// </summary>
    public partial class HastalarFormu : TemelForm
    {
        private int _seciliHayvanId;
        private DateTime _seciliOlusturulmaTarihi;

        /// <summary>Tüm ırklar; tür seçimine göre süzülerek ırk listesine verilir.</summary>
        private List<SecimOgesi> _tumIrklar = new List<SecimOgesi>();

        public HastalarFormu()
        {
            InitializeComponent();
        }

        private void HastalarFormu_Load(object sender, EventArgs e)
        {
            SecimListeleriniAyarla();
            DetayDuzeniniKur();
            SecimListeleriniYukle();
            Listele(0);
        }

        /// <summary>Başka sekmede sahip eklenmiş olabilir; ekrana dönülünce seçim listeleri tazelenir.</summary>
        private void HastalarFormu_Activated(object sender, EventArgs e)
        {
            if (IsHandleCreated && _tumIrklar.Count > 0)
            {
                SecimListeleriniYukle();
            }
        }

        // ---------- Ekran düzeni ----------

        private void SecimListeleriniAyarla()
        {
            LookUpAyarla(lkpSahip, "Sahip seçin");
            LookUpAyarla(lkpTur, "Tür seçin");
            LookUpAyarla(lkpIrk, "(belirtilmedi)");

            cmbCinsiyet.Properties.Items.AddRange(new object[] { "Belirsiz", "Erkek", "Dişi" });
            cmbCinsiyet.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            dtDogum.Properties.MaxValue = DateTime.Today;

            spnKilo.Properties.IsFloatValue = true;
            spnKilo.Properties.Increment = 0.1m;
            spnKilo.Properties.MinValue = 0;
            spnKilo.Properties.MaxValue = 1000;
        }

        /// <summary>Tüm açılır listeler aynı biçimde: sadece "Ad" sütunu, değer olarak Id.</summary>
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

        private void DetayDuzeniniKur()
        {
            layoutDetay.BeginUpdate();
            try
            {
                Root.AddItem("Adı *", txtAd);
                Root.AddItem("Sahibi *", lkpSahip);
                Root.AddItem("Türü *", lkpTur);
                Root.AddItem("Irkı", lkpIrk);
                Root.AddItem("Cinsiyeti", cmbCinsiyet);
                Root.AddItem("Doğum Tarihi", dtDogum);
                Root.AddItem("Kilo (kg)", spnKilo);
                Root.AddItem("Mikroçip No", txtMikrocip);
                LayoutControlItem kisir = Root.AddItem(string.Empty, chkKisir);
                kisir.TextVisible = false;
                LayoutControlItem notlar = Root.AddItem("Notlar", memoNotlar);
                notlar.SizeConstraintsType = SizeConstraintsType.Custom;
                notlar.MinSize = new Size(100, 80);
                notlar.MaxSize = new Size(0, 80);
                Root.AddItem(new EmptySpaceItem());
            }
            finally
            {
                layoutDetay.EndUpdate();
            }
        }

        // ---------- Veri yükleme ----------

        private void SecimListeleriniYukle()
        {
            using (var context = new KlinikDbContext())
            {
                var sahipler = ServisFabrikasi.SahipServisi(context).Listele();
                var turServisi = ServisFabrikasi.TurServisi(context);
                var turler = turServisi.Listele();
                var irklar = turServisi.IrklariListele();

                if (!sahipler.Basarili || !turler.Basarili || !irklar.Basarili)
                {
                    Mesaj.Hata(this, "Seçim listeleri yüklenemedi.");
                    return;
                }

                lkpSahip.Properties.DataSource = sahipler.Veri
                    .OrderBy(s => s.Ad).ThenBy(s => s.Soyad)
                    .Select(s => new SecimOgesi(s.Id, s.AdSoyad + "  ·  " + s.Telefon))
                    .ToList();
                lkpTur.Properties.DataSource = turler.Veri.Select(t => new SecimOgesi(t.Id, t.Ad)).ToList();
                _tumIrklar = irklar.Veri.Select(i => new SecimOgesi(i.Id, i.Ad, i.TurId)).ToList();
            }

            IrklariSuz();
        }

        private void Listele(int secilecekId)
        {
            List<HayvanSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.HayvanServisi(context).DetayliListele();
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Hastalar yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                satirlar = sonuc.Veri.Select(h => new HayvanSatiri(h)).ToList();
            }

            gridHayvanlar.DataSource = satirlar;
            gridViewHayvanlar.BestFitColumns();

            int satirNo = gridViewHayvanlar.LocateByValue("Id", secilecekId);
            if (secilecekId != 0 && satirNo >= 0)
            {
                gridViewHayvanlar.FocusedRowHandle = satirNo;
            }

            if (gridViewHayvanlar.GetFocusedRow() is HayvanSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
            else
            {
                FormuTemizle();
            }
        }

        /// <summary>Irk listesinde sadece seçili türün ırkları görünür.</summary>
        private void IrklariSuz()
        {
            int turId = SeciliId(lkpTur);
            List<SecimOgesi> uygunIrklar = _tumIrklar.Where(i => i.UstId == turId).ToList();
            lkpIrk.Properties.DataSource = uygunIrklar;

            // Önceki türden kalan ırk yeni türe ait değilse seçim temizlenir.
            int irkId = SeciliId(lkpIrk);
            if (irkId != 0 && !uygunIrklar.Any(i => i.Id == irkId))
            {
                lkpIrk.EditValue = null;
            }
        }

        private void lkpTur_EditValueChanged(object sender, EventArgs e)
        {
            IrklariSuz();
        }

        private void gridViewHayvanlar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (gridViewHayvanlar.GetFocusedRow() is HayvanSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
        }

        private void DetayiDoldur(Hayvan hayvan)
        {
            _seciliHayvanId = hayvan.Id;
            _seciliOlusturulmaTarihi = hayvan.OlusturulmaTarihi;

            txtAd.Text = hayvan.Ad;
            lkpSahip.EditValue = hayvan.SahipId;
            lkpTur.EditValue = hayvan.TurId;   // ırk listesi bu satırla süzülür
            lkpIrk.EditValue = hayvan.IrkId;
            cmbCinsiyet.SelectedIndex = (int)hayvan.Cinsiyet;
            dtDogum.EditValue = hayvan.DogumTarihi;
            spnKilo.EditValue = hayvan.KiloKg;
            txtMikrocip.Text = hayvan.MikrocipNo;
            chkKisir.Checked = hayvan.KisirlastirildiMi;
            memoNotlar.Text = hayvan.Notlar;

            grpDetay.Text = "Hasta Bilgileri — " + hayvan.Ad;
            btnSil.Enabled = true;
            btnKart.Enabled = true;
        }

        private void FormuTemizle()
        {
            _seciliHayvanId = 0;
            _seciliOlusturulmaTarihi = DateTime.Now;

            txtAd.Text = string.Empty;
            lkpSahip.EditValue = null;
            lkpTur.EditValue = null;
            lkpIrk.EditValue = null;
            cmbCinsiyet.SelectedIndex = 0;
            dtDogum.EditValue = null;
            spnKilo.EditValue = null;
            txtMikrocip.Text = string.Empty;
            chkKisir.Checked = false;
            memoNotlar.Text = string.Empty;

            grpDetay.Text = "Yeni Hasta";
            btnSil.Enabled = false;
            btnKart.Enabled = false;
        }

        // ---------- Butonlar ----------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            txtAd.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Hayvan hayvan = FormdanHayvanOlustur();
            if (hayvan == null)
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var servis = ServisFabrikasi.HayvanServisi(context);
                var sonuc = hayvan.Id == 0 ? servis.Ekle(hayvan) : servis.Guncelle(hayvan);

                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }

            Listele(hayvan.Id);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliHayvanId == 0)
            {
                Mesaj.Hata(this, "Önce listeden silinecek hastayı seçin.");
                return;
            }

            if (!Mesaj.Onay(this, txtAd.Text.Trim() + " adlı hasta silinsin mi?"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.HayvanServisi(context).Sil(_seciliHayvanId);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }

            Listele(0);
        }

        /// <summary>Satıra çift tıklanınca hasta kartı açılır (başlık veya boş alana değil).</summary>
        private void gridViewHayvanlar_DoubleClick(object sender, EventArgs e)
        {
            var bilgi = gridViewHayvanlar.CalcHitInfo(gridHayvanlar.PointToClient(MousePosition));
            if (bilgi.InRow)
            {
                KartiAc();
            }
        }

        private void btnKart_Click(object sender, EventArgs e)
        {
            KartiAc();
        }

        private void KartiAc()
        {
            if (_seciliHayvanId == 0)
            {
                Mesaj.Hata(this, "Önce listeden bir hasta seçin.");
                return;
            }

            using (var kart = new HayvanKartiFormu(_seciliHayvanId))
            {
                kart.ShowDialog(this);
            }
        }

        /// <summary>
        /// Formdaki bilgilerden Hayvan nesnesi oluşturur. Ad, doğum tarihi ve kilo
        /// Hayvan sınıfında doğrulanır; sahip/tür/ırk/mikroçip kuralları HayvanServisi'nde.
        /// </summary>
        private Hayvan FormdanHayvanOlustur()
        {
            try
            {
                int irkId = SeciliId(lkpIrk);
                var hayvan = new Hayvan
                {
                    Id = _seciliHayvanId,
                    Ad = txtAd.Text,
                    SahipId = SeciliId(lkpSahip),
                    TurId = SeciliId(lkpTur),
                    IrkId = irkId == 0 ? (int?)null : irkId,
                    Cinsiyet = (Cinsiyet)Math.Max(0, cmbCinsiyet.SelectedIndex),
                    DogumTarihi = dtDogum.EditValue is DateTime tarih ? tarih.Date : (DateTime?)null,
                    KiloKg = spnKilo.EditValue == null || spnKilo.Value == 0 ? (decimal?)null : spnKilo.Value,
                    MikrocipNo = txtMikrocip.Text,
                    KisirlastirildiMi = chkKisir.Checked,
                    Notlar = string.IsNullOrWhiteSpace(memoNotlar.Text) ? null : memoNotlar.Text.Trim()
                };

                if (_seciliHayvanId != 0)
                {
                    hayvan.OlusturulmaTarihi = _seciliOlusturulmaTarihi;
                }
                return hayvan;
            }
            catch (ArgumentException ex)
            {
                Mesaj.Hata(this, ex.Message.Split(" (Parameter")[0]);
                return null;
            }
        }

        /// <summary>Açılır listede seçili kaydın Id'si; seçim yoksa 0.</summary>
        private static int SeciliId(LookUpEdit liste)
        {
            return liste.EditValue == null || liste.EditValue == DBNull.Value
                ? 0
                : Convert.ToInt32(liste.EditValue);
        }
    }
}
