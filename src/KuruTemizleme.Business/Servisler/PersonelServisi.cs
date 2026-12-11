using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler;

public class PersonelServisi : KisiServisi<Personel>
{
    public PersonelServisi(IUnitOfWorkFactory fabrika) : base(fabrika)
    {
    }

    public List<Personel> GetirAktifler() =>
        GetirTumu().Where(p => p.Aktif).OrderBy(p => p.Ad).ToList();

    protected override void Dogrula(Personel kayit, DogrulamaSonucu sonuc, IUnitOfWork uow)
    {
        base.Dogrula(kayit, sonuc, uow);
        sonuc.Kontrol(Enum.IsDefined(kayit.Gorev), "Geçerli bir görev seçin.");
    }

    protected override void SilmeOncesiKontrol(Personel kayit, IUnitOfWork uow)
    {
        if (uow.Siparisler.VarMi(s => s.PersonelId == kayit.Id))
            throw new IsKuraliException(
                "Bu personelin kayıtlı siparişleri var. Silmek yerine 'Aktif' işaretini kaldırın.");
    }
}
