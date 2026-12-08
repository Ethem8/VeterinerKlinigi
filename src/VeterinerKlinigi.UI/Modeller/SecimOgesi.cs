using System.ComponentModel;

namespace VeterinerKlinigi.UI.Modeller
{
    /// <summary>
    /// Açılır listelerde (LookUpEdit) gösterilen basit seçenek: Id + görünen ad.
    /// UstId, bağlı listeleri süzmek için kullanılır (ör. ırkın ait olduğu tür).
    /// </summary>
    public class SecimOgesi
    {
        public SecimOgesi(int id, string ad, int ustId = 0)
        {
            Id = id;
            Ad = ad;
            UstId = ustId;
        }

        [Browsable(false)]
        public int Id { get; }

        public string Ad { get; }

        [Browsable(false)]
        public int UstId { get; }
    }
}
