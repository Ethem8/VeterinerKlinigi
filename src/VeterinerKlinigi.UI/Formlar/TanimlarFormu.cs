using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>
    /// Tanım verileri: hayvan türleri (solda) ve seçili türün ırkları (sağda).
    /// Kurallar TurServisi ve IrkServisi'nde: aynı ad iki kez olamaz, kullanılan tür/ırk silinemez.
    /// </summary>
    public partial class TanimlarFormu : TemelForm
    {
        public TanimlarFormu()
        {
            InitializeComponent();
        }

        private void TanimlarFormu_Load(object sender, EventArgs e)
        {
            TurleriListele(0);
        }

        // ---------- Listeleme ----------

        private void TurleriListele(int secilecekId)
        {
            List<TanimSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var turler = ServisFabrikasi.TurServisi(context).Listele();
                var hayvanlar = ServisFabrikasi.HayvanServisi(context).Listele();
                if (!turler.Basarili || !hayvanlar.Basarili)
                {
                    Mesaj.Hata(this, "Türler yüklenemedi:\n" + (turler.Basarili ? hayvanlar.Mesaj : turler.Mesaj));
                    return;
                }

                satirlar = turler.Veri
                    .Select(t => new TanimSatiri(t.Id, t.Ad, hayvanlar.Veri.Count(h => h.TurId == t.Id), t.OlusturulmaTarihi))
                    .ToList();
            }

            gridTurler.DataSource = satirlar;
            SatiriSec(gridViewTurler, secilecekId);
            IrklariListele(0);
        }

        private void IrklariListele(int secilecekId)
        {
            TanimSatiri tur = SeciliSatir(gridViewTurler);
            if (tur == null)
            {
                gridIrklar.DataSource = null;
                grpIrklar.Text = "Irklar";
                txtIrkAd.Text = string.Empty;
                return;
            }

            List<TanimSatiri> satirlar;
            using (var context = new KlinikDbContext())
            {
                var irklar = ServisFabrikasi.IrkServisi(context).TurunIrklari(tur.Id);
                var hayvanlar = ServisFabrikasi.HayvanServisi(context).Listele();
                if (!irklar.Basarili || !hayvanlar.Basarili)
                {
                    Mesaj.Hata(this, "Irklar yüklenemedi:\n" + (irklar.Basarili ? hayvanlar.Mesaj : irklar.Mesaj));
                    return;
                }

                satirlar = irklar.Veri
                    .Select(i => new TanimSatiri(i.Id, i.Ad, hayvanlar.Veri.Count(h => h.IrkId == i.Id), i.OlusturulmaTarihi))
                    .ToList();
            }

            grpIrklar.Text = tur.Ad + " Irkları";
            gridIrklar.DataSource = satirlar;
            SatiriSec(gridViewIrklar, secilecekId);
            txtIrkAd.Text = SeciliSatir(gridViewIrklar)?.Ad ?? string.Empty;
        }

        private void gridViewTurler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            txtTurAd.Text = SeciliSatir(gridViewTurler)?.Ad ?? string.Empty;
            IrklariListele(0);
        }

        private void gridViewIrklar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            txtIrkAd.Text = SeciliSatir(gridViewIrklar)?.Ad ?? string.Empty;
        }

        // ---------- Tür butonları ----------

        private void btnTurEkle_Click(object sender, EventArgs e)
        {
            var tur = new Tur { Ad = txtTurAd.Text };
            if (Calistir(context => ServisFabrikasi.TurServisi(context).Ekle(tur)))
            {
                TurleriListele(tur.Id);
            }
        }

        private void btnTurGuncelle_Click(object sender, EventArgs e)
        {
            TanimSatiri secili = SeciliSatir(gridViewTurler);
            if (secili == null)
            {
                Mesaj.Hata(this, "Önce listeden bir tür seçin.");
                return;
            }

            var tur = new Tur { Id = secili.Id, Ad = txtTurAd.Text, OlusturulmaTarihi = secili.OlusturulmaTarihi };
            if (Calistir(context => ServisFabrikasi.TurServisi(context).Guncelle(tur)))
            {
                TurleriListele(tur.Id);
            }
        }

        private void btnTurSil_Click(object sender, EventArgs e)
        {
            TanimSatiri secili = SeciliSatir(gridViewTurler);
            if (secili == null || !Mesaj.Onay(this, secili.Ad + " türü silinsin mi?"))
            {
                return;
            }

            if (Calistir(context => ServisFabrikasi.TurServisi(context).Sil(secili.Id)))
            {
                TurleriListele(0);
            }
        }

        // ---------- Irk butonları ----------

        private void btnIrkEkle_Click(object sender, EventArgs e)
        {
            TanimSatiri tur = SeciliSatir(gridViewTurler);
            if (tur == null)
            {
                Mesaj.Hata(this, "Önce soldan ırkın ait olduğu türü seçin.");
                return;
            }

            var irk = new Irk { Ad = txtIrkAd.Text, TurId = tur.Id };
            if (Calistir(context => ServisFabrikasi.IrkServisi(context).Ekle(irk)))
            {
                IrklariListele(irk.Id);
            }
        }

        private void btnIrkGuncelle_Click(object sender, EventArgs e)
        {
            TanimSatiri tur = SeciliSatir(gridViewTurler);
            TanimSatiri secili = SeciliSatir(gridViewIrklar);
            if (tur == null || secili == null)
            {
                Mesaj.Hata(this, "Önce listeden bir ırk seçin.");
                return;
            }

            var irk = new Irk { Id = secili.Id, Ad = txtIrkAd.Text, TurId = tur.Id, OlusturulmaTarihi = secili.OlusturulmaTarihi };
            if (Calistir(context => ServisFabrikasi.IrkServisi(context).Guncelle(irk)))
            {
                IrklariListele(irk.Id);
            }
        }

        private void btnIrkSil_Click(object sender, EventArgs e)
        {
            TanimSatiri secili = SeciliSatir(gridViewIrklar);
            if (secili == null || !Mesaj.Onay(this, secili.Ad + " ırkı silinsin mi?"))
            {
                return;
            }

            if (Calistir(context => ServisFabrikasi.IrkServisi(context).Sil(secili.Id)))
            {
                IrklariListele(0);
            }
        }

        // ---------- Yardımcılar ----------

        /// <summary>
        /// İşlemi yeni bir DbContext ile çalıştırır, sonucu mesaj olarak gösterir.
        /// Başarılıysa true döner (çağıran liste yenilenir).
        /// </summary>
        private bool Calistir(Func<KlinikDbContext, IslemSonucu> islem)
        {
            using (var context = new KlinikDbContext())
            {
                IslemSonucu sonuc = islem(context);
                Mesaj.Sonuc(this, sonuc);
                return sonuc.Basarili;
            }
        }

        private static TanimSatiri SeciliSatir(GridView gorunum)
        {
            return gorunum.GetFocusedRow() as TanimSatiri;
        }

        private static void SatiriSec(GridView gorunum, int id)
        {
            if (id == 0)
            {
                return;
            }
            int satirNo = gorunum.LocateByValue("Id", id);
            if (satirNo >= 0)
            {
                gorunum.FocusedRowHandle = satirNo;
            }
        }
    }
}
