using DevExpress.XtraEditors;
using VeterinerKlinigi.Business.Concrete;
using VeterinerKlinigi.DataAccess.Concrete;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.UI
{
    /// <summary>
    /// Uygulamanın ana penceresi (DevExpress XtraForm). Şimdilik DevExpress ile veri
    /// katmanının bağlantısını göstermek için hastaları bir GridControl'de listeliyor;
    /// sonraki adımda menülü (Ribbon) ana forma dönüşecek.
    /// </summary>
    public partial class AnaForm : XtraForm
    {
        private KlinikDbContext _context;

        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            _context = new KlinikDbContext();

            // Arayüz veritabanına doğrudan değil, iş katmanındaki servis üzerinden erişir.
            var hayvanServisi = new HayvanServisi(
                new EfHayvanRepository(_context),
                new EfSahipRepository(_context),
                new EfRepository<Tur>(_context),
                new EfRepository<Irk>(_context),
                new EfRandevuRepository(_context));

            var sonuc = hayvanServisi.DetayliListele();
            if (!sonuc.Basarili)
            {
                XtraMessageBox.Show(this, "Hastalar yüklenemedi:\n" + sonuc.Mesaj,
                    "Veteriner Kliniği", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Grid'de anlaşılır sütun adlarıyla göstermek için sadece gerekli alanlar seçilir.
            gridHayvanlar.DataSource = sonuc.Veri
                .Select(h => new
                {
                    h.Id,
                    Adi = h.Ad,
                    Turu = h.Tur.Ad,
                    Irki = h.Irk != null ? h.Irk.Ad : "-",
                    Cinsiyeti = h.Cinsiyet.ToString(),
                    Yasi = h.Yas,
                    Kilo = h.KiloKg,
                    Sahibi = h.Sahip.AdSoyad,
                    Telefon = h.Sahip.Telefon
                })
                .ToList();

            gridViewHayvanlar.BestFitColumns();
        }

        private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _context?.Dispose();
        }
    }
}
