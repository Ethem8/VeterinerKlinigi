using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>Klinikte çalışan veteriner hekimler.</summary>
    public class VeterinerServisi : ServisTemeli<Veteriner>, IVeterinerServisi
    {
        private readonly IRandevuRepository _randevuRepository;

        public VeterinerServisi(IRepository<Veteriner> veterinerRepository, IRandevuRepository randevuRepository)
            : base(veterinerRepository)
        {
            _randevuRepository = randevuRepository ?? throw new ArgumentNullException(nameof(randevuRepository));
        }

        protected override string KayitAdi
        {
            get { return "Veteriner"; }
        }

        /// <summary>Diploma numarası ve telefon başka bir veterinerde kayıtlı olamaz.</summary>
        protected override string EklemeKurallari(Veteriner veteriner)
        {
            if (Repository.VarMi(v => v.DiplomaNo == veteriner.DiplomaNo && v.Id != veteriner.Id))
            {
                return veteriner.DiplomaNo + " diploma numarası başka bir veterinerde kayıtlı.";
            }
            if (Repository.VarMi(v => v.Telefon == veteriner.Telefon && v.Id != veteriner.Id))
            {
                return veteriner.Telefon + " numarası başka bir veterinerde kayıtlı.";
            }
            return null;
        }

        /// <summary>İleri tarihli bekleyen randevusu olan veteriner silinemez.</summary>
        protected override string SilmeKurallari(Veteriner veteriner)
        {
            int bekleyen = _randevuRepository.Say(r => r.VeterinerId == veteriner.Id
                                                     && r.Durum == RandevuDurumu.Planlandi
                                                     && r.BaslangicZamani >= DateTime.Now);
            if (bekleyen > 0)
            {
                return veteriner.AdSoyad + " adlı veterinerin " + bekleyen +
                       " bekleyen randevusu var. Önce randevuları başka bir veterinere aktarın veya iptal edin.";
            }
            return null;
        }
    }
}
