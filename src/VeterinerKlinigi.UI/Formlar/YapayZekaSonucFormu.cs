using DevExpress.XtraEditors;

namespace VeterinerKlinigi.UI.Formlar
{
    /// <summary>Yapay zekanın ön değerlendirmesini gösteren pencere (salt okunur, kopyalanabilir).</summary>
    public partial class YapayZekaSonucFormu : TemelForm
    {
        public YapayZekaSonucFormu(string baslik, string metin, string asistanAdi)
        {
            InitializeComponent();
            Text = baslik;
            memoSonuc.Text = (metin ?? string.Empty).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            lblUyari.Text = asistanAdi + " tarafından üretildi. Bu öneriler bilgi amaçlıdır; tanı ve tedavi kararı veteriner hekime aittir.";
        }

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            if (memoSonuc.Text.Length > 0)
            {
                Clipboard.SetText(memoSonuc.Text);
                btnKopyala.Text = "Kopyalandı";
            }
        }
    }
}
