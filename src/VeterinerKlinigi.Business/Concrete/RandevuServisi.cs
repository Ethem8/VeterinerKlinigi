using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>
    /// Randevular. Kurallar: geçerli hasta ve veteriner, çalışma saatleri içinde olmalı,
    /// aynı veterinerin randevuları çakışamaz, geçmişe yeni randevu verilemez.
    /// </summary>
    public class RandevuServisi : ServisTemeli<Randevu>, IRandevuServisi
    {
        /// <summary>Klinik çalışma saatleri (Pazar kapalı).</summary>
        public static readonly TimeSpan MesaiBaslangici = new TimeSpan(9, 0, 0);
        public static readonly TimeSpan MesaiBitisi = new TimeSpan(18, 0, 0);

        private readonly IRandevuRepository _randevuRepository;
        private readonly IHayvanRepository _hayvanRepository;
        private readonly IRepository<Veteriner> _veterinerRepository;

        public RandevuServisi(IRandevuRepository randevuRepository, IHayvanRepository hayvanRepository,
                              IRepository<Veteriner> veterinerRepository)
            : base(randevuRepository)
        {
            _randevuRepository = randevuRepository;
            _hayvanRepository = hayvanRepository ?? throw new ArgumentNullException(nameof(hayvanRepository));
            _veterinerRepository = veterinerRepository ?? throw new ArgumentNullException(nameof(veterinerRepository));
        }

        protected override string KayitAdi
        {
            get { return "Randevu"; }
        }

        public IslemSonucu<List<Randevu>> AralikListele(DateTime baslangic, DateTime bitis)
        {
            return CalistirVeri(() => IslemSonucu<List<Randevu>>.Basari(
                _randevuRepository.AralikListele(baslangic, bitis), ""));
        }

        protected override string EklemeKurallari(Randevu randevu)
        {
            if (!_hayvanRepository.VarMi(h => h.Id == randevu.HayvanId))
            {
                return "Randevu için bir hasta seçin.";
            }
            if (!_veterinerRepository.VarMi(v => v.Id == randevu.VeterinerId))
            {
                return "Randevu için bir veteriner seçin.";
            }

            // Yeni randevu geçmiş bir saate verilemez (eski randevular düzenlenebilir).
            if (randevu.Id == 0 && randevu.BaslangicZamani < DateTime.Now)
            {
                return "Geçmiş bir tarih veya saate randevu verilemez.";
            }

            if (randevu.BaslangicZamani.DayOfWeek == DayOfWeek.Sunday)
            {
                return "Klinik Pazar günleri kapalıdır.";
            }
            if (randevu.BaslangicZamani.TimeOfDay < MesaiBaslangici || randevu.BitisZamani.TimeOfDay > MesaiBitisi
                || randevu.BitisZamani.Date != randevu.BaslangicZamani.Date)
            {
                return "Randevu çalışma saatleri (09:00 - 18:00) içinde olmalıdır.";
            }

            // İptal edilen randevu takvimde yer tutmaz.
            if (randevu.Durum != RandevuDurumu.IptalEdildi && _randevuRepository.CakismaVarMi(randevu))
            {
                return "Veterinerin bu saatte başka bir randevusu var. Farklı bir saat veya veteriner seçin.";
            }
            return null;
        }

        /// <summary>Tamamlanmış (muayenesi yapılmış) randevu silinemez.</summary>
        protected override string SilmeKurallari(Randevu randevu)
        {
            if (randevu.Durum == RandevuDurumu.Tamamlandi)
            {
                return "Tamamlanmış randevu silinemez; geçmiş kaydı olarak saklanır.";
            }
            return null;
        }

        public IslemSonucu DurumDegistir(int randevuId, RandevuDurumu yeniDurum)
        {
            return Calistir(() =>
            {
                Randevu randevu = Repository.GetirId(randevuId);
                if (randevu == null)
                {
                    return IslemSonucu.Hata("Randevu bulunamadı.");
                }

                string hata = DurumKurallari(randevu, yeniDurum);
                if (hata != null)
                {
                    return IslemSonucu.Hata(hata);
                }

                randevu.Durum = yeniDurum;
                Repository.Guncelle(randevu);
                return IslemSonucu.Basari("Randevu durumu güncellendi.");
            });
        }

        private static string DurumKurallari(Randevu randevu, RandevuDurumu yeniDurum)
        {
            if (randevu.Durum == RandevuDurumu.Tamamlandi && yeniDurum != RandevuDurumu.Tamamlandi)
            {
                return "Tamamlanmış randevunun durumu değiştirilemez.";
            }

            bool ileriTarihli = randevu.BaslangicZamani.Date > DateTime.Today;
            if (ileriTarihli && (yeniDurum == RandevuDurumu.Geldi || yeniDurum == RandevuDurumu.Tamamlandi
                                 || yeniDurum == RandevuDurumu.Gelmedi))
            {
                return "İleri tarihli bir randevu için \"geldi / gelmedi / tamamlandı\" işaretlenemez.";
            }
            return null;
        }
    }
}
