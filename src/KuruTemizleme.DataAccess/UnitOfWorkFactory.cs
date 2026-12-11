namespace KuruTemizleme.DataAccess;

/// <summary>
/// Her iş işlemi için yeni bir UnitOfWork üretir. Masaüstü uygulamasında bağlamın uzun süre
/// açık kalmaması için her işlem kendi kısa ömürlü bağlamını kullanır.
/// </summary>
public interface IUnitOfWorkFactory
{
    IUnitOfWork Olustur();
}

public class SqliteUnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly string _connectionString;

    public SqliteUnitOfWorkFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Bağlantı dizesi boş olamaz.", nameof(connectionString));
        _connectionString = connectionString;
    }

    public IUnitOfWork Olustur() => new UnitOfWork(KuruTemizlemeDbContext.SqliteIcinOlustur(_connectionString));

    /// <summary>Bağlam üretir (veritabanı oluşturma ve örnek veri için).</summary>
    public KuruTemizlemeDbContext BaglamOlustur() => KuruTemizlemeDbContext.SqliteIcinOlustur(_connectionString);
}
