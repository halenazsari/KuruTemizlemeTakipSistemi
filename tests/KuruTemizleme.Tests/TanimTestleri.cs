using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

/// <summary>Müşteri, personel ve hizmet tanımlarının ekleme / güncelleme / silme kuralları.</summary>
public class TanimTestleri : IDisposable
{
    private readonly TestVeritabani _db = new();

    public void Dispose() => _db.Dispose();

    private Siparis SiparisOlustur(int musteriId, int hizmetId, int? personelId = null)
    {
        var s = new Siparis { MusteriId = musteriId, PersonelId = personelId };
        s.Kalemler.Add(new SiparisKalemi { HizmetTuruId = hizmetId, UrunAdi = "Ceket", Adet = 1, BirimFiyat = 100m });
        return new SiparisServisi(_db.Fabrika).Kaydet(s);
    }

    [Fact]
    public void Siparisi_olmayan_musteri_silinebilir()
    {
        var servis = new MusteriServisi(_db.Fabrika);
        Musteri m = servis.Kaydet(new Musteri { Ad = "Ayşe", Soyad = "Kaya", Telefon = "0532 111 22 33" });

        servis.Sil(m.Id);

        Assert.Null(servis.GetirId(m.Id));
    }

    [Fact]
    public void Olmayan_kayit_silinmek_istenirse_anlasilir_hata_verir()
    {
        var ex = Assert.Throws<IsKuraliException>(() => new MusteriServisi(_db.Fabrika).Sil(9999));
        Assert.Contains("bulunamadı", ex.Message);
    }

    [Theory]
    [InlineData("ayşe")]          // büyük/küçük harf duyarsız ad araması
    [InlineData("KAYA")]
    [InlineData("111 22")]        // telefonun bir kısmı, boşluklu yazılsa da
    public void Musteri_ad_soyad_veya_telefonla_bulunur(string aranan)
    {
        var servis = new MusteriServisi(_db.Fabrika);
        servis.Kaydet(new Musteri { Ad = "Ayşe", Soyad = "Kaya", Telefon = "05321112233" });
        servis.Kaydet(new Musteri { Ad = "Mehmet", Soyad = "Demir", Telefon = "05449998877" });

        Musteri bulunan = Assert.Single(servis.Ara(aranan));
        Assert.Equal("Ayşe Kaya", bulunan.AdSoyad);
        Assert.Equal(2, servis.Ara("  ").Count);   // boş arama hepsini döner
    }

    [Fact]
    public void Gecersiz_eposta_ve_telefon_reddedilir()
    {
        var ex = Assert.Throws<DogrulamaException>(() => new MusteriServisi(_db.Fabrika)
            .Kaydet(new Musteri { Ad = "Ali", Soyad = "Can", Telefon = "12345", Eposta = "ali@" }));

        Assert.Contains(ex.Hatalar, h => h.Contains("Telefon"));
        Assert.Contains(ex.Hatalar, h => h.Contains("e-posta", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Personel_eklenir_guncellenir_ve_pasifler_aktif_listesinde_cikmaz()
    {
        var servis = new PersonelServisi(_db.Fabrika);
        Personel p = servis.Kaydet(new Personel { Ad = "Zeynep", Soyad = "Ak", Telefon = "05550001122", Gorev = PersonelGorevi.Utucu });
        servis.Kaydet(new Personel { Ad = "Burak", Soyad = "Er", Telefon = "05550001133" });

        p.Aktif = false;
        p.Gorev = PersonelGorevi.Yonetici;
        servis.Kaydet(p);

        Assert.Equal(PersonelGorevi.Yonetici, servis.GetirId(p.Id)!.Gorev);
        Assert.Equal("Burak", Assert.Single(servis.GetirAktifler()).Ad);
        Assert.Equal(2, servis.GetirTumu().Count);
    }

    [Fact]
    public void Gecersiz_gorevle_personel_kaydedilemez()
    {
        var ex = Assert.Throws<DogrulamaException>(() => new PersonelServisi(_db.Fabrika)
            .Kaydet(new Personel { Ad = "A", Soyad = "B", Telefon = "05550001122", Gorev = (PersonelGorevi)99 }));
        Assert.Contains(ex.Hatalar, h => h.Contains("görev"));
    }

    [Fact]
    public void Siparisi_olan_personel_silinemez_ama_siparissiz_personel_silinir()
    {
        var servis = new PersonelServisi(_db.Fabrika);
        Personel calisan = servis.Kaydet(new Personel { Ad = "Can", Soyad = "Öz", Telefon = "05550002211" });
        Personel yeni = servis.Kaydet(new Personel { Ad = "Ece", Soyad = "Su", Telefon = "05550002222" });
        SiparisOlustur(_db.MusteriEkle().Id, _db.HizmetEkle().Id, calisan.Id);

        Assert.Throws<IsKuraliException>(() => servis.Sil(calisan.Id));
        servis.Sil(yeni.Id);

        Assert.Equal("Can", Assert.Single(servis.GetirTumu()).Ad);
    }

    [Fact]
    public void Kullanilan_hizmet_silinemez_kullanilmayan_silinir()
    {
        var servis = new HizmetTuruServisi(_db.Fabrika);
        HizmetTuru kullanilan = _db.HizmetEkle("Takım Elbise", 300m);
        HizmetTuru bos = _db.HizmetEkle("Perde", 80m);
        SiparisOlustur(_db.MusteriEkle().Id, kullanilan.Id);

        var ex = Assert.Throws<IsKuraliException>(() => servis.Sil(kullanilan.Id));
        Assert.Contains("Aktif", ex.Message);
        servis.Sil(bos.Id);

        Assert.Equal("Takım Elbise", Assert.Single(servis.GetirTumu()).Ad);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(31)]
    public void Hizmet_suresi_0_30_gun_disinda_olamaz(int gun)
    {
        var ex = Assert.Throws<DogrulamaException>(() => new HizmetTuruServisi(_db.Fabrika)
            .Kaydet(new HizmetTuru { Ad = "Halı", BirimFiyat = 50m, TahminiSureGun = gun }));
        Assert.Contains(ex.Hatalar, h => h.Contains("süre"));
    }

    [Fact]
    public void Pasif_hizmet_aktif_listesinde_cikmaz()
    {
        var servis = new HizmetTuruServisi(_db.Fabrika);
        servis.Kaydet(new HizmetTuru { Ad = "Gömlek", BirimFiyat = 60m });
        servis.Kaydet(new HizmetTuru { Ad = "Eski Hizmet", BirimFiyat = 10m, Aktif = false });

        Assert.Equal("Gömlek", Assert.Single(servis.GetirAktifler()).Ad);
    }
}
