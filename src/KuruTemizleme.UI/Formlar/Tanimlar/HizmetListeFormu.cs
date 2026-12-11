using DevExpress.Data;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Temel;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Tanimlar;

public class HizmetListeFormu : ListeFormu<HizmetTuru>
{
    public HizmetListeFormu() : base("Hizmetler ve Fiyat Listesi")
    {
    }

    protected override string DosyaOneki => "FiyatListesi";

    protected override void SutunlariOlustur()
    {
        var kategori = GridYardimcisi.Sutun(Gorunum, nameof(HizmetTuru.Kategori), "Kategori");
        GridYardimcisi.Sutun(Gorunum, nameof(HizmetTuru.Ad), "Hizmet");
        GridYardimcisi.ParaSutunu(Gorunum, nameof(HizmetTuru.BirimFiyat), "Birim Fiyat (₺)", toplam: false);
        GridYardimcisi.Sutun(Gorunum, nameof(HizmetTuru.TahminiSureGun), "Süre (gün)");
        GridYardimcisi.Sutun(Gorunum, nameof(HizmetTuru.Aktif), "Aktif");

        // Fiyat listesi kategoriye göre gruplu açılır
        kategori.GroupIndex = 0;
        Gorunum.GroupSummary.Add(SummaryItemType.Count, nameof(HizmetTuru.Ad), null, "({0} hizmet)");
        Gorunum.OptionsBehavior.AutoExpandAllGroups = true;
    }

    protected override List<HizmetTuru> VerileriGetir() => Servisler.HizmetTuru.GetirTumu();

    protected override bool YeniKayitAc()
    {
        using var form = new HizmetDuzenleFormu(new HizmetTuru());
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool DuzenlemeAc(HizmetTuru kayit)
    {
        using var form = new HizmetDuzenleFormu(kayit);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(HizmetTuru kayit) => Servisler.HizmetTuru.Sil(kayit.Id);
}
