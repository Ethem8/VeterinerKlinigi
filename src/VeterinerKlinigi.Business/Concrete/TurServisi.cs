using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>Hayvan türleri ve ırkları (tanım verileri).</summary>
    public class TurServisi : ServisTemeli<Tur>, ITurServisi
    {
        private readonly IRepository<Irk> _irkRepository;

        public TurServisi(IRepository<Tur> turRepository, IRepository<Irk> irkRepository)
            : base(turRepository)
        {
            _irkRepository = irkRepository ?? throw new ArgumentNullException(nameof(irkRepository));
        }

        protected override string KayitAdi
        {
            get { return "Tür"; }
        }

        /// <summary>Türleri ada göre sıralı getirir (seçim listelerinde düzenli görünsün).</summary>
        public override IslemSonucu<List<Tur>> Listele()
        {
            return CalistirVeri(() => IslemSonucu<List<Tur>>.Basari(
                Repository.Listele().OrderBy(t => t.Ad).ToList(), ""));
        }

        public IslemSonucu<List<Irk>> IrklariListele()
        {
            return CalistirVeri(() => IslemSonucu<List<Irk>>.Basari(
                _irkRepository.Listele().OrderBy(i => i.Ad).ToList(), ""));
        }

        /// <summary>Aynı adla iki tür olamaz.</summary>
        protected override string EklemeKurallari(Tur tur)
        {
            if (string.IsNullOrWhiteSpace(tur.Ad))
            {
                return "Tür adı boş olamaz.";
            }
            tur.Ad = tur.Ad.Trim();
            if (Repository.VarMi(t => t.Ad == tur.Ad && t.Id != tur.Id))
            {
                return tur.Ad + " türü zaten kayıtlı.";
            }
            return null;
        }
    }
}
