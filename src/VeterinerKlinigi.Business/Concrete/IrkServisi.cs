using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>Türlere bağlı ırklar (Tekir → Kedi, Kangal → Köpek...).</summary>
    public class IrkServisi : ServisTemeli<Irk>, IIrkServisi
    {
        private readonly IRepository<Tur> _turRepository;
        private readonly IHayvanRepository _hayvanRepository;

        public IrkServisi(IRepository<Irk> irkRepository, IRepository<Tur> turRepository, IHayvanRepository hayvanRepository)
            : base(irkRepository)
        {
            _turRepository = turRepository ?? throw new ArgumentNullException(nameof(turRepository));
            _hayvanRepository = hayvanRepository ?? throw new ArgumentNullException(nameof(hayvanRepository));
        }

        protected override string KayitAdi
        {
            get { return "Irk"; }
        }

        public IslemSonucu<List<Irk>> TurunIrklari(int turId)
        {
            return CalistirVeri(() => IslemSonucu<List<Irk>>.Basari(
                Repository.Listele(i => i.TurId == turId).OrderBy(i => i.Ad).ToList(), ""));
        }

        /// <summary>Irk geçerli bir türe bağlı olmalı; aynı türde aynı adla iki ırk olamaz.</summary>
        protected override string EklemeKurallari(Irk irk)
        {
            if (string.IsNullOrWhiteSpace(irk.Ad))
            {
                return "Irk adı boş olamaz.";
            }
            irk.Ad = irk.Ad.Trim();

            if (!_turRepository.VarMi(t => t.Id == irk.TurId))
            {
                return "Önce ırkın ait olduğu türü seçin.";
            }
            if (Repository.VarMi(i => i.TurId == irk.TurId && i.Ad == irk.Ad && i.Id != irk.Id))
            {
                return irk.Ad + " ırkı bu türde zaten kayıtlı.";
            }
            return null;
        }

        /// <summary>Kayıtlı bir hayvanın ırkı silinemez.</summary>
        protected override string SilmeKurallari(Irk irk)
        {
            int hayvanSayisi = _hayvanRepository.Say(h => h.IrkId == irk.Id);
            if (hayvanSayisi > 0)
            {
                return irk.Ad + " ırkında " + hayvanSayisi + " kayıtlı hayvan var; bu ırk silinemez.";
            }
            return null;
        }
    }
}
