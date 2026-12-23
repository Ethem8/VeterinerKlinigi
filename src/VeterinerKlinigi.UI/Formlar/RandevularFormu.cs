using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraScheduler;
using VeterinerKlinigi.Business.Concrete;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Enums;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Randevu takvimi (DevExpress SchedulerControl). Her veteriner ayrı bir sütun olarak görünür.
    /// Takvimin kendi düzenleme pencereleri kapatıldı: randevu ekleme/düzenleme kendi
    /// RandevuDuzenleFormu'muzla yapılır, böylece tüm kurallar RandevuServisi'nden geçer.
    /// </summary>
    public partial class RandevularFormu : TemelForm
    {
        // Takvim, seçili tarihin çevresindeki bu aralıktaki randevuları bellekte tutar.
        private const int GeriGun = 35;
        private const int IleriGun = 70;

        private DateTime _yuklenenBaslangic;
        private DateTime _yuklenenBitis;
        private bool _yukleniyor;

        public RandevularFormu()
        {
            InitializeComponent();
        }

        private void RandevularFormu_Load(object sender, EventArgs e)
        {
            TakvimiAyarla();

            cmbGorunum.Properties.Items.AddRange(new object[] { "Gün", "Çalışma Haftası", "Ay" });
            cmbGorunum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbGorunum.SelectedIndex = 0;

            _yukleniyor = true;
            dtGun.DateTime = DateTime.Today;
            _yukleniyor = false;

            VeterinerleriYukle();
            RandevulariYukle(DateTime.Today);
            takvim.Start = DateTime.Today;
        }

        private void TakvimiAyarla()
        {
            // Randevu kaynakla (veteriner) eşleşir: her veteriner ayrı sütun.
            depo.Resources.Mappings.Id = "Id";
            depo.Resources.Mappings.Caption = "Ad";

            depo.Appointments.Mappings.Start = "Baslangic";
            depo.Appointments.Mappings.End = "Bitis";
            depo.Appointments.Mappings.Subject = "Konu";
            depo.Appointments.Mappings.Description = "Aciklama";
            depo.Appointments.Mappings.ResourceId = "VeterinerId";
            depo.Appointments.CustomFieldMappings.Add(new AppointmentCustomFieldMapping("RandevuId", "Id"));
            depo.Appointments.CustomFieldMappings.Add(new AppointmentCustomFieldMapping("Durum", "Durum"));

            takvim.GroupType = SchedulerGroupType.Resource;
            takvim.ActiveViewType = SchedulerViewType.Day;

            var mesai = new TimeOfDayInterval(RandevuServisi.MesaiBaslangici, RandevuServisi.MesaiBitisi);
            takvim.DayView.WorkTime = mesai;
            takvim.DayView.ShowWorkTimeOnly = true;
            takvim.DayView.ShowAllDayArea = false;
            takvim.DayView.TimeScale = TimeSpan.FromMinutes(15);
            takvim.DayView.TimeRulers.Add(new TimeRuler()); // solda saatler
            takvim.WorkWeekView.WorkTime = mesai;
            takvim.WorkWeekView.ShowWorkTimeOnly = true;
            takvim.WorkWeekView.ShowAllDayArea = false;
            takvim.WorkWeekView.TimeRulers.Add(new TimeRuler());

            // Sürükle-bırak, yerinde düzenleme ve takvimin kendi formları kapalı;
            // değişiklikler sadece RandevuDuzenleFormu üzerinden (iş kuralları uygulanarak) yapılır.
            takvim.OptionsCustomization.AllowAppointmentCreate = UsedAppointmentType.None;
            takvim.OptionsCustomization.AllowAppointmentDelete = UsedAppointmentType.None;
            takvim.OptionsCustomization.AllowAppointmentDrag = UsedAppointmentType.None;
            takvim.OptionsCustomization.AllowAppointmentResize = UsedAppointmentType.None;
            takvim.OptionsCustomization.AllowAppointmentCopy = UsedAppointmentType.None;
            takvim.OptionsCustomization.AllowInplaceEditor = UsedAppointmentType.None;
            takvim.OptionsCustomization.AllowAppointmentEdit = UsedAppointmentType.All; // çift tıklama için
            takvim.OptionsCustomization.AllowAppointmentMultiSelect = false;
        }

        // ---------- Veri ----------

        protected override void VerileriYenile()
        {
            VeterinerleriYukle();
            RandevulariYukle(takvim.Start);
        }

        private void VeterinerleriYukle()
        {
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.VeterinerServisi(context).Listele();
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Veterinerler yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                depo.Resources.DataSource = sonuc.Veri
                    .OrderBy(v => v.Ad)
                    .Select(v => new TakvimKaynagi(v.Id, "Vet. Hek. " + v.AdSoyad))
                    .ToList();
            }
        }

        /// <summary>Verilen tarihin çevresindeki randevuları yükler (takvim baştan çizilir).</summary>
        private void RandevulariYukle(DateTime merkez)
        {
            _yuklenenBaslangic = merkez.Date.AddDays(-GeriGun);
            _yuklenenBitis = merkez.Date.AddDays(IleriGun);

            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.RandevuServisi(context).AralikListele(_yuklenenBaslangic, _yuklenenBitis);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Randevular yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }
                List<TakvimOgesi> ogeler = sonuc.Veri.Select(r => new TakvimOgesi(r)).ToList();
                depo.Appointments.DataSource = ogeler;

                int bugunku = ogeler.Count(r => r.Baslangic.Date == DateTime.Today && r.Durum != (int)RandevuDurumu.IptalEdildi);
                lblOzet.Text = "Bugün " + bugunku + " randevu";
            }
        }

        /// <summary>Kullanıcı takvimin kendi oklarıyla yüklenen aralığın dışına çıkarsa yeniden yükle.</summary>
        private void takvim_VisibleIntervalChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || _yuklenenBitis == default)
            {
                return; // form henüz yüklenmedi
            }
            DateTime baslangic = takvim.Start;
            if (baslangic < _yuklenenBaslangic || baslangic > _yuklenenBitis.AddDays(-31))
            {
                RandevulariYukle(baslangic);
            }

            _yukleniyor = true;
            dtGun.DateTime = baslangic.Date;
            _yukleniyor = false;
        }

        // ---------- Görünüm ----------

        private void dtGun_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || dtGun.EditValue == null)
            {
                return;
            }
            takvim.Start = dtGun.DateTime.Date;
        }

        private void cmbGorunum_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbGorunum.SelectedIndex)
            {
                case 1: takvim.ActiveViewType = SchedulerViewType.WorkWeek; break;
                case 2: takvim.ActiveViewType = SchedulerViewType.Month; break;
                default: takvim.ActiveViewType = SchedulerViewType.Day; break;
            }
        }

        private void btnBugun_Click(object sender, EventArgs e)
        {
            dtGun.DateTime = DateTime.Today;
        }

        /// <summary>Randevuları durumlarına göre renklendirir.</summary>
        private void takvim_AppointmentViewInfoCustomizing(object sender, AppointmentViewInfoCustomizingEventArgs e)
        {
            object durum = e.ViewInfo.Appointment.CustomFields["Durum"];
            if (durum == null)
            {
                return;
            }

            switch ((RandevuDurumu)Convert.ToInt32(durum))
            {
                case RandevuDurumu.Geldi:
                    e.ViewInfo.Appearance.BackColor = Color.FromArgb(255, 224, 178); // turuncu
                    break;
                case RandevuDurumu.Tamamlandi:
                    e.ViewInfo.Appearance.BackColor = Color.FromArgb(200, 230, 201); // yeşil
                    break;
                case RandevuDurumu.IptalEdildi:
                    e.ViewInfo.Appearance.BackColor = Color.FromArgb(224, 224, 224); // gri
                    break;
                case RandevuDurumu.Gelmedi:
                    e.ViewInfo.Appearance.BackColor = Color.FromArgb(255, 205, 210); // kırmızı
                    break;
            }
        }

        /// <summary>Takvimin sağ tık menüsü (kendi "yeni randevu" komutları) kullanılmaz.</summary>
        private void takvim_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Clear();
        }

        // ---------- Randevu işlemleri ----------

        /// <summary>Randevuya çift tıklanınca takvimin kendi formu yerine bizim formumuz açılır.</summary>
        private void takvim_EditAppointmentFormShowing(object sender, AppointmentFormEventArgs e)
        {
            e.Handled = true;
            int randevuId = RandevuIdsi(e.Appointment);
            if (randevuId != 0)
            {
                DuzenlemeFormunuAc(randevuId);
            }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            // Takvimde seçili saat ve veteriner sütunu yeni randevuya önerilir.
            DateTime baslangic = takvim.SelectedInterval.Start;
            if (takvim.ActiveViewType == SchedulerViewType.Month || baslangic.TimeOfDay == TimeSpan.Zero)
            {
                baslangic = baslangic.Date.Add(RandevuServisi.MesaiBaslangici);
            }

            int veterinerId = 0;
            object kaynakId = takvim.SelectedResource?.Id;
            if (kaynakId is int id)
            {
                veterinerId = id;
            }

            using (var form = new RandevuDuzenleFormu(0, baslangic, veterinerId))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RandevulariYukle(takvim.Start);
                }
            }
        }

        private void DuzenlemeFormunuAc(int randevuId)
        {
            using (var form = new RandevuDuzenleFormu(randevuId, DateTime.Now, 0))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RandevulariYukle(takvim.Start);
                }
            }
        }

        private void btnGeldi_Click(object sender, EventArgs e)
        {
            DurumDegistir(RandevuDurumu.Geldi);
        }

        private void btnTamamlandi_Click(object sender, EventArgs e)
        {
            DurumDegistir(RandevuDurumu.Tamamlandi);
        }

        private void btnGelmedi_Click(object sender, EventArgs e)
        {
            DurumDegistir(RandevuDurumu.Gelmedi);
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DurumDegistir(RandevuDurumu.IptalEdildi);
        }

        /// <summary>Seçili randevu için muayene penceresini açar; kaydedilince randevu "Tamamlandı" olur.</summary>
        private void btnMuayene_Click(object sender, EventArgs e)
        {
            if (takvim.SelectedAppointments.Count == 0)
            {
                Mesaj.Hata(this, "Önce takvimde muayenesi yapılacak randevuyu seçin.");
                return;
            }

            Appointment secili = takvim.SelectedAppointments[0];
            object durum = secili.CustomFields["Durum"];
            if (durum != null && (RandevuDurumu)Convert.ToInt32(durum) == RandevuDurumu.Tamamlandi)
            {
                Mesaj.Hata(this, "Bu randevunun muayenesi zaten yapılmış. Muayeneler ekranından açabilirsiniz.");
                return;
            }

            using (var form = new MuayeneFormu(randevuId: RandevuIdsi(secili)))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RandevulariYukle(takvim.Start);
                }
            }
        }

        private void DurumDegistir(RandevuDurumu yeniDurum)
        {
            if (takvim.SelectedAppointments.Count == 0)
            {
                Mesaj.Hata(this, "Önce takvimde bir randevu seçin.");
                return;
            }

            int randevuId = RandevuIdsi(takvim.SelectedAppointments[0]);
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.RandevuServisi(context).DurumDegistir(randevuId, yeniDurum);
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, sonuc.Mesaj);
                    return;
                }
            }
            RandevulariYukle(takvim.Start);
        }

        private static int RandevuIdsi(Appointment randevu)
        {
            object id = randevu?.CustomFields["RandevuId"];
            return id == null ? 0 : Convert.ToInt32(id);
        }
    }
}
