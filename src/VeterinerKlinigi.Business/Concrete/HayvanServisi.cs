using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>Hastalarla (hayvanlarla) ilgili iş kuralları.</summary>
    public class HayvanServisi : ServisTemeli<Hayvan>, IHayvanServisi
    {
        private readonly IHayvanRepository _hayvanRepository;
        private readonly ISahipRepository _sahipRepository;
        private readonly IRepository<Tur> _turRepository;
        private readonly IRepository<Irk> _irkRepository;
        private readonly IRandevuRepository _randevuRepository;

        public HayvanServisi(IHayvanRepository hayvanRepository,
                             ISahipRepository sahipRepository,
                             IRepository<Tur> turRepository,
                             IRepository<Irk> irkRepository,
                             IRandevuRepository randevuRepository)
            : base(hayvanRepository)
        {
            _hayvanRepository = hayvanRepository;
            _sahipRepository = sahipRepository ?? throw new ArgumentNullException(nameof(sahipRepository));
            _turRepository = turRepository ?? throw new ArgumentNullException(nameof(turRepository));
            _irkRepository = irkRepository ?? throw new ArgumentNullException(nameof(irkRepository));
            _randevuRepository = randevuRepository ?? throw new ArgumentNullException(nameof(randevuRepository));
        }

        protected override string KayitAdi
        {
            get { return "Hayvan"; }
        }

        public IslemSonucu<List<Hayvan>> DetayliListele()
        {
            return CalistirVeri(() => IslemSonucu<List<Hayvan>>.Basari(_hayvanRepository.DetayliListele(), ""));
        }

        public IslemSonucu<List<Hayvan>> SahibinHayvanlari(int sahipId)
        {
            return CalistirVeri(() => IslemSonucu<List<Hayvan>>.Basari(_hayvanRepository.SahibinHayvanlari(sahipId), ""));
        }

        public IslemSonucu<Hayvan> GecmisiyleGetir(int hayvanId)
        {
            return CalistirVeri(() =>
            {
                Hayvan hayvan = _hayvanRepository.GecmisiyleGetir(hayvanId);
                return hayvan == null
                    ? IslemSonucu<Hayvan>.Hata("Hayvan bulunamadı.")
                    : IslemSonucu<Hayvan>.Basari(hayvan, "");
            });
        }

        protected override string EklemeKurallari(Hayvan hayvan)
        {
            if (!_sahipRepository.VarMi(s => s.Id == hayvan.SahipId))
            {
                return "Lütfen geçerli bir sahip seçin.";
            }

            if (!_turRepository.VarMi(t => t.Id == hayvan.TurId))
            {
                return "Lütfen geçerli bir tür seçin.";
            }

            // Seçilen ırk, seçilen türe ait olmalı (ör. "Kangal" bir kedi ırkı olamaz).
            if (hayvan.IrkId.HasValue && !_irkRepository.VarMi(i => i.Id == hayvan.IrkId.Value && i.TurId == hayvan.TurId))
            {
                return "Seçilen ırk, seçilen türe ait değil.";
            }

            if (!string.IsNullOrWhiteSpace(hayvan.MikrocipNo))
            {
                string mikrocip = hayvan.MikrocipNo.Trim();
                if (mikrocip.Length != 15 || !mikrocip.All(char.IsDigit))
                {
                    return "Mikroçip numarası 15 haneli bir sayı olmalıdır.";
                }
                if (_hayvanRepository.VarMi(h => h.MikrocipNo == mikrocip && h.Id != hayvan.Id))
                {
                    return mikrocip + " mikroçip numarası başka bir hayvanda kayıtlı.";
                }
                hayvan.MikrocipNo = mikrocip;
            }
            else
            {
                hayvan.MikrocipNo = null;
            }

            return null;
        }

        /// <summary>İleri tarihli, iptal edilmemiş randevusu olan hayvan silinemez.</summary>
        protected override string SilmeKurallari(Hayvan hayvan)
        {
            DateTime simdi = DateTime.Now;
            int bekleyenRandevu = _randevuRepository.Say(r => r.HayvanId == hayvan.Id
                                                           && r.BaslangicZamani > simdi
                                                           && r.Durum == RandevuDurumu.Planlandi);
            if (bekleyenRandevu > 0)
            {
                return hayvan.Ad + " için " + bekleyenRandevu + " bekleyen randevu var. Önce randevuları iptal edin.";
            }
            return null;
        }
    }
}
