using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Klinikte çalışan veteriner hekim.</summary>
    public class Veteriner : Kisi
    {
        private string _diplomaNo;

        /// <summary>Uzmanlık alanı, ör. "Küçük hayvanlar", "Cerrahi".</summary>
        public string UzmanlikAlani { get; set; }

        public string DiplomaNo
        {
            get { return _diplomaNo; }
            set { _diplomaNo = ZorunluMetin(value, "Diploma no"); }
        }

        public List<Randevu> Randevular { get; set; } = new List<Randevu>();

        public List<Muayene> Muayeneler { get; set; } = new List<Muayene>();

        public override string KisaTanim()
        {
            return "Vet. Hek. " + AdSoyad +
                   (string.IsNullOrWhiteSpace(UzmanlikAlani) ? "" : " - " + UzmanlikAlani);
        }
    }
}
