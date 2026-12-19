using System.IO;
using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>DevExpress'in hazır SVG simge kütüphanesinden simge getirir.</summary>
    public static class Simgeler
    {
        // Yollar DevExpress.Images kütüphanesindeki adlarla birebir aynı yazılmalı.
        public const string AnaSayfa = "SvgImages/Icon Builder/Actions_Home.svg";
        public const string RandevuRaporu = "SvgImages/Business Objects/BO_Report.svg";
        public const string MuayeneRaporu = "SvgImages/Export/ExportToPDF.svg";
        public const string Excel = "SvgImages/Export/ExportToXLSX.svg";
        public const string Yazdir = "SvgImages/Icon Builder/Actions_Print.svg";
        public const string Sahipler = "SvgImages/Business Objects/BO_Customer.svg";
        public const string Hastalar = "SvgImages/Business Objects/BO_Contact.svg";
        public const string Randevular = "SvgImages/Scheduling/Calendar.svg";
        public const string Veterinerler = "SvgImages/Outlook Inspired/Doctor.svg";
        public const string Muayeneler = "SvgImages/Business Objects/BO_Note.svg";
        public const string Asilar = "SvgImages/Scheduling/AppointmentReminder.svg";
        public const string Stok = "SvgImages/Business Objects/BO_Product.svg";
        public const string Tanimlar = "SvgImages/Business Objects/BO_Category.svg";

        /// <summary>
        /// Simgeyi getirir. Kütüphane kaynak adlarını küçük harfle tuttuğu için önce yol olduğu gibi,
        /// sonra küçük harfle, en son yalnızca dosya adıyla (ör. "bo_customer") aranır.
        /// Simge bulunamazsa null döner; buton simgesiz görünür ama uygulama çalışmaya devam eder.
        /// </summary>
        public static SvgImage Getir(string yol)
        {
            if (string.IsNullOrEmpty(yol))
            {
                return null;
            }

            try
            {
                return ImageResourceCache.Default.GetSvgImage(yol)
                       ?? ImageResourceCache.Default.GetSvgImage(yol.ToLowerInvariant())
                       ?? ImageResourceCache.Default.GetSvgImageById(Path.GetFileNameWithoutExtension(yol));
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
