using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.DataAccess.Context;
using VeterinerKlinigi.Entities.Abstract;

namespace VeterinerKlinigi.DataAccess.Concrete
{
    /// <summary>
    /// IRepository&lt;T&gt;'nin Entity Framework Core ile genel uygulaması.
    /// Özel repository'ler bu sınıftan türeyip sadece kendi sorgularını ekler.
    /// </summary>
    public class EfRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly KlinikDbContext Context;

        public EfRepository(KlinikDbContext context)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>Bu repository'nin çalıştığı tablo.</summary>
        protected DbSet<T> Tablo
        {
            get { return Context.Set<T>(); }
        }

        public virtual T GetirId(int id)
        {
            return Tablo.Find(id);
        }

        public virtual List<T> Listele(Expression<Func<T, bool>> filtre = null)
        {
            return filtre == null ? Tablo.ToList() : Tablo.Where(filtre).ToList();
        }

        public virtual T Bul(Expression<Func<T, bool>> filtre)
        {
            return Tablo.FirstOrDefault(filtre);
        }

        public bool VarMi(Expression<Func<T, bool>> filtre)
        {
            return Tablo.Any(filtre);
        }

        public int Say(Expression<Func<T, bool>> filtre = null)
        {
            return filtre == null ? Tablo.Count() : Tablo.Count(filtre);
        }

        public virtual void Ekle(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            Tablo.Add(entity);
            Context.SaveChanges();
        }

        public virtual void Guncelle(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            Tablo.Update(entity);
            Context.SaveChanges();
        }

        public virtual void Sil(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            entity.AktifMi = false;
            Tablo.Update(entity);
            Context.SaveChanges();
        }

        public T SilinmisGetir(int id)
        {
            // Soft delete filtresi (AktifMi) sadece bu sorgu için kapatılır.
            return Tablo.IgnoreQueryFilters().FirstOrDefault(x => x.Id == id && !x.AktifMi);
        }
    }
}
