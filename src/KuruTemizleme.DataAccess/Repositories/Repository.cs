using System.Linq.Expressions;
using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess.Repositories;

/// <summary>
/// IRepository&lt;T&gt; arayüzünün EF Core ile genel uygulaması.
/// Okuma işlemleri AsNoTracking ile yapılır; değişiklikler UnitOfWork.Kaydet() ile veritabanına yazılır.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly KuruTemizlemeDbContext Context;
    protected readonly DbSet<T> Set;

    public Repository(KuruTemizlemeDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public virtual List<T> GetirTumu() => Set.AsNoTracking().OrderBy(e => e.Id).ToList();

    public virtual T? GetirId(int id) => Set.Find(id);

    public virtual List<T> Bul(Expression<Func<T, bool>> kosul) =>
        Set.AsNoTracking().Where(kosul).ToList();

    public bool VarMi(Expression<Func<T, bool>> kosul) => Set.Any(kosul);

    public int Say(Expression<Func<T, bool>>? kosul = null) =>
        kosul is null ? Set.Count() : Set.Count(kosul);

    public virtual void Ekle(T entity) => Set.Add(entity);

    public virtual void Guncelle(T entity) => Set.Update(entity);

    public virtual void Sil(T entity) => Set.Remove(entity);
}
