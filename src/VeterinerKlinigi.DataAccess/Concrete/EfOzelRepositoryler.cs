using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.DataAccess.Concrete
{
    public class EfSahipRepository : EfRepository<Sahip>, ISahipRepository
    {
        public EfSahipRepository(KlinikDbContext context) : base(context)
        {
        }

        public List<Sahip> HayvanlariylaListele()
        {
            return Tablo.Include(s => s.Hayvanlar)
                        .OrderBy(s => s.Soyad).ThenBy(s => s.Ad)
                        .ToList();
        }

        public bool TelefonKullaniliyorMu(string telefon, int? haricSahipId = null)
        {
            return Tablo.Any(s => s.Telefon == telefon && (haricSahipId == null || s.Id != haricSahipId));
        }
    }

    public class EfHayvanRepository : EfRepository<Hayvan>, IHayvanRepository
    {
        public EfHayvanRepository(KlinikDbContext context) : base(context)
        {
        }

        public List<Hayvan> DetayliListele()
        {
            return Tablo.Include(h => h.Sahip)
                        .Include(h => h.Tur)
                        .Include(h => h.Irk)
                        .OrderBy(h => h.Ad)
                        .ToList();
        }

        public List<Hayvan> SahibinHayvanlari(int sahipId)
        {
            return Tablo.Include(h => h.Tur)
                        .Include(h => h.Irk)
                        .Where(h => h.SahipId == sahipId)
                        .OrderBy(h => h.Ad)
                        .ToList();
        }

        public Hayvan GecmisiyleGetir(int hayvanId)
        {
            return Tablo.Include(h => h.Sahip)
                        .Include(h => h.Tur)
                        .Include(h => h.Irk)
                        .Include(h => h.Muayeneler).ThenInclude(m => m.Veteriner)
                        .Include(h => h.AsiKayitlari).ThenInclude(k => k.Asi)
                        .Include(h => h.Randevular).ThenInclude(r => r.Veteriner)
                        .AsSplitQuery() // birden çok liste tek sorguda birleşince satırlar katlanmasın
                        .FirstOrDefault(h => h.Id == hayvanId);
        }
    }

    public class EfRandevuRepository : EfRepository<Randevu>, IRandevuRepository
    {
        public EfRandevuRepository(KlinikDbContext context) : base(context)
        {
        }

        public List<Randevu> GunlukListele(DateTime gun)
        {
            DateTime baslangic = gun.Date;
            DateTime bitis = baslangic.AddDays(1);
            return Tablo.Include(r => r.Hayvan).ThenInclude(h => h.Sahip)
                        .Include(r => r.Veteriner)
                        .Where(r => r.BaslangicZamani >= baslangic && r.BaslangicZamani < bitis)
                        .OrderBy(r => r.BaslangicZamani)
                        .ToList();
        }

        public List<Randevu> AralikListele(DateTime baslangic, DateTime bitis)
        {
            return Tablo.Include(r => r.Hayvan).ThenInclude(h => h.Sahip)
                        .Include(r => r.Hayvan).ThenInclude(h => h.Tur)
                        .Include(r => r.Veteriner)
                        .Where(r => r.BaslangicZamani >= baslangic && r.BaslangicZamani < bitis)
                        .OrderBy(r => r.BaslangicZamani)
                        .ToList();
        }

        public bool CakismaVarMi(Randevu randevu)
        {
            if (randevu == null) throw new ArgumentNullException(nameof(randevu));

            // Aynı veterinerin o günkü iptal edilmemiş randevuları veritabanından çekilir,
            // çakışma kontrolü Randevu sınıfının kendi metoduyla bellekte yapılır.
            DateTime gun = randevu.BaslangicZamani.Date;
            DateTime ertesiGun = gun.AddDays(1);
            var ayniGunRandevular = Tablo
                .Where(r => r.VeterinerId == randevu.VeterinerId
                         && r.Id != randevu.Id
                         && r.Durum != RandevuDurumu.IptalEdildi
                         && r.BaslangicZamani >= gun.AddDays(-1)
                         && r.BaslangicZamani < ertesiGun)
                .ToList();

            return ayniGunRandevular.Any(r => r.CakisiyorMu(randevu));
        }
    }

    public class EfMuayeneRepository : EfRepository<Muayene>, IMuayeneRepository
    {
        public EfMuayeneRepository(KlinikDbContext context) : base(context)
        {
        }

        public void ReceteIleEkle(Muayene muayene)
        {
            if (muayene == null) throw new ArgumentNullException(nameof(muayene));

            // Açık transaction: muayene, reçete kalemleri, stok düşüşleri ve randevu durumu birlikte.
            using (var islem = Context.Database.BeginTransaction())
            {
                Tablo.Add(muayene);
                Context.SaveChanges();
                islem.Commit();
            }
        }

        public List<Muayene> DetayliListele(DateTime baslangic, DateTime bitis)
        {
            return Tablo.Include(m => m.Hayvan).ThenInclude(h => h.Sahip)
                        .Include(m => m.Hayvan).ThenInclude(h => h.Tur)
                        .Include(m => m.Veteriner)
                        .Include(m => m.ReceteKalemleri)
                        .Where(m => m.Tarih >= baslangic && m.Tarih < bitis)
                        .OrderByDescending(m => m.Tarih)
                        .AsSplitQuery()
                        .ToList();
        }

        public void ReceteyiDegistir(Muayene muayene, List<ReceteKalemi> yeniKalemler)
        {
            if (muayene == null) throw new ArgumentNullException(nameof(muayene));

            using (var islem = Context.Database.BeginTransaction())
            {
                List<ReceteKalemi> eskiKalemler = muayene.ReceteKalemleri.ToList();
                Context.Set<ReceteKalemi>().RemoveRange(eskiKalemler); // reçete kalemi gerçekten silinir
                muayene.ReceteKalemleri.Clear();

                foreach (ReceteKalemi kalem in yeniKalemler)
                {
                    kalem.MuayeneId = muayene.Id;
                    Context.Set<ReceteKalemi>().Add(kalem);
                }

                Context.SaveChanges();
                islem.Commit();
            }
        }

        public List<Muayene> SilinenleriListele(DateTime baslangic, DateTime bitis)
        {
            return Tablo.IgnoreQueryFilters()
                        .Include(m => m.Hayvan).ThenInclude(h => h.Sahip)
                        .Include(m => m.Hayvan).ThenInclude(h => h.Tur)
                        .Include(m => m.Veteriner)
                        .Include(m => m.ReceteKalemleri)
                        .Where(m => !m.AktifMi && m.Tarih >= baslangic && m.Tarih < bitis)
                        .OrderByDescending(m => m.Tarih)
                        .AsSplitQuery()
                        .ToList();
        }

        public Muayene DetayliGetir(int muayeneId)
        {
            return Tablo.Include(m => m.Hayvan).ThenInclude(h => h.Sahip)
                        .Include(m => m.Hayvan).ThenInclude(h => h.Tur)
                        .Include(m => m.Hayvan).ThenInclude(h => h.Irk)
                        .Include(m => m.Veteriner)
                        .Include(m => m.ReceteKalemleri).ThenInclude(k => k.Ilac)
                        .AsSplitQuery()
                        .FirstOrDefault(m => m.Id == muayeneId);
        }
    }

    public class EfIlacRepository : EfRepository<Ilac>, IIlacRepository
    {
        public EfIlacRepository(KlinikDbContext context) : base(context)
        {
        }

        public List<Ilac> KritikStoktakiler()
        {
            return Tablo.Where(i => i.StokMiktari <= i.KritikSeviye)
                        .OrderBy(i => i.StokMiktari)
                        .ToList();
        }

        public int? StokMiktariGetir(int ilacId)
        {
            // Sadece sayı okunur; kayıt izlemeye (tracking) alınmadığı için ardından yapılan güncellemeyle çakışmaz.
            return Tablo.Where(i => i.Id == ilacId)
                        .Select(i => (int?)i.StokMiktari)
                        .FirstOrDefault();
        }
    }

    public class EfAsiKaydiRepository : EfRepository<AsiKaydi>, IAsiKaydiRepository
    {
        public EfAsiKaydiRepository(KlinikDbContext context) : base(context)
        {
        }

        public List<AsiKaydi> YaklasanAsilar(int gunSayisi)
        {
            if (gunSayisi < 0) throw new ArgumentOutOfRangeException(nameof(gunSayisi), "Gün sayısı negatif olamaz.");

            DateTime sinir = DateTime.Today.AddDays(gunSayisi + 1);
            return Tablo.Include(k => k.Hayvan).ThenInclude(h => h.Sahip)
                        .Include(k => k.Asi)
                        .Where(k => k.SonrakiTarih != null && k.SonrakiTarih < sinir)
                        .OrderBy(k => k.SonrakiTarih)
                        .ToList();
        }

        public List<AsiKaydi> DetayliListele()
        {
            return Tablo.Include(k => k.Hayvan).ThenInclude(h => h.Sahip)
                        .Include(k => k.Hayvan).ThenInclude(h => h.Tur)
                        .Include(k => k.Asi)
                        .Include(k => k.Veteriner)
                        .OrderByDescending(k => k.UygulamaTarihi)
                        .ToList();
        }
    }
}
