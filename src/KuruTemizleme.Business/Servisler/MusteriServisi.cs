using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler;

public class MusteriServisi : KisiServisi<Musteri>
{
    public MusteriServisi(IUnitOfWorkFactory fabrika) : base(fabrika)
    {
    }

    public override List<Musteri> GetirTumu() =>
        base.GetirTumu().OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();

    protected override void Dogrula(Musteri kayit, DogrulamaSonucu sonuc, IUnitOfWork uow)
    {
        base.Dogrula(kayit, sonuc, uow);   // ortak kişi kuralları

        sonuc.Eposta(kayit.Eposta)
             .Uzunluk(kayit.Eposta, "E-posta", 100)
             .Uzunluk(kayit.Adres, "Adres", 250)
             .Uzunluk(kayit.Notlar, "Notlar", 500);

        if (!string.IsNullOrEmpty(kayit.Telefon) &&
            uow.Musteriler.VarMi(m => m.Telefon == kayit.Telefon && m.Id != kayit.Id))
        {
            sonuc.Ekle("Bu telefon numarasıyla kayıtlı başka bir müşteri var.");
        }
    }

    protected override void SilmeOncesiKontrol(Musteri kayit, IUnitOfWork uow)
    {
        int siparisSayisi = uow.Siparisler.Say(s => s.MusteriId == kayit.Id);
        if (siparisSayisi > 0)
            throw new IsKuraliException(
                $"{kayit.AdSoyad} adlı müşterinin {siparisSayisi} siparişi olduğu için silinemez.");
    }
}
