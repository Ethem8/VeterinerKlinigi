using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.Entities.Concrete
{
    /// <summary>Hayvan türü: Kedi, Köpek, Kuş... Her türün ırkları vardır.</summary>
    public class Tur : BaseEntity
    {
        public string Ad { get; set; }

        public List<Irk> Irklar { get; set; } = new List<Irk>();

        public override string ToString()
        {
            return Ad;
        }
    }

    /// <summary>Türe bağlı ırk: Tekir (Kedi), Golden Retriever (Köpek)...</summary>
    public class Irk : BaseEntity
    {
        public string Ad { get; set; }

        public int TurId { get; set; }
        public Tur Tur { get; set; }

        public override string ToString()
        {
            return Ad;
        }
    }
}
