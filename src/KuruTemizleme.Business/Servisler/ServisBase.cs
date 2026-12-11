using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler;

/// <summary>
/// Tüm iş servislerinin ortak atası (generic + abstract).
/// Listeleme, kaydetme ve silme akışı burada bir kez yazılır;
/// her servis yalnızca kendi doğrulama kurallarını (Dogrula) tanımlar.
/// Bu yapı "Template Method" tasarım desenidir.
/// </summary>
public abstract class ServisBase<T> where T : BaseEntity
{
    protected IUnitOfWorkFactory Fabrika { get; }

    protected ServisBase(IUnitOfWorkFactory fabrika)
    {
        Fabrika = fabrika ?? throw new ArgumentNullException(nameof(fabrika));
    }

    /// <summary>Kayda özgü kurallar. Hatalar <paramref name="sonuc"/> içine eklenir.</summary>
    protected abstract void Dogrula(T kayit, DogrulamaSonucu sonuc, IUnitOfWork uow);

    /// <summary>Silmeden önce iş kuralı kontrolü (ör. siparişi olan müşteri silinemez).</summary>
    protected virtual void SilmeOncesiKontrol(T kayit, IUnitOfWork uow)
    {
    }

    public virtual List<T> GetirTumu()
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        return uow.Repository<T>().GetirTumu();
    }

    public virtual T? GetirId(int id)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        return uow.Repository<T>().GetirId(id);
    }

    /// <summary>Yeni kayıtsa ekler, değilse günceller.</summary>
    public virtual T Kaydet(T kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        using IUnitOfWork uow = Fabrika.Olustur();

        var sonuc = new DogrulamaSonucu();
        Dogrula(kayit, sonuc, uow);
        sonuc.HataVarsaFirlat();

        if (kayit.YeniKayitMi)
            uow.Repository<T>().Ekle(kayit);
        else
            uow.Repository<T>().Guncelle(kayit);

        uow.Kaydet();
        return kayit;
    }

    public virtual void Sil(int id)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        T kayit = uow.Repository<T>().GetirId(id)
                  ?? throw new IsKuraliException("Silinmek istenen kayıt bulunamadı.");

        SilmeOncesiKontrol(kayit, uow);
        uow.Repository<T>().Sil(kayit);
        uow.Kaydet();
    }
}
