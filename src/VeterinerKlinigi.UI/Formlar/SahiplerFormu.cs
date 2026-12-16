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
    /// Hayvan sahiplerinin listelendiği, eklendiği, güncellendiği ve silindiği ekran.
    /// Solda liste (GridControl), sağda seçili sahibin bilgileri (LayoutControl).
    /// Kurallar (aynı telefon, hayvanı olan sahip silinemez vb.) SahipServisi'nde kontrol edilir.
    /// </summary>
    public partial class SahiplerFormu : TemelForm
    {
        /// <summary>Düzenlenen sahibin Id'si; 0 ise yeni kayıt giriliyor.</summary>
        private int _seciliSahipId;

        /// <summary>Güncellemede oluşturulma tarihinin korunması için saklanır.</summary>
        private DateTime _seciliOlusturulmaTarihi;

        public SahiplerFormu()
        {
            InitializeComponent();
        }

        private void SahiplerFormu_Load(object sender, EventArgs e)
        {
            DetayDuzeniniKur();
            Listele(0);
        }

        /// <summary>Sağ taraftaki bilgi alanlarını LayoutControl'e alt alta yerleştirir.</summary>
        private void DetayDuzeniniKur()
        {
            layoutDetay.BeginUpdate();
            try
            {
                Root.AddItem("Adı *", txtAd);
                Root.AddItem("Soyadı *", txtSoyad);
                Root.AddItem("Telefon *", txtTelefon);
                Root.AddItem("E-posta", txtEposta);
                YuksekligiSabitle(Root.AddItem("Adres", memoAdres), 60);
                YuksekligiSabitle(Root.AddItem("Notlar", memoNotlar), 80);
                Root.AddItem(new EmptySpaceItem());
            }
            finally
            {
                layoutDetay.EndUpdate();
            }
        }

        private static void YuksekligiSabitle(LayoutControlItem oge, int yukseklik)
        {
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, yukseklik);
            oge.MaxSize = new Size(0, yukseklik);
        }

        // ---------- Listeleme ----------

        /// <summary>Sahipleri yükler; verilen Id'li sahip varsa onu seçili getirir.</summary>
        private void Listele(int secilecekId)
        {
            List<SahipSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.SahipServisi(context).HayvanlariylaListele();
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Sahipler yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                satirlar = sonuc.Veri.Select(s => new SahipSatiri(s)).ToList();
            }

            gridSahipler.DataSource = satirlar;
            gridViewSahipler.BestFitColumns();

            int satirNo = gridViewSahipler.LocateByValue("Id", secilecekId);
            if (secilecekId != 0 && satirNo >= 0)
            {
                gridViewSahipler.FocusedRowHandle = satirNo;
            }

            if (gridViewSahipler.GetFocusedRow() is SahipSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
            else
            {
                FormuTemizle();
            }
        }

        private void gridViewSahipler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (gridViewSahipler.GetFocusedRow() is SahipSatiri secili)
            {
                DetayiDoldur(secili.Kaynak);
            }
        }

        private void DetayiDoldur(Sahip sahip)
        {
            _seciliSahipId = sahip.Id;
            _seciliOlusturulmaTarihi = sahip.OlusturulmaTarihi;

            txtAd.Text = sahip.Ad;
            txtSoyad.Text = sahip.Soyad;
            txtTelefon.Text = sahip.Telefon;
            txtEposta.Text = sahip.Eposta;
            memoAdres.Text = sahip.Adres;
            memoNotlar.Text = sahip.Notlar;

            grpDetay.Text = "Sahip Bilgileri — " + sahip.AdSoyad;
            btnSil.Enabled = true;
        }

        private void FormuTemizle()
        {
            _seciliSahipId = 0;
            _seciliOlusturulmaTarihi = DateTime.Now;

            txtAd.Text = string.Empty;
            txtSoyad.Text = string.Empty;
            txtTelefon.Text = string.Empty;
            txtEposta.Text = string.Empty;
            memoAdres.Text = string.Empty;
            memoNotlar.Text = string.Empty;

            grpDetay.Text = "Yeni Sahip";
            btnSil.Enabled = false;
        }

        // ---------- Butonlar ----------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            txtAd.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Sahip sahip = FormdanSahipOlustur();
            if (sahip == null)
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var servis = ServisFabrikasi.SahipServisi(context);
                var sonuc = sahip.Id == 0 ? servis.Ekle(sahip) : servis.Guncelle(sahip);

                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }

            // Ekleme sonrası EF yeni Id'yi nesneye yazar; liste yenilenince bu kayıt seçili gelir.
            Listele(sahip.Id);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliSahipId == 0)
            {
                Mesaj.Hata(this, "Önce listeden silinecek sahibi seçin.");
                return;
            }

            string adSoyad = txtAd.Text.Trim() + " " + txtSoyad.Text.Trim();
            if (!Mesaj.Onay(this, adSoyad + " adlı sahip silinsin mi?"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.SahipServisi(context).Sil(_seciliSahipId);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }

            Listele(0);
        }

        /// <summary>
        /// Formdaki bilgilerden Sahip nesnesi oluşturur. Ad, telefon, e-posta gibi
        /// alanların doğrulaması Sahip sınıfının property'lerinde yapılır (kapsülleme);
        /// hatalı alan varsa mesaj gösterilir ve null döner.
        /// </summary>
        private Sahip FormdanSahipOlustur()
        {
            try
            {
                var sahip = new Sahip
                {
                    Id = _seciliSahipId,
                    Ad = txtAd.Text,
                    Soyad = txtSoyad.Text,
                    Telefon = txtTelefon.Text,
                    Eposta = txtEposta.Text,
                    Adres = BosIseNull(memoAdres.Text),
                    Notlar = BosIseNull(memoNotlar.Text)
                };

                if (_seciliSahipId != 0)
                {
                    sahip.OlusturulmaTarihi = _seciliOlusturulmaTarihi;
                }
                return sahip;
            }
            catch (ArgumentException ex)
            {
                // .NET'in eklediği " (Parameter 'Telefon')" kısmı gösterilmez.
                Mesaj.Hata(this, ex.Message.Split(" (Parameter")[0]);
                return null;
            }
        }

        private static string BosIseNull(string metin)
        {
            return string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
        }
    }
}
