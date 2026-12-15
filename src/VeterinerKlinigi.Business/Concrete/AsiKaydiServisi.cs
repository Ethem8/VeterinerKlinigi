using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>
    /// Hastalara yapılan aşılar. Sonraki doz tarihi aşı türünün tekrar aralığından
    /// otomatik hesaplanır; takip listesi geciken ve yaklaşan aşıları gösterir.
    /// </summary>
    public class AsiKaydiServisi : ServisTemeli<AsiKaydi>, IAsiKaydiServisi
    {
        private readonly IAsiKaydiRepository _asiKaydiRepository;
        private readonly IHayvanRepository _hayvanRepository;
        private readonly IRepository<Asi> _asiRepository;
        private readonly IRepository<Veteriner> _veterinerRepository;

        public AsiKaydiServisi(IAsiKaydiRepository asiKaydiRepository, IHayvanRepository hayvanRepository,
                               IRepository<Asi> asiRepository, IRepository<Veteriner> veterinerRepository)
            : base(asiKaydiRepository)
        {
            _asiKaydiRepository = asiKaydiRepository;
            _hayvanRepository = hayvanRepository ?? throw new ArgumentNullException(nameof(hayvanRepository));
            _asiRepository = asiRepository ?? throw new ArgumentNullException(nameof(asiRepository));
            _veterinerRepository = veterinerRepository ?? throw new ArgumentNullException(nameof(veterinerRepository));
        }

        protected override string KayitAdi
        {
            get { return "Aşı kaydı"; }
        }

        /// <summary>
        /// Hasta, aşı ve veteriner geçerli olmalı; aşı hastanın türüne uygun olmalı; tarih ileri olamaz.
        /// Kurallardan geçen kaydın sonraki doz tarihi burada hesaplanır.
        /// </summary>
        protected override string EklemeKurallari(AsiKaydi kayit)
        {
            Hayvan hayvan = _hayvanRepository.GetirId(kayit.HayvanId);
            if (hayvan == null)
            {
                return "Aşının yapıldığı hastayı seçin.";
            }

            Asi asi = _asiRepository.GetirId(kayit.AsiId);
            if (asi == null)
            {
                return "Yapılan aşıyı seçin.";
            }
            if (asi.TurId.HasValue && asi.TurId.Value != hayvan.TurId)
            {
                return asi.Ad + " aşısı bu hastanın türüne uygulanmaz.";
            }

            if (!_veterinerRepository.VarMi(v => v.Id == kayit.VeterinerId))
            {
                return "Aşıyı yapan veterineri seçin.";
            }
            if (kayit.UygulamaTarihi.Date > DateTime.Today)
            {
                return "Uygulama tarihi ileri bir gün olamaz.";
            }

            // Sonraki doz: AsiKaydi'nin kendi metodu kullanılır; navigation geçici atanıp
            // kaldırılır ki kayıt sırasında aşı türü yeniden kaydedilmeye çalışılmasın.
            kayit.Asi = asi;
            kayit.SonrakiTarihiHesapla();
            kayit.Asi = null;
            return null;
        }

        public IslemSonucu<List<AsiKaydi>> DetayliListele()
        {
            return CalistirVeri(() => IslemSonucu<List<AsiKaydi>>.Basari(_asiKaydiRepository.DetayliListele(), ""));
        }

        public IslemSonucu<List<AsiKaydi>> TakipListesi(int gunSayisi)
        {
            return CalistirVeri(() =>
            {
                DateTime sinir = DateTime.Today.AddDays(gunSayisi);

                // Aynı aşının yeni dozu yapıldıysa eski kaydın tarihi önemsizdir: her hasta+aşı için son kayıt alınır.
                List<AsiKaydi> liste = _asiKaydiRepository.DetayliListele()
                    .GroupBy(k => new { k.HayvanId, k.AsiId })
                    .Select(g => g.OrderByDescending(k => k.UygulamaTarihi).First())
                    .Where(k => k.SonrakiTarih.HasValue && k.SonrakiTarih.Value.Date <= sinir)
                    .OrderBy(k => k.SonrakiTarih)
                    .ToList();
                return IslemSonucu<List<AsiKaydi>>.Basari(liste, "");
            });
        }
    }
}
