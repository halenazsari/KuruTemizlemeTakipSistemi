using KuruTemizleme.DataAccess.Repositories;
using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess;

/// <summary>
/// Bir iş işlemi boyunca kullanılan repository'leri ve tek bir veritabanı bağlamını bir arada tutar.
/// Kaydet() çağrılana kadar yapılan değişiklikler veritabanına yazılmaz.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<Musteri> Musteriler { get; }
    IRepository<Personel> Personeller { get; }
    IRepository<HizmetTuru> HizmetTurleri { get; }
    ISiparisRepository Siparisler { get; }
    IRepository<SiparisKalemi> SiparisKalemleri { get; }
    IRepository<Odeme> Odemeler { get; }

    /// <summary>Değişiklikleri veritabanına yazar ve etkilenen kayıt sayısını döndürür.</summary>
    int Kaydet();

    /// <summary>Generic erişim: T türündeki varlığın repository'si.</summary>
    IRepository<T> Repository<T>() where T : BaseEntity;
}

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly KuruTemizlemeDbContext _context;
    private readonly Dictionary<Type, object> _repositoryler = new();

    public UnitOfWork(KuruTemizlemeDbContext context)
    {
        _context = context;
        Siparisler = new SiparisRepository(context);
        _repositoryler[typeof(Siparis)] = Siparisler;
    }

    public IRepository<Musteri> Musteriler => Repository<Musteri>();
    public IRepository<Personel> Personeller => Repository<Personel>();
    public IRepository<HizmetTuru> HizmetTurleri => Repository<HizmetTuru>();
    public ISiparisRepository Siparisler { get; }
    public IRepository<SiparisKalemi> SiparisKalemleri => Repository<SiparisKalemi>();
    public IRepository<Odeme> Odemeler => Repository<Odeme>();

    /// <summary>Repository'leri ilk istendiğinde oluşturur ve sözlükte saklar.</summary>
    public IRepository<T> Repository<T>() where T : BaseEntity
    {
        if (!_repositoryler.TryGetValue(typeof(T), out object? repo))
        {
            repo = new Repository<T>(_context);
            _repositoryler[typeof(T)] = repo;
        }
        return (IRepository<T>)repo;
    }

    public int Kaydet()
    {
        try
        {
            return _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            // Veritabanı hatasını üst katmanın anlayacağı bir hataya çevir
            throw new VeriErisimException(VeriErisimException.Acikla(ex), ex);
        }
    }

    public void Dispose() => _context.Dispose();
}
