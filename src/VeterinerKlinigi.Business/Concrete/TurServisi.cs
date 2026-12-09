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
        private readonly IHayvanRepository _hayvanRepository;

        public TurServisi(IRepository<Tur> turRepository, IRepository<Irk> irkRepository, IHayvanRepository hayvanRepository)
            : base(turRepository)
        {
            _irkRepository = irkRepository ?? throw new ArgumentNullException(nameof(irkRepository));
            _hayvanRepository = hayvanRepository ?? throw new ArgumentNullException(nameof(hayvanRepository));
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

        /// <summary>Hayvanı veya ırkı olan tür silinemez (önce bunlar silinmeli).</summary>
        protected override string SilmeKurallari(Tur tur)
        {
            int hayvanSayisi = _hayvanRepository.Say(h => h.TurId == tur.Id);
            if (hayvanSayisi > 0)
            {
                return tur.Ad + " türünde " + hayvanSayisi + " kayıtlı hayvan var; bu tür silinemez.";
            }

            int irkSayisi = _irkRepository.Say(i => i.TurId == tur.Id);
            if (irkSayisi > 0)
            {
                return tur.Ad + " türünün " + irkSayisi + " ırkı var. Önce ırklarını silin.";
            }
            return null;
        }
    }
}
