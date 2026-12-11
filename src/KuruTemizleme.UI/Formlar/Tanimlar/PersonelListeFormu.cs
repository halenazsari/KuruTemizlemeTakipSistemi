using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Temel;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Tanimlar;

public class PersonelListeFormu : ListeFormu<Personel>
{
    public PersonelListeFormu() : base("Personel")
    {
    }

    protected override string DosyaOneki => "Personel";

    protected override void SutunlariOlustur()
    {
        GridYardimcisi.Sutun(Gorunum, nameof(Personel.Ad), "Ad");
        GridYardimcisi.Sutun(Gorunum, nameof(Personel.Soyad), "Soyad");
        GridYardimcisi.Sutun(Gorunum, nameof(Personel.Telefon), "Telefon");
        GridYardimcisi.Sutun(Gorunum, nameof(Personel.Gorev), "Görev");
        GridYardimcisi.Sutun(Gorunum, nameof(Personel.Aktif), "Aktif");
    }

    protected override List<Personel> VerileriGetir() => Servisler.Personel.GetirTumu();

    protected override bool YeniKayitAc()
    {
        using var form = new PersonelDuzenleFormu(new Personel());
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool DuzenlemeAc(Personel kayit)
    {
        using var form = new PersonelDuzenleFormu(kayit);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(Personel kayit) => Servisler.Personel.Sil(kayit.Id);
}
