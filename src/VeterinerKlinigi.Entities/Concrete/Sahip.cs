using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Hayvan sahibi (müşteri). Bir sahibin birden çok hayvanı olabilir.</summary>
    public class Sahip : Kisi
    {
        public string Adres { get; set; }

        public string Notlar { get; set; }

        public List<Hayvan> Hayvanlar { get; set; } = new List<Hayvan>();

        public override string KisaTanim()
        {
            return AdSoyad + " (" + Telefon + ")";
        }
    }
}
