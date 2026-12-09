using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace VeterinerKlinigi.UI.Yardimcilar
{
    /// <summary>DevExpress'in hazır SVG simge kütüphanesinden simge getirir.</summary>
    public static class Simgeler
    {
        public const string Sahipler = "svgimages/business objects/bo_customer.svg";
        public const string Hastalar = "svgimages/business objects/bo_contact.svg";
        public const string Tanimlar = "svgimages/business objects/bo_category.svg";

        /// <summary>Simge bulunamazsa null döner; buton simgesiz görünür ama uygulama çalışmaya devam eder.</summary>
        public static SvgImage Getir(string yol)
        {
            try
            {
                return ImageResourceCache.Default.GetSvgImage(yol);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
