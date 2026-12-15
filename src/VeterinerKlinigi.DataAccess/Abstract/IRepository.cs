using System.Linq.Expressions;
using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.DataAccess.Abstract
{
    /// <summary>
    /// Tüm tablolar için ortak veri erişim işlemleri (generic arayüz).
    /// T yalnızca BaseEntity'den türeyen bir varlık olabilir (generic kısıt).
    /// </summary>
    public interface IRepository<T> where T : BaseEntity
    {
        /// <summary>Id'ye göre kaydı getirir; yoksa null döner.</summary>
        T GetirId(int id);

        /// <summary>Kayıtları listeler; filtre verilirse sadece uyanları getirir.</summary>
        List<T> Listele(Expression<Func<T, bool>> filtre = null);

        /// <summary>Filtreye uyan ilk kaydı getirir; yoksa null döner.</summary>
        T Bul(Expression<Func<T, bool>> filtre);

        bool VarMi(Expression<Func<T, bool>> filtre);

        int Say(Expression<Func<T, bool>> filtre = null);

        void Ekle(T entity);

        void Guncelle(T entity);

        /// <summary>
        /// Kaydı pasife alır (soft delete). Fiziksel olarak silinmez; geçmiş
        /// muayene ve randevu kayıtları bozulmaz.
        /// </summary>
        void Sil(T entity);

        /// <summary>Silinmiş (pasif) kaydı getirir; yoksa veya silinmemişse null döner.</summary>
        T SilinmisGetir(int id);
    }
}
