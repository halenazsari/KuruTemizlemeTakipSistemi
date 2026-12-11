using System.Linq.Expressions;
using KuruTemizleme.Entities;

namespace KuruTemizleme.DataAccess.Repositories;

/// <summary>
/// Tüm varlıklar için ortak veri erişim işlemleri (generic arayüz).
/// T yalnızca BaseEntity'den türeyen sınıflar olabilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    List<T> GetirTumu();
    T? GetirId(int id);
    List<T> Bul(Expression<Func<T, bool>> kosul);
    bool VarMi(Expression<Func<T, bool>> kosul);
    int Say(Expression<Func<T, bool>>? kosul = null);

    void Ekle(T entity);
    void Guncelle(T entity);
    void Sil(T entity);
}
