using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

public class DogrulamaTestleri
{
    [Fact]
    public void Kisi_telefonu_sadece_rakamlari_saklar_ad_kirpilir()
    {
        var m = new Musteri { Ad = "  Ali ", Soyad = "Veli", Telefon = "0 (532) 123-45 67" };
        Assert.Equal("Ali", m.Ad);
        Assert.Equal("05321234567", m.Telefon);
        Assert.Equal("Ali Veli (05321234567)", m.GorunenAd);
    }

    [Theory]
    [InlineData("05321234567", true)]
    [InlineData("5321234567", false)]
    [InlineData("053212345", false)]
    [InlineData("", false)]
    public void Telefon_kurali(string telefon, bool gecerli)
    {
        var s = new DogrulamaSonucu().Telefon(telefon);
        Assert.Equal(gecerli, s.GecerliMi);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("a@b.com", true)]
    [InlineData("ab.com", false)]
    [InlineData("a@b", false)]
    public void Eposta_kurali(string? eposta, bool gecerli) =>
        Assert.Equal(gecerli, new DogrulamaSonucu().Eposta(eposta).GecerliMi);

    [Fact]
    public void Musteri_eksik_bilgiyle_kaydedilemez_ve_tum_hatalar_doner()
    {
        using var db = new TestVeritabani();
        var servis = new MusteriServisi(db.Fabrika);

        var ex = Assert.Throws<DogrulamaException>(() =>
            servis.Kaydet(new Musteri { Ad = "", Soyad = "", Telefon = "123", Eposta = "yanlis" }));

        Assert.Equal(4, ex.Hatalar.Count);
    }

    [Fact]
    public void Ayni_telefonla_ikinci_musteri_eklenemez()
    {
        using var db = new TestVeritabani();
        var servis = new MusteriServisi(db.Fabrika);
        servis.Kaydet(new Musteri { Ad = "A", Soyad = "B", Telefon = "05551112233" });

        var ex = Assert.Throws<DogrulamaException>(() =>
            servis.Kaydet(new Musteri { Ad = "C", Soyad = "D", Telefon = "0555 111 22 33" }));
        Assert.Contains(ex.Hatalar, h => h.Contains("telefon"));
    }

    [Fact]
    public void Musteri_guncellenebilir_ve_arama_calisir()
    {
        using var db = new TestVeritabani();
        var servis = new MusteriServisi(db.Fabrika);
        var m = servis.Kaydet(new Musteri { Ad = "Zehra", Soyad = "Ak", Telefon = "05551112233" });

        m.Adres = "Yeni adres";
        servis.Kaydet(m);   // kendi telefonu "tekrar" sayılmamalı

        Assert.Equal("Yeni adres", servis.GetirId(m.Id)!.Adres);
        Assert.Single(servis.Ara("zehra"));
        Assert.Single(servis.Ara("1112"));
        Assert.Empty(servis.Ara("yok"));
    }

    [Fact]
    public void Hizmet_fiyati_sifir_olamaz_ve_ad_tekrar_edemez()
    {
        using var db = new TestVeritabani();
        var servis = new HizmetTuruServisi(db.Fabrika);
        servis.Kaydet(new HizmetTuru { Ad = "Ütü", BirimFiyat = 50 });

        var ex = Assert.Throws<DogrulamaException>(() =>
            servis.Kaydet(new HizmetTuru { Ad = "Ütü", BirimFiyat = 0 }));
        Assert.Equal(2, ex.Hatalar.Count);
    }
}
