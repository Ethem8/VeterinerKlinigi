using VeterinerKlinigi.Entities.Enums;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.Entities.Abstract;
using VeterinerKlinigi.Entities.Concrete;

namespace VeterinerKlinigi.Business.Abstract
{
    /// <summary>Tüm servislerde ortak işlemler (generic arayüz).</summary>
    public interface IServis<T> where T : BaseEntity
    {
        IslemSonucu<List<T>> Listele();

        IslemSonucu<T> Getir(int id);

        IslemSonucu Ekle(T entity);

        IslemSonucu Guncelle(T entity);

        IslemSonucu Sil(int id);

        /// <summary>Silinmiş (pasif) kaydı geri alır.</summary>
        IslemSonucu GeriYukle(int id);
    }

    public interface ISahipServisi : IServis<Sahip>
    {
        /// <summary>Sahipleri hayvanlarıyla birlikte listeler.</summary>
        IslemSonucu<List<Sahip>> HayvanlariylaListele();
    }

    public interface IHayvanServisi : IServis<Hayvan>
    {
        /// <summary>Hayvanları sahip, tür ve ırk bilgileriyle listeler.</summary>
        IslemSonucu<List<Hayvan>> DetayliListele();

        IslemSonucu<List<Hayvan>> SahibinHayvanlari(int sahipId);

        IslemSonucu<Hayvan> GecmisiyleGetir(int hayvanId);
    }

    public interface ITurServisi : IServis<Tur>
    {
        /// <summary>Tüm ırklar (türüne göre süzmek için TurId bilgisiyle).</summary>
        IslemSonucu<List<Irk>> IrklariListele();
    }

    public interface IIrkServisi : IServis<Irk>
    {
        IslemSonucu<List<Irk>> TurunIrklari(int turId);
    }

    public interface IVeterinerServisi : IServis<Veteriner>
    {
    }

    public interface IRandevuServisi : IServis<Randevu>
    {
        /// <summary>Takvimde gösterilecek tarih aralığındaki randevular.</summary>
        IslemSonucu<List<Randevu>> AralikListele(DateTime baslangic, DateTime bitis);

        /// <summary>Randevunun durumunu değiştirir (Geldi, Tamamlandı, İptal...).</summary>
        IslemSonucu DurumDegistir(int randevuId, RandevuDurumu yeniDurum);
    }

    public interface IMuayeneServisi : IServis<Muayene>
    {
        /// <summary>Muayeneyi reçetesiyle kaydeder; ilaçlar stoktan düşer, randevu tamamlanır.</summary>
        IslemSonucu ReceteIleKaydet(Muayene muayene);

        /// <summary>
        /// Kaydedilmiş muayeneyi günceller: metinler, ücret ve veteriner. yeniRecete null değilse
        /// reçete de değişir: eski ilaçlar stoğa iade edilir, yeniler stoktan düşülür (tek transaction).
        /// Boş liste verilirse reçete tamamen kaldırılır.
        /// </summary>
        IslemSonucu BilgileriGuncelle(Muayene degisiklikler, List<ReceteKalemi> yeniRecete = null);

        IslemSonucu<List<Muayene>> DetayliListele(DateTime baslangic, DateTime bitis);

        IslemSonucu<Muayene> DetayliGetir(int muayeneId);

        IslemSonucu<List<Muayene>> SilinenleriListele(DateTime baslangic, DateTime bitis);

        /// <summary>Reçeteye eklenebilecek ilaçlar: stokta olan ve son kullanma tarihi geçmemiş.</summary>
        IslemSonucu<List<Ilac>> KullanilabilirIlaclar();
    }

    public interface IAsiServisi : IServis<Asi>
    {
    }

    public interface IAsiKaydiServisi : IServis<AsiKaydi>
    {
        IslemSonucu<List<AsiKaydi>> DetayliListele();

        /// <summary>
        /// Her hasta ve aşı için en son kayıt; sonraki dozu geçmiş veya önümüzdeki
        /// gün sayısı içinde olanlar (aşı takip listesi).
        /// </summary>
        IslemSonucu<List<AsiKaydi>> TakipListesi(int gunSayisi);
    }

    public interface IIlacServisi : IServis<Ilac>
    {
        /// <summary>Depoya gelen ilacı stoğa ekler.</summary>
        IslemSonucu StokGirisi(int ilacId, int miktar);
    }
}
