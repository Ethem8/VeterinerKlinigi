using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>Hayvan sahipleriyle ilgili iş kuralları.</summary>
    public class SahipServisi : ServisTemeli<Sahip>, ISahipServisi
    {
        private readonly ISahipRepository _sahipRepository;
        private readonly IHayvanRepository _hayvanRepository;

        public SahipServisi(ISahipRepository sahipRepository, IHayvanRepository hayvanRepository)
            : base(sahipRepository)
        {
            _sahipRepository = sahipRepository;
            _hayvanRepository = hayvanRepository ?? throw new ArgumentNullException(nameof(hayvanRepository));
        }

        protected override string KayitAdi
        {
            get { return "Sahip"; }
        }

        public IslemSonucu<List<Sahip>> HayvanlariylaListele()
        {
            return CalistirVeri(() => IslemSonucu<List<Sahip>>.Basari(_sahipRepository.HayvanlariylaListele(), ""));
        }

        /// <summary>Aynı telefon numarası iki aktif sahipte olamaz.</summary>
        protected override string EklemeKurallari(Sahip sahip)
        {
            if (_sahipRepository.TelefonKullaniliyorMu(sahip.Telefon, sahip.Id == 0 ? (int?)null : sahip.Id))
            {
                return sahip.Telefon + " numarası başka bir sahipte kayıtlı.";
            }
            return null;
        }

        /// <summary>Aktif hayvanı olan sahip silinemez; önce hayvanları silinmeli veya başka sahibe aktarılmalı.</summary>
        protected override string SilmeKurallari(Sahip sahip)
        {
            int hayvanSayisi = _hayvanRepository.Say(h => h.SahipId == sahip.Id);
            if (hayvanSayisi > 0)
            {
                return sahip.AdSoyad + " adlı sahibin " + hayvanSayisi + " kayıtlı hayvanı var. " +
                       "Önce hayvanlarını silin veya başka bir sahibe aktarın.";
            }
            return null;
        }
    }
}
