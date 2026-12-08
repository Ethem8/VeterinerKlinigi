using DevExpress.XtraEditors;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.UI.Modeller;
using VeterinerKlinigi.UI.Yardimcilar;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>Kayıtlı hastaların (hayvanların) listesi. Ekleme/düzenleme sonraki adımda eklenecek.</summary>
    public partial class HastalarFormu : XtraForm
    {
        public HastalarFormu()
        {
            InitializeComponent();
        }

        private void HastalarFormu_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            using (var context = new KlinikDbContext())
            {
                var sonuc = ServisFabrikasi.HayvanServisi(context).DetayliListele();
                if (!sonuc.Basarili)
                {
                    Mesaj.Hata(this, "Hastalar yüklenemedi:\n" + sonuc.Mesaj);
                    return;
                }

                gridHayvanlar.DataSource = sonuc.Veri.Select(h => new HayvanSatiri(h)).ToList();
            }

            gridViewHayvanlar.BestFitColumns();
        }
    }
}
