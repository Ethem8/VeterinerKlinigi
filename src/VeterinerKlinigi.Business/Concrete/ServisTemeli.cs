using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>
    /// Tüm servislerin ortak temel sınıfı (generic, soyut).
    /// Ekle/Güncelle/Sil akışı burada bir kez yazılır; alt sınıflar sadece kendi
    /// iş kurallarını <see cref="EklemeKurallari"/>, <see cref="GuncellemeKurallari"/> ve
    /// <see cref="SilmeKurallari"/> metotlarını ezerek (override) ekler.
    /// </summary>
    public abstract class ServisTemeli<T> : IServis<T> where T : BaseEntity
    {
        protected readonly IRepository<T> Repository;

        protected ServisTemeli(IRepository<T> repository)
        {
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>Mesajlarda kullanılacak kayıt adı, ör. "Sahip", "Hayvan".</summary>
        protected abstract string KayitAdi { get; }

        // ---------- Alt sınıfların ezebileceği iş kuralları ----------

        /// <summary>Kural ihlali varsa hata mesajını, yoksa null döndürür.</summary>
        protected virtual string EklemeKurallari(T entity)
        {
            return null;
        }

        protected virtual string GuncellemeKurallari(T entity)
        {
            return EklemeKurallari(entity);
        }

        protected virtual string SilmeKurallari(T entity)
        {
            return null;
        }

        /// <summary>
        /// Silmeden hemen önce bağlı kayıtları düzenlemek için (ör. muayene silinince randevuyu geri açmak).
        /// Değişiklikler aynı kayıt işleminde veritabanına yazılır.
        /// </summary>
        protected virtual void SilmeHazirligi(T entity)
        {
        }

        /// <summary>Geri yüklenen kayıt, yeni eklenen kayıtla aynı kurallardan geçer (ör. telefon tekrarı).</summary>
        protected virtual string GeriYuklemeKurallari(T entity)
        {
            return EklemeKurallari(entity);
        }

        // ---------- Ortak işlemler ----------

        public virtual IslemSonucu<List<T>> Listele()
        {
            return CalistirVeri(() => IslemSonucu<List<T>>.Basari(Repository.Listele(), ""));
        }

        public virtual IslemSonucu<T> Getir(int id)
        {
            return CalistirVeri(() =>
            {
                T entity = Repository.GetirId(id);
                return entity == null
                    ? IslemSonucu<T>.Hata(KayitAdi + " bulunamadı.")
                    : IslemSonucu<T>.Basari(entity, "");
            });
        }

        public IslemSonucu Ekle(T entity)
        {
            if (entity == null) return IslemSonucu.Hata("Kaydedilecek bilgi boş.");

            return Calistir(() =>
            {
                string hata = EklemeKurallari(entity);
                if (hata != null) return IslemSonucu.Hata(hata);

                Repository.Ekle(entity);
                return IslemSonucu.Basari(KayitAdi + " eklendi.");
            });
        }

        public IslemSonucu Guncelle(T entity)
        {
            if (entity == null) return IslemSonucu.Hata("Güncellenecek bilgi boş.");

            return Calistir(() =>
            {
                string hata = GuncellemeKurallari(entity);
                if (hata != null) return IslemSonucu.Hata(hata);

                Repository.Guncelle(entity);
                return IslemSonucu.Basari(KayitAdi + " güncellendi.");
            });
        }

        public IslemSonucu Sil(int id)
        {
            return Calistir(() =>
            {
                T entity = Repository.GetirId(id);
                if (entity == null) return IslemSonucu.Hata(KayitAdi + " bulunamadı.");

                string hata = SilmeKurallari(entity);
                if (hata != null) return IslemSonucu.Hata(hata);

                SilmeHazirligi(entity);
                Repository.Sil(entity);
                return IslemSonucu.Basari(KayitAdi + " silindi. (Gerekirse silinenler listesinden geri alınabilir.)");
            });
        }

        /// <summary>Silinmiş (pasif) kaydı tekrar aktif yapar.</summary>
        public IslemSonucu GeriYukle(int id)
        {
            return Calistir(() =>
            {
                T entity = Repository.SilinmisGetir(id);
                if (entity == null) return IslemSonucu.Hata("Geri alınacak silinmiş " + KayitAdi.ToLower() + " bulunamadı.");

                string hata = GeriYuklemeKurallari(entity);
                if (hata != null) return IslemSonucu.Hata(hata);

                entity.AktifMi = true;
                Repository.Guncelle(entity);
                return IslemSonucu.Basari(KayitAdi + " geri alındı.");
            });
        }

        // ---------- Hata yönetimi ----------

        /// <summary>
        /// İşlemi çalıştırır; beklenen hataları kullanıcıya anlaşılır mesaja çevirir.
        /// Böylece veritabanı veya doğrulama hatası uygulamayı çökertmez.
        /// </summary>
        protected IslemSonucu Calistir(Func<IslemSonucu> islem)
        {
            string hata;
            IslemSonucu sonuc = Dene(islem, out hata);
            return hata == null ? sonuc : IslemSonucu.Hata(hata);
        }

        /// <summary>Veri döndüren işlemler için <see cref="Calistir"/>'ın generic hali.</summary>
        protected IslemSonucu<TVeri> CalistirVeri<TVeri>(Func<IslemSonucu<TVeri>> islem)
        {
            string hata;
            IslemSonucu<TVeri> sonuc = Dene(islem, out hata);
            return hata == null ? sonuc : IslemSonucu<TVeri>.Hata(hata);
        }

        /// <summary>İşlemi try/catch içinde çalıştırır; hata olursa mesajını döndürür.</summary>
        private static TSonuc Dene<TSonuc>(Func<TSonuc> islem, out string hataMesaji) where TSonuc : class
        {
            hataMesaji = null;
            try
            {
                return islem();
            }
            catch (ArgumentException ex)
            {
                // Varlık sınıflarındaki doğrulamalar (ör. geçersiz telefon) buraya düşer.
                // .NET'in mesaja eklediği " (Parameter 'Telefon')" kısmı kullanıcıya gösterilmez.
                hataMesaji = ex.Message;
                int ekKonumu = hataMesaji.IndexOf(" (Parameter '", StringComparison.Ordinal);
                if (ekKonumu >= 0)
                {
                    hataMesaji = hataMesaji.Substring(0, ekKonumu);
                }
            }
            catch (InvalidOperationException ex)
            {
                hataMesaji = ex.Message;
            }
            catch (DbUpdateException ex)
            {
                hataMesaji = "Kayıt veritabanına yazılamadı: " + (ex.InnerException?.Message ?? ex.Message);
            }
            return null;
        }
    }
}
