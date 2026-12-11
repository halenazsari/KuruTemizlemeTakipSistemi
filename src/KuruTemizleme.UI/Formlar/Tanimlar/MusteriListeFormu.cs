using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Temel;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Tanimlar;

public class MusteriListeFormu : ListeFormu<Musteri>
{
    public MusteriListeFormu() : base("Müşteriler")
    {
    }

    protected override string DosyaOneki => "Musteriler";

    protected override void SutunlariOlustur()
    {
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Ad), "Ad");
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Soyad), "Soyad");
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Telefon), "Telefon");
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Eposta), "E-posta");
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Adres), "Adres");
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Notlar), "Notlar");
        GridYardimcisi.TarihSutunu(Gorunum, nameof(Musteri.OlusturmaTarihi), "Kayıt Tarihi");
    }

    protected override List<Musteri> VerileriGetir() => Servisler.Musteri.GetirTumu();

    protected override bool YeniKayitAc()
    {
        using var form = new MusteriDuzenleFormu(new Musteri());
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool DuzenlemeAc(Musteri kayit)
    {
        using var form = new MusteriDuzenleFormu(kayit);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(Musteri kayit) => Servisler.Musteri.Sil(kayit.Id);

    protected override string SilmeOnayMetni(Musteri kayit) =>
        $"{kayit.AdSoyad} adlı müşteri silinsin mi?";
}
