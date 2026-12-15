using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>Aşı türleri (Kuduz, Karma...): hangi türe uygulandığı ve tekrar aralığı.</summary>
    public class AsiServisi : ServisTemeli<Asi>, IAsiServisi
    {
        private readonly IRepository<Tur> _turRepository;
        private readonly IAsiKaydiRepository _asiKaydiRepository;

        public AsiServisi(IRepository<Asi> asiRepository, IRepository<Tur> turRepository, IAsiKaydiRepository asiKaydiRepository)
            : base(asiRepository)
        {
            _turRepository = turRepository ?? throw new ArgumentNullException(nameof(turRepository));
            _asiKaydiRepository = asiKaydiRepository ?? throw new ArgumentNullException(nameof(asiKaydiRepository));
        }

        protected override string KayitAdi
        {
            get { return "Aşı"; }
        }

        protected override string EklemeKurallari(Asi asi)
        {
            if (string.IsNullOrWhiteSpace(asi.Ad))
            {
                return "Aşı adı boş olamaz.";
            }
            asi.Ad = asi.Ad.Trim();

            if (asi.TurId.HasValue && !_turRepository.VarMi(t => t.Id == asi.TurId.Value))
            {
                return "Seçilen tür bulunamadı.";
            }
            if (Repository.VarMi(a => a.Ad == asi.Ad && a.TurId == asi.TurId && a.Id != asi.Id))
            {
                return asi.Ad + " aşısı zaten tanımlı.";
            }
            return null;
        }

        /// <summary>Hayvanlara uygulanmış aşı türü silinemez (geçmiş kayıtlar bozulmasın).</summary>
        protected override string SilmeKurallari(Asi asi)
        {
            int kayit = _asiKaydiRepository.Say(k => k.AsiId == asi.Id);
            if (kayit > 0)
            {
                return asi.Ad + " aşısı " + kayit + " kayıtta kullanılmış; silinemez.";
            }
            return null;
        }
    }
}
