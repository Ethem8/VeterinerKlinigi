using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using VeterinerKlinigi.Business.Concrete;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Yeni randevu verme veya var olan randevuyu düzenleme penceresi.
    /// Kurallar (çakışma, çalışma saatleri, geçmiş tarih) RandevuServisi'nde kontrol edilir.
    /// </summary>
    public partial class RandevuDuzenleFormu : TemelForm
    {
        private static readonly int[] SureSecenekleri = { 15, 20, 30, 45, 60, 90, 120 };

        private readonly int _randevuId;
        private readonly DateTime _onerilenBaslangic;
        private readonly int _onerilenVeterinerId;
        private DateTime _olusturulmaTarihi = DateTime.Now;

        /// <param name="randevuId">0 ise yeni randevu.</param>
        /// <param name="onerilenBaslangic">Takvimde seçili saat (yeni randevu için).</param>
        /// <param name="onerilenVeterinerId">Takvimde seçili veteriner sütunu (yeni randevu için).</param>
        public RandevuDuzenleFormu(int randevuId, DateTime onerilenBaslangic, int onerilenVeterinerId)
        {
            _randevuId = randevuId;
            _onerilenBaslangic = onerilenBaslangic;
            _onerilenVeterinerId = onerilenVeterinerId;
            InitializeComponent();
        }

        private void RandevuDuzenleFormu_Load(object sender, EventArgs e)
        {
            EditorleriAyarla();
            DuzeniKur();
            if (!SecimListeleriniYukle())
            {
                BeginInvoke(new Action(Close));
                return;
            }

            if (_randevuId == 0)
            {
                Text = "Yeni Randevu";
                btnSil.Visible = false;
                cmbDurum.Enabled = false; // yeni randevu her zaman "Planlandı" başlar
                cmbDurum.SelectedIndex = (int)RandevuDurumu.Planlandi;
                dtTarih.DateTime = _onerilenBaslangic.Date;
                SaatSec(_onerilenBaslangic.TimeOfDay);
                cmbSure.SelectedItem = Randevu.VarsayilanSureDakika + " dk";
                if (_onerilenVeterinerId != 0)
                {
                    lkpVeteriner.EditValue = _onerilenVeterinerId;
                }
            }
            else
            {
                RandevuyuYukle();
            }
        }

        private void EditorleriAyarla()
        {
            LookUpAyarla(lkpHayvan, "Hasta seçin");
            LookUpAyarla(lkpVeteriner, "Veteriner seçin");

            // 09:00 - 17:45 arası 15 dakikalık saat dilimleri
            for (TimeSpan saat = RandevuServisi.MesaiBaslangici; saat < RandevuServisi.MesaiBitisi; saat = saat.Add(TimeSpan.FromMinutes(15)))
            {
                cmbSaat.Properties.Items.Add(saat.ToString(@"hh\:mm"));
            }
            cmbSaat.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            foreach (int dakika in SureSecenekleri)
            {
                cmbSure.Properties.Items.Add(dakika + " dk");
            }
            cmbSure.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            foreach (RandevuDurumu durum in Enum.GetValues(typeof(RandevuDurumu)))
            {
                cmbDurum.Properties.Items.Add(RandevuSatiri.DurumMetni(durum));
            }
            cmbDurum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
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
                Root.AddItem("Tarih *", dtTarih);
                Root.AddItem("Saat *", cmbSaat);
                Root.AddItem("Süre", cmbSure);
                Root.AddItem("Geliş Nedeni", txtNeden);
                Root.AddItem("Durum", cmbDurum);
                Root.AddItem(new EmptySpaceItem());
            }
            finally
            {
                layoutDetay.EndUpdate();
            }
        }

        private bool SecimListeleriniYukle()
        {
            using (var context = new KlinikDbContext())
            {
                var hayvanlar = ServisFabrikasi.HayvanServisi(context).DetayliListele();
                var veterinerler = ServisFabrikasi.VeterinerServisi(context).Listele();
                if (!hayvanlar.Basarili || !veterinerler.Basarili)
                {
                    Mesaj.Hata(this, "Hasta ve veteriner listeleri yüklenemedi.");
                    return false;
                }

                lkpHayvan.Properties.DataSource = hayvanlar.Veri
                    .OrderBy(h => h.Ad)
                    .Select(h => new SecimOgesi(h.Id, h.Ad + " (" + h.Tur?.Ad + ")  ·  " + h.Sahip?.AdSoyad))
                    .ToList();
                lkpVeteriner.Properties.DataSource = veterinerler.Veri
                    .OrderBy(v => v.Ad)
                    .Select(v => new SecimOgesi(v.Id, v.KisaTanim()))
                    .ToList();
            }
            return true;
        }

        private void RandevuyuYukle()
        {
            Randevu randevu;
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.RandevuServisi(context).Getir(_randevuId);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    BeginInvoke(new Action(Close));
                    return;
                }
                randevu = sonuc.Veri;
            }

            Text = "Randevu Düzenle";
            _olusturulmaTarihi = randevu.OlusturulmaTarihi;
            lkpHayvan.EditValue = randevu.HayvanId;
            lkpVeteriner.EditValue = randevu.VeterinerId;
            dtTarih.DateTime = randevu.BaslangicZamani.Date;
            SaatSec(randevu.BaslangicZamani.TimeOfDay);

            string sure = randevu.SureDakika + " dk";
            if (!cmbSure.Properties.Items.Contains(sure))
            {
                cmbSure.Properties.Items.Add(sure);
            }
            cmbSure.SelectedItem = sure;

            txtNeden.Text = randevu.Neden;
            cmbDurum.SelectedIndex = (int)randevu.Durum;
        }

        /// <summary>Saati listede seçer; listede olmayan bir saatse (ör. 10:10) listeye ekler.</summary>
        private void SaatSec(TimeSpan saat)
        {
            if (saat < RandevuServisi.MesaiBaslangici || saat >= RandevuServisi.MesaiBitisi)
            {
                saat = RandevuServisi.MesaiBaslangici;
            }
            string metin = new TimeSpan(saat.Hours, saat.Minutes, 0).ToString(@"hh\:mm");
            if (!cmbSaat.Properties.Items.Contains(metin))
            {
                cmbSaat.Properties.Items.Add(metin);
            }
            cmbSaat.SelectedItem = metin;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Randevu randevu = FormdanRandevuOlustur();
            if (randevu == null)
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var servis = ServisFabrikasi.RandevuServisi(context);
                var sonuc = randevu.Id == 0 ? servis.Ekle(randevu) : servis.Guncelle(randevu);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    return;
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!Mesaj.Onay(this, "Bu randevu silinsin mi?\n(Hasta gelmeyecekse \"İptal edildi\" olarak işaretlemek geçmişi korur.)"))
            {
                return;
            }

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.RandevuServisi(context).Sil(_randevuId);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    return;
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private Randevu FormdanRandevuOlustur()
        {
            if (cmbSaat.SelectedItem == null || dtTarih.EditValue == null)
            {
                Mesaj.Hata(this, "Randevu tarihini ve saatini seçin.");
                return null;
            }

            try
            {
                TimeSpan saat = TimeSpan.Parse(cmbSaat.SelectedItem.ToString());
                int sure = int.Parse(cmbSure.SelectedItem?.ToString().Replace(" dk", "") ?? Randevu.VarsayilanSureDakika.ToString());

                var randevu = new Randevu
                {
                    Id = _randevuId,
                    HayvanId = SeciliId(lkpHayvan),
                    VeterinerId = SeciliId(lkpVeteriner),
                    BaslangicZamani = dtTarih.DateTime.Date.Add(saat),
                    SureDakika = sure,
                    Neden = string.IsNullOrWhiteSpace(txtNeden.Text) ? null : txtNeden.Text.Trim(),
                    Durum = (RandevuDurumu)Math.Max(0, cmbDurum.SelectedIndex)
                };
                if (_randevuId != 0)
                {
                    randevu.OlusturulmaTarihi = _olusturulmaTarihi;
                }
                return randevu;
            }
            catch (ArgumentException ex)
            {
                Mesaj.Hata(this, ex.Message.Split(" (Parameter")[0]);
                return null;
            }
        }

        private static int SeciliId(LookUpEdit liste)
        {
            return liste.EditValue == null || liste.EditValue == DBNull.Value ? 0 : Convert.ToInt32(liste.EditValue);
        }
    }
}
