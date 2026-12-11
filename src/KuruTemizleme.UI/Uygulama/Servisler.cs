using KuruTemizleme.Business.Raporlar;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Business.YapayZeka;
using KuruTemizleme.DataAccess;

namespace KuruTemizleme.UI.Uygulama;

/// <summary>
/// Uygulamadaki tüm servislerin tek yerde oluşturulduğu "kompozisyon kökü".
/// Formlar servisleri buradan alır; veritabanı veya yapay zekâ sağlayıcısı
/// değişirse yalnızca bu sınıf değişir.
/// </summary>
public static class Servisler
{
    private static UygulamaAyarlari? _ayarlar;

    public static UygulamaAyarlari Ayarlar => _ayarlar ?? throw new InvalidOperationException("Servisler başlatılmadı.");
    public static SqliteUnitOfWorkFactory Fabrika { get; private set; } = null!;
    public static MusteriServisi Musteri { get; private set; } = null!;
    public static PersonelServisi Personel { get; private set; } = null!;
    public static HizmetTuruServisi HizmetTuru { get; private set; } = null!;
    public static SiparisServisi Siparis { get; private set; } = null!;
    public static RaporServisi Rapor { get; private set; } = null!;
    public static YapayZekaServisi YapayZeka { get; private set; } = null!;

    public static void Baslat(UygulamaAyarlari ayarlar)
    {
        _ayarlar = ayarlar;

        string? klasor = Path.GetDirectoryName(ayarlar.VeritabaniTamYolu);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        Fabrika = new SqliteUnitOfWorkFactory(ayarlar.BaglantiDizesi);
        using (KuruTemizlemeDbContext baglam = Fabrika.BaglamOlustur())
            VeritabaniBaslatici.Baslat(baglam, ayarlar.Veritabani.OrnekVeriYukle);

        Musteri = new MusteriServisi(Fabrika);
        Personel = new PersonelServisi(Fabrika);
        HizmetTuru = new HizmetTuruServisi(Fabrika);
        Siparis = new SiparisServisi(Fabrika);
        Rapor = new RaporServisi(Fabrika);
        YapayZeka = new YapayZekaServisi(new OllamaAsistani(ayarlar.YapayZeka), Rapor, ayarlar.IsletmeAdi);
    }
}
