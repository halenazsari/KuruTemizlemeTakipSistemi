using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess;

/// <summary>
/// Entity Framework Core veritabanı bağlamı. Tabloları (DbSet) ve ilişkileri tanımlar.
/// </summary>
public class KuruTemizlemeDbContext : DbContext
{
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<HizmetTuru> HizmetTurleri => Set<HizmetTuru>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();

    public KuruTemizlemeDbContext(DbContextOptions<KuruTemizlemeDbContext> options) : base(options)
    {
    }

    /// <summary>Verilen bağlantı dizesiyle SQLite kullanan bir bağlam oluşturur.</summary>
    public static KuruTemizlemeDbContext SqliteIcinOlustur(string connectionString)
    {
        var options = new DbContextOptionsBuilder<KuruTemizlemeDbContext>()
            .UseSqlite(connectionString)
            .Options;
        return new KuruTemizlemeDbContext(options);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration<T> sınıflarını uygular
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KuruTemizlemeDbContext).Assembly);
    }
}
