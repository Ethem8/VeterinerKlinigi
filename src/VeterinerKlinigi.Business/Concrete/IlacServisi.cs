using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>İlaç ve sarf malzemesi stoğu.</summary>
    public class IlacServisi : ServisTemeli<Ilac>, IIlacServisi
    {
        public IlacServisi(IIlacRepository ilacRepository) : base(ilacRepository)
        {
        }

        protected override string KayitAdi
        {
            get { return "İlaç"; }
        }

        public override IslemSonucu<List<Ilac>> Listele()
        {
            return CalistirVeri(() => IslemSonucu<List<Ilac>>.Basari(
                Repository.Listele().OrderBy(i => i.Ad).ToList(), ""));
        }

        /// <summary>Aynı adla iki ilaç olamaz.</summary>
        protected override string EklemeKurallari(Ilac ilac)
        {
            if (Repository.VarMi(i => i.Ad == ilac.Ad && i.Id != ilac.Id))
            {
                return ilac.Ad + " adlı ilaç zaten kayıtlı.";
            }
            return null;
        }

        public IslemSonucu StokGirisi(int ilacId, int miktar)
        {
            return Calistir(() =>
            {
                Ilac ilac = Repository.GetirId(ilacId);
                if (ilac == null)
                {
                    return IslemSonucu.Hata("İlaç bulunamadı.");
                }

                ilac.StogaEkle(miktar); // miktar <= 0 ise ArgumentException → mesaj
                Repository.Guncelle(ilac);
                return IslemSonucu.Basari(ilac.Ad + " stoğuna " + miktar + " eklendi. Yeni stok: " + ilac.StokMiktari + ".");
            });
        }
    }
}
