using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using VeterinerKlinigi.Business.YapayZeka;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Muayene ve reçete penceresi. Yeni muayenede reçeteye ilaç eklenir; kaydedince ilaçlar stoktan düşer
    /// ve randevudan açıldıysa randevu "Tamamlandı" olur. Kaydedilmiş muayenede sadece metinler ve ücret
    /// düzenlenebilir (reçete stokla bağlantılı olduğu için değiştirilemez).
    /// </summary>
    public partial class MuayeneFormu : TemelForm
    {
        private readonly int _muayeneId;
        private readonly int _randevuId;
        private readonly int _hayvanId;

        /// <summary>Reçeteye eklenebilecek ilaçlar (Id → ilaç), stok ve fiyat kontrolü için.</summary>
        private Dictionary<int, Ilac> _ilaclar = new Dictionary<int, Ilac>();
        private readonly List<ReceteSatiri> _recete = new List<ReceteSatiri>();

        /// <summary>Kayıtlı muayenenin ilk reçetesindeki miktarlar (düzeltmede stoğa iade edilecek).</summary>
        private readonly Dictionary<int, int> _eskiMiktarlar = new Dictionary<int, int>();

        /// <summary>Kayıtlı muayenede "Reçeteyi Düzelt"e basıldı mı?</summary>
        private bool _receteDuzenleniyor;

        /// <summary>Yapay zeka muayene asistanı (anahtar yoksa anlaşılır mesaj veren boş asistan).</summary>
        private MuayeneAsistani _asistan;
        private CancellationTokenSource _aiIptal;

        /// <param name="muayeneId">0 değilse kayıtlı muayene açılır.</param>
        /// <param name="randevuId">Randevudan başlatılan yeni muayene (hasta ve veteriner dolu gelir).</param>
        /// <param name="hayvanId">Belirli bir hasta için yeni muayene.</param>
        public MuayeneFormu(int muayeneId = 0, int randevuId = 0, int hayvanId = 0)
        {
            _muayeneId = muayeneId;
            _randevuId = randevuId;
            _hayvanId = hayvanId;
            InitializeComponent();
        }

        private bool YeniMi
        {
            get { return _muayeneId == 0; }
        }

        private void MuayeneFormu_Load(object sender, EventArgs e)
        {
            _asistan = new MuayeneAsistani(YapayZekaFabrikasi.Olustur());
            lblAi.Text = _asistan.HazirMi
                ? "Asistan: " + _asistan.AsistanAdi
                : "Yapay zeka kapalı (API anahtarı yok)";

            EditorleriAyarla();
            DuzeniKur();
            btnYazdir.Visible = !YeniMi; // kaydedilmemiş muayenenin çıktısı alınmaz
            if (!SecimListeleriniYukle())
            {
                BeginInvoke(new Action(Close));
                return;
            }

            if (YeniMi)
            {
                Text = "Yeni Muayene";
                lblTarih.Text = "Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                if (_randevuId != 0)
                {
                    RandevudanDoldur();
                }
                else if (_hayvanId != 0)
                {
                    lkpHayvan.EditValue = _hayvanId;
                }
            }
            else
            {
                MuayeneyiYukle();
            }

            ReceteyiGoster();
        }

        private void EditorleriAyarla()
        {
            LookUpAyarla(lkpHayvan, "Hasta seçin");
            LookUpAyarla(lkpVeteriner, "Veteriner seçin");
            LookUpAyarla(lkpIlac, "Reçeteye eklenecek ilacı seçin");

            spnUcret.Properties.IsFloatValue = true;
            spnUcret.Properties.MinValue = 0;
            spnUcret.Properties.MaxValue = 100000;
            spnUcret.Properties.Increment = 50;
            spnUcret.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spnUcret.Properties.DisplayFormat.FormatString = "N2";

            spnMiktar.Properties.IsFloatValue = false;
            spnMiktar.Properties.MinValue = 1;
            spnMiktar.Properties.MaxValue = 1000;
            spnMiktar.EditValue = 1;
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

        private void DuzeniKur()
        {
            layoutDetay.BeginUpdate();
            try
            {
                Root.AddItem("Hasta *", lkpHayvan);
                Root.AddItem("Veteriner *", lkpVeteriner);
                LayoutControlItem tarih = Root.AddItem(string.Empty, lblTarih);
                tarih.TextVisible = false;
                Yukseklik(Root.AddItem("Şikayet *", memoSikayet), 60);
                Yukseklik(Root.AddItem("Bulgular", memoBulgular), 90);
                Root.AddItem("Tanı", txtTani);
                Yukseklik(Root.AddItem("Tedavi / Öneri", memoTedavi), 80);
                Root.AddItem("Muayene Ücreti (₺)", spnUcret);
                Yukseklik(Root.AddItem("Yapay Zeka Özeti", memoAiOzet), 90);
                Root.AddItem(new EmptySpaceItem());
            }
            finally
            {
                layoutDetay.EndUpdate();
            }
        }

        /// <summary>Çok satırlı alanın yüksekliği; ekran ölçeğine (DPI) göre büyütülür, yoksa yazı kesilir.</summary>
        private void Yukseklik(LayoutControlItem oge, int yukseklik)
        {
            yukseklik = (int)(yukseklik * DeviceDpi / 96f);
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, yukseklik);
            oge.MaxSize = new Size(0, yukseklik);
        }

        // ---------- Veri ----------

        private bool SecimListeleriniYukle()
        {
            using (var context = new KlinikDbContext())
            {
                var hayvanlar = ServisFabrikasi.HayvanServisi(context).DetayliListele();
                var veterinerler = ServisFabrikasi.VeterinerServisi(context).Listele();
                var ilaclar = ServisFabrikasi.MuayeneServisi(context).KullanilabilirIlaclar();
                if (!hayvanlar.Basarili || !veterinerler.Basarili || !ilaclar.Basarili)
                {
                    Mesaj.Hata(this, "Hasta, veteriner veya ilaç listesi yüklenemedi.");
                    return false;
                }

                lkpHayvan.Properties.DataSource = hayvanlar.Veri.OrderBy(h => h.Ad)
                    .Select(h => new SecimOgesi(h.Id, h.Ad + " (" + h.Tur?.Ad + ")  ·  " + h.Sahip?.AdSoyad))
                    .ToList();
                lkpVeteriner.Properties.DataSource = veterinerler.Veri.OrderBy(v => v.Ad)
                    .Select(v => new SecimOgesi(v.Id, v.KisaTanim()))
                    .ToList();

                _ilaclar = ilaclar.Veri.ToDictionary(i => i.Id);
                lkpIlac.Properties.DataSource = ilaclar.Veri
                    .Select(i => new SecimOgesi(i.Id, i.Ad + "  ·  stok " + i.StokMiktari + " " +
                                                      ReceteSatiri.BirimMetni(i.Birim) + "  ·  " + i.BirimFiyat.ToString("N2") + " ₺"))
                    .ToList();
            }
            return true;
        }

        private void RandevudanDoldur()
        {
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.RandevuServisi(context).Getir(_randevuId);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    return;
                }

                Randevu randevu = sonuc.Veri;
                lkpHayvan.EditValue = randevu.HayvanId;
                lkpVeteriner.EditValue = randevu.VeterinerId;
                memoSikayet.Text = randevu.Neden;
                lkpHayvan.Enabled = false; // randevudaki hasta değiştirilemez
                lblTarih.Text += "   ·   Randevu: " + randevu.BaslangicZamani.ToString("dd.MM.yyyy HH:mm");
            }
        }

        private void MuayeneyiYukle()
        {
            Muayene muayene;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.MuayeneServisi(context).DetayliGetir(_muayeneId);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    BeginInvoke(new Action(Close));
                    return;
                }
                muayene = sonuc.Veri;
            }

            Text = "Muayene — " + muayene.Hayvan?.Ad + " (" + muayene.Tarih.ToString("dd.MM.yyyy") + ")";
            lblTarih.Text = "Tarih: " + muayene.Tarih.ToString("dd.MM.yyyy HH:mm");
            lkpHayvan.EditValue = muayene.HayvanId;
            lkpVeteriner.EditValue = muayene.VeterinerId;
            memoSikayet.Text = muayene.Sikayet;
            memoBulgular.Text = muayene.Bulgular;
            txtTani.Text = muayene.Tani;
            memoTedavi.Text = muayene.Tedavi;
            spnUcret.Value = muayene.Ucret;
            memoAiOzet.Text = muayene.YapayZekaOzeti;

            foreach (ReceteKalemi kalem in muayene.ReceteKalemleri)
            {
                _recete.Add(new ReceteSatiri(kalem.IlacId, kalem.Ilac?.Ad, kalem.Ilac?.Birim ?? default,
                                             kalem.Miktar, kalem.Doz, kalem.BirimFiyat));
                _eskiMiktarlar[kalem.IlacId] = (_eskiMiktarlar.TryGetValue(kalem.IlacId, out int m) ? m : 0) + kalem.Miktar;
            }

            // Hasta değiştirilemez (yanlış hastaysa reçete kaldırılıp muayene silinir, doğru hastaya girilir).
            // Veteriner değiştirilebilir. Reçete ancak "Reçeteyi Düzelt" ile değişir (stok iadesiyle).
            lkpHayvan.Enabled = false;
            pnlIlacEkle.Enabled = false;
            btnIlacCikar.Enabled = false;
            btnReceteDuzelt.Visible = true;
            grpRecete.Text = "Reçete (kaydedildi)";
        }

        // ---------- Reçete ----------

        private void btnIlacEkle_Click(object sender, EventArgs e)
        {
            int ilacId = lkpIlac.EditValue == null || lkpIlac.EditValue == DBNull.Value ? 0 : Convert.ToInt32(lkpIlac.EditValue);
            if (!_ilaclar.TryGetValue(ilacId, out Ilac ilac))
            {
                Mesaj.Hata(this, "Önce listeden bir ilaç seçin.");
                return;
            }

            int miktar = Convert.ToInt32(spnMiktar.Value);
            int receteteki = _recete.Where(r => r.IlacId == ilacId).Sum(r => r.Miktar);
            // Düzeltmede eski reçetedeki miktar stoğa iade edileceği için kullanılabilir sayılır.
            int kullanilabilir = ilac.StokMiktari + (_eskiMiktarlar.TryGetValue(ilacId, out int iade) ? iade : 0);
            if (miktar + receteteki > kullanilabilir)
            {
                Mesaj.Hata(this, ilac.Ad + " için yeterli stok yok. Kullanılabilir: " + kullanilabilir + " " +
                                 ReceteSatiri.BirimMetni(ilac.Birim) + " var" +
                                 (receteteki > 0 ? ", reçetede zaten " + receteteki + " yazılı." : "."));
                return;
            }

            string doz = string.IsNullOrWhiteSpace(txtDoz.Text) ? null : txtDoz.Text.Trim();
            _recete.Add(new ReceteSatiri(ilac.Id, ilac.Ad, ilac.Birim, miktar, doz, ilac.BirimFiyat));
            ReceteyiGoster();

            lkpIlac.EditValue = null;
            spnMiktar.EditValue = 1;
            txtDoz.Text = string.Empty;
        }

        private void btnIlacCikar_Click(object sender, EventArgs e)
        {
            if (gridViewRecete.GetFocusedRow() is ReceteSatiri satir)
            {
                _recete.Remove(satir);
                ReceteyiGoster();
            }
        }

        /// <summary>Kayıtlı muayenenin reçetesini düzenlemeye açar.</summary>
        private void btnReceteDuzelt_Click(object sender, EventArgs e)
        {
            _receteDuzenleniyor = true;
            pnlIlacEkle.Enabled = true;
            btnIlacCikar.Enabled = true;
            btnReceteDuzelt.Visible = false;
            grpRecete.Text = "Reçete düzeltiliyor: kaydedince eski ilaçlar stoğa iade edilir, yeniler düşülür";
        }

        private void ReceteyiGoster()
        {
            gridRecete.DataSource = null;
            gridRecete.DataSource = _recete.ToList();
            gridViewRecete.BestFitColumns();
            ToplamiGuncelle();
        }

        private void spnUcret_EditValueChanged(object sender, EventArgs e)
        {
            ToplamiGuncelle();
        }

        private void ToplamiGuncelle()
        {
            decimal ilacToplami = _recete.Sum(r => r.Tutar);
            decimal ucret = spnUcret.EditValue == null ? 0 : spnUcret.Value;
            lblToplam.Text = "Muayene " + ucret.ToString("N2") + " ₺  +  İlaçlar " + ilacToplami.ToString("N2") +
                             " ₺  =  Toplam " + (ucret + ilacToplami).ToString("N2") + " ₺";
        }

        // ---------- Yapay zeka asistanı ----------

        private async void btnAiDegerlendir_Click(object sender, EventArgs e)
        {
            MuayeneBaglami baglam = BaglamOlustur();
            if (baglam == null)
            {
                return;
            }

            var sonuc = await AsistanaSor(a => a.OnDegerlendirmeAsync(baglam, _aiIptal.Token));
            if (sonuc == null || IsDisposed)
            {
                return;
            }
            if (!sonuc.Basarili)
            {
                Mesaj.Hata(this, sonuc.Mesaj);
                return;
            }

            using (var form = new YapayZekaSonucFormu("Ön Değerlendirme — " + baglam.Hayvan.Ad, sonuc.Veri, _asistan.AsistanAdi))
            {
                form.ShowDialog(this);
            }
        }

        private async void btnAiOzet_Click(object sender, EventArgs e)
        {
            MuayeneBaglami baglam = BaglamOlustur();
            if (baglam == null)
            {
                return;
            }

            var sonuc = await AsistanaSor(a => a.OzetleAsync(baglam, _aiIptal.Token));
            if (sonuc == null || IsDisposed)
            {
                return;
            }
            if (!sonuc.Basarili)
            {
                Mesaj.Hata(this, sonuc.Mesaj);
                return;
            }

            memoAiOzet.Text = sonuc.Veri; // hekim isterse düzenleyip kaydeder
        }

        /// <summary>
        /// Asistanı asenkron çağırır: istek sürerken butonlar kilitlenir, arayüz donmaz.
        /// Form kapanırsa istek iptal edilir ve null döner.
        /// </summary>
        private async Task<VeterinerKlinigi.Business.Sonuclar.IslemSonucu<string>> AsistanaSor(
            Func<MuayeneAsistani, Task<VeterinerKlinigi.Business.Sonuclar.IslemSonucu<string>>> istek)
        {
            string eskiDurum = lblAi.Text;
            btnAiDegerlendir.Enabled = false;
            btnAiOzet.Enabled = false;
            lblAi.Text = "Yapay zeka düşünüyor...";
            UseWaitCursor = true;
            _aiIptal = new CancellationTokenSource();
            try
            {
                return await istek(_asistan);
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            finally
            {
                _aiIptal.Dispose();
                _aiIptal = null;
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnAiDegerlendir.Enabled = true;
                    btnAiOzet.Enabled = true;
                    lblAi.Text = eskiDurum;
                }
            }
        }

        /// <summary>Formdaki bilgiler + hastanın geçmişi (muayeneler, aşılar). Sahip bilgisi gönderilmez.</summary>
        private MuayeneBaglami BaglamOlustur()
        {
            int hayvanId = SeciliId(lkpHayvan);
            if (hayvanId == 0)
            {
                Mesaj.Hata(this, "Önce hastayı seçin.");
                return null;
            }

            Hayvan hayvan;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.HayvanServisi(context).GecmisiyleGetir(hayvanId);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    return null;
                }
                hayvan = sonuc.Veri;
            }

            return new MuayeneBaglami
            {
                Hayvan = hayvan,
                Sikayet = memoSikayet.Text,
                Bulgular = memoBulgular.Text,
                Tani = txtTani.Text,
                Tedavi = memoTedavi.Text,
                HaricMuayeneId = _muayeneId,
                ReceteSatirlari = _recete
                    .Select(r => r.Ilac + " " + r.Miktar + " " + r.Birim + (string.IsNullOrEmpty(r.Doz) ? string.Empty : " (" + r.Doz + ")"))
                    .ToList()
            };
        }

        private void MuayeneFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            _aiIptal?.Cancel();
        }

        // ---------- Kaydet ----------

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Muayene muayene;
            try
            {
                muayene = new Muayene
                {
                    Id = _muayeneId,
                    HayvanId = SeciliId(lkpHayvan),
                    VeterinerId = SeciliId(lkpVeteriner),
                    RandevuId = _randevuId == 0 ? (int?)null : _randevuId,
                    Tarih = DateTime.Now,
                    Sikayet = BosIseNull(memoSikayet.Text),
                    Bulgular = BosIseNull(memoBulgular.Text),
                    Tani = BosIseNull(txtTani.Text),
                    Tedavi = BosIseNull(memoTedavi.Text),
                    Ucret = spnUcret.EditValue == null ? 0 : spnUcret.Value,
                    YapayZekaOzeti = BosIseNull(memoAiOzet.Text),
                    ReceteKalemleri = _recete.Select(r => new ReceteKalemi { IlacId = r.IlacId, Miktar = r.Miktar, Doz = r.Doz }).ToList()
                };
            }
            catch (ArgumentException ex)
            {
                Mesaj.Hata(this, ex.Message.Split(" (Parameter")[0]);
                return;
            }

            if (!YeniMi && _receteDuzenleniyor && _recete.Count == 0 && _eskiMiktarlar.Count > 0 &&
                !Mesaj.Onay(this, "Reçete tamamen kaldırılacak ve ilaçlar stoğa iade edilecek. Devam edilsin mi?"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var servis = ServisFabrikasi.MuayeneServisi(context);
                var sonuc = YeniMi
                    ? servis.ReceteIleKaydet(muayene)
                    : servis.BilgileriGuncelle(muayene, _receteDuzenleniyor ? muayene.ReceteKalemleri : null);
                Mesaj.Sonuc(this, sonuc);
                if (!sonuc.Basarili)
                {
                    return;
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private static int SeciliId(LookUpEdit liste)
        {
            return liste.EditValue == null || liste.EditValue == DBNull.Value ? 0 : Convert.ToInt32(liste.EditValue);
        }

        private static string BosIseNull(string metin)
        {
            return string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
        }

        /// <summary>Kayıtlı muayenenin (hasta bilgileri, notlar ve reçete) çıktısını önizlemede açar.</summary>
        private void btnYazdir_Click(object sender, EventArgs e)
        {
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.MuayeneServisi(context).DetayliGetir(_muayeneId);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    return;
                }
                Disari.Onizle(new Raporlar.MuayeneRaporu(sonuc.Veri));
            }
        }
    }
}
