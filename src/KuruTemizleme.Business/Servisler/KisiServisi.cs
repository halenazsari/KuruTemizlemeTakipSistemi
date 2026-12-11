using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler;

/// <summary>
/// Müşteri ve personelin ortak doğrulama kuralları (ad, soyad, telefon).
/// Kisi varlık hiyerarşisinin servis tarafındaki karşılığıdır.
/// </summary>
public abstract class KisiServisi<T> : ServisBase<T> where T : Kisi
{
    protected KisiServisi(IUnitOfWorkFactory fabrika) : base(fabrika)
    {
    }

    protected override void Dogrula(T kayit, DogrulamaSonucu sonuc, IUnitOfWork uow)
    {
        sonuc.Zorunlu(kayit.Ad, "Ad", 50)
             .Zorunlu(kayit.Soyad, "Soyad", 50)
             .Telefon(kayit.Telefon);
    }

    /// <summary>Ad, soyad veya telefona göre arama (büyük/küçük harf duyarsız).</summary>
    public List<T> Ara(string? metin)
    {
        List<T> tumu = GetirTumu();
        if (string.IsNullOrWhiteSpace(metin))
            return tumu;

        string aranan = metin.Trim();
        string rakamlar = new(aranan.Where(char.IsDigit).ToArray());
        return tumu.Where(k =>
                k.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                (rakamlar.Length > 0 && k.Telefon.Contains(rakamlar)))
            .ToList();
    }
}
