using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.DataAccess.Abstract
{
    // Tabloya özgü sorgular. Her arayüz ortak IRepository<T> işlemlerini kalıtımla alır
    // ve yalnızca kendine özel metotları ekler.

    public interface ISahipRepository : IRepository<Sahip>
    {
        /// <summary>Sahipleri hayvanlarıyla birlikte getirir.</summary>
        List<Sahip> HayvanlariylaListele();

        /// <summary>Telefon başka bir aktif sahipte kayıtlı mı? (güncellemede kendisi hariç tutulur)</summary>
        bool TelefonKullaniliyorMu(string telefon, int? haricSahipId = null);
    }

    public interface IHayvanRepository : IRepository<Hayvan>
    {
        /// <summary>Hayvanları sahip, tür ve ırk bilgileriyle getirir.</summary>
        List<Hayvan> DetayliListele();

        List<Hayvan> SahibinHayvanlari(int sahipId);

        /// <summary>Hayvan kartı için muayene ve aşı geçmişiyle birlikte getirir.</summary>
        Hayvan GecmisiyleGetir(int hayvanId);
    }

    public interface IRandevuRepository : IRepository<Randevu>
    {
        /// <summary>Verilen günün randevuları (hayvan, sahip, veteriner bilgisiyle).</summary>
        List<Randevu> GunlukListele(DateTime gun);

        /// <summary>[baslangic, bitis) aralığındaki randevular (takvim ekranı için).</summary>
        List<Randevu> AralikListele(DateTime baslangic, DateTime bitis);

        /// <summary>Veterinerin o saat aralığında başka bir randevusu var mı?</summary>
        bool CakismaVarMi(Randevu randevu);
    }

    public interface IMuayeneRepository : IRepository<Muayene>
    {
        /// <summary>
        /// Muayeneyi reçete kalemleriyle birlikte ekler. Aynı DbContext'te izlenen diğer değişiklikler
        /// (ilaç stoklarının düşmesi, randevunun "tamamlandı" olması) da aynı transaction'da kaydedilir:
        /// ya hepsi kaydedilir ya hiçbiri.
        /// </summary>
        void ReceteIleEkle(Muayene muayene);

        /// <summary>[baslangic, bitis) aralığındaki muayeneler (hasta, sahip, veteriner, reçete ile).</summary>
        List<Muayene> DetayliListele(DateTime baslangic, DateTime bitis);

        /// <summary>
        /// Muayenenin reçetesini yenisiyle değiştirir. Eski kalemler silinir, yeniler eklenir;
        /// izlenen stok değişiklikleri ve muayene bilgileri aynı transaction'da kaydedilir.
        /// </summary>
        void ReceteyiDegistir(Muayene muayene, List<ReceteKalemi> yeniKalemler);

        /// <summary>Silinmiş (pasif) muayeneler, geri almak için.</summary>
        List<Muayene> SilinenleriListele(DateTime baslangic, DateTime bitis);

        /// <summary>Tek muayene, reçetesindeki ilaçlarla birlikte.</summary>
        Muayene DetayliGetir(int muayeneId);
    }

    public interface IIlacRepository : IRepository<Ilac>
    {
        /// <summary>Stoğu kritik seviyede veya altında olan ilaçlar.</summary>
        List<Ilac> KritikStoktakiler();

        /// <summary>İlacın veritabanındaki güncel stoğu; ilaç yoksa null.</summary>
        int? StokMiktariGetir(int ilacId);
    }

    public interface IAsiKaydiRepository : IRepository<AsiKaydi>
    {
        /// <summary>Önümüzdeki gün sayısı içinde yapılması gereken (veya gecikmiş) aşılar.</summary>
        List<AsiKaydi> YaklasanAsilar(int gunSayisi);

        /// <summary>Tüm aşı kayıtları (hasta, sahip, tür, aşı ve veteriner bilgisiyle).</summary>
        List<AsiKaydi> DetayliListele();
    }
}
