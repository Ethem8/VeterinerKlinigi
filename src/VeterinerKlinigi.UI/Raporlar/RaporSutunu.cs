using DevExpress.XtraPrinting;

namespace VeterinerKlinigi.UI.Raporlar
{
    /// <summary>Rapor tablosundaki bir sütun: başlık, veri alanı, genişlik oranı ve biçim.</summary>
    public class RaporSutunu
    {
        public RaporSutunu(string baslik, string alan, float genislik, string bicim = null,
                           TextAlignment hizalama = TextAlignment.MiddleLeft)
        {
            Baslik = baslik;
            Alan = alan;
            Genislik = genislik;
            Bicim = bicim;
            Hizalama = hizalama;
        }

        public string Baslik { get; }

        /// <summary>Veri kaynağındaki özelliğin adı (ör. "Hasta").</summary>
        public string Alan { get; }

        /// <summary>Sütunun tablodaki göreli genişliği.</summary>
        public float Genislik { get; }

        /// <summary>İsteğe bağlı biçim, ör. "{0:N2}" veya "{0:dd.MM.yyyy}".</summary>
        public string Bicim { get; }

        public TextAlignment Hizalama { get; }

        /// <summary>Sağa yaslı para sütunu için kısayol.</summary>
        public static RaporSutunu Para(string baslik, string alan, float genislik)
        {
            return new RaporSutunu(baslik, alan, genislik, "{0:N2}", TextAlignment.MiddleRight);
        }
    }
}
