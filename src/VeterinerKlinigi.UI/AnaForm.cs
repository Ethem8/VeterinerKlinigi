using DevExpress.XtraEditors;
using VeterinerKlinigi.DataAccess.Concrete;
using VeterinerKlinigi.DataAccess.Context;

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
            try
            {
                _context = new KlinikDbContext();
                var hayvanRepository = new EfHayvanRepository(_context);

                // Grid'de anlaşılır sütun adlarıyla göstermek için sadece gerekli alanlar seçilir.
                gridHayvanlar.DataSource = hayvanRepository.DetayliListele()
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
            catch (Exception ex)
            {
                XtraMessageBox.Show(this,
                    "Hastalar yüklenemedi:\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Veteriner Kliniği", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _context?.Dispose();
        }
    }
}
