using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler;

public class HizmetTuruServisi : ServisBase<HizmetTuru>
{
    public HizmetTuruServisi(IUnitOfWorkFactory fabrika) : base(fabrika)
    {
    }

    public override List<HizmetTuru> GetirTumu() =>
        base.GetirTumu().OrderBy(h => h.Kategori).ThenBy(h => h.Ad).ToList();

    public List<HizmetTuru> GetirAktifler() => GetirTumu().Where(h => h.Aktif).ToList();

    protected override void Dogrula(HizmetTuru kayit, DogrulamaSonucu sonuc, IUnitOfWork uow)
    {
        sonuc.Zorunlu(kayit.Ad, "Hizmet adı", 100)
             .Kontrol(kayit.BirimFiyat > 0, "Birim fiyat sıfırdan büyük olmalıdır.")
             .Kontrol(kayit.BirimFiyat <= 100_000, "Birim fiyat 100.000 ₺'yi geçemez.")
             .Kontrol(kayit.TahminiSureGun is >= 0 and <= 30, "Tahmini süre 0-30 gün arasında olmalıdır.");

        string ad = (kayit.Ad ?? "").Trim();
        if (ad.Length > 0 && uow.HizmetTurleri.VarMi(h => h.Ad == ad && h.Id != kayit.Id))
            sonuc.Ekle("Bu adla kayıtlı başka bir hizmet var.");
    }

    protected override void SilmeOncesiKontrol(HizmetTuru kayit, IUnitOfWork uow)
    {
        if (uow.SiparisKalemleri.VarMi(k => k.HizmetTuruId == kayit.Id))
            throw new IsKuraliException(
                "Bu hizmet siparişlerde kullanıldığı için silinemez. Silmek yerine 'Aktif' işaretini kaldırın.");
    }
}
