using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

/// <summary>
/// Her test için geçici bir SQLite dosyası oluşturur, test bitince siler.
/// Gerçek veritabanı motoru kullanıldığı için ilişki/benzersizlik kuralları da test edilir.
/// </summary>
public sealed class TestVeritabani : IDisposable
{
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), $"kt_test_{Guid.NewGuid():N}.db");

    public TestVeritabani()
    {
        Fabrika = new SqliteUnitOfWorkFactory($"Data Source={_dosya};Pooling=False");
        using KuruTemizlemeDbContext ctx = Fabrika.BaglamOlustur();
        VeritabaniBaslatici.Baslat(ctx, ornekVeriEkle: false);
    }

    public SqliteUnitOfWorkFactory Fabrika { get; }

    public Musteri MusteriEkle(string ad = "Test", string telefon = "05550000001")
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        var m = new Musteri { Ad = ad, Soyad = "Müşteri", Telefon = telefon };
        uow.Musteriler.Ekle(m);
        uow.Kaydet();
        return m;
    }

    public HizmetTuru HizmetEkle(string ad = "Gömlek Ütü", decimal fiyat = 100m, int gun = 2)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        var h = new HizmetTuru { Ad = ad, BirimFiyat = fiyat, TahminiSureGun = gun };
        uow.HizmetTurleri.Ekle(h);
        uow.Kaydet();
        return h;
    }

    public void Dispose()
    {
        try { File.Delete(_dosya); } catch (IOException) { /* test sonucu etkilenmesin */ }
    }
}
