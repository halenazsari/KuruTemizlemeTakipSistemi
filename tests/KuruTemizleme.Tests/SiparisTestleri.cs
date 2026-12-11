using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

public class SiparisTestleri : IDisposable
{
    private readonly TestVeritabani _db = new();
    private readonly SiparisServisi _servis;
    private readonly Musteri _musteri;
    private readonly HizmetTuru _hizmet;

    public SiparisTestleri()
    {
        _servis = new SiparisServisi(_db.Fabrika);
        _musteri = _db.MusteriEkle();
        _hizmet = _db.HizmetEkle(fiyat: 150m);
    }

    public void Dispose() => _db.Dispose();

    private Siparis YeniSiparis(int adet = 2, HizmetTuru? hizmet = null)
    {
        hizmet ??= _hizmet;
        var s = new Siparis
        {
            MusteriId = _musteri.Id,
            Musteri = _musteri,              // arayüzdeki gibi navigasyon dolu gelsin
            TeslimAlmaTarihi = DateTime.Now,
            TahminiTeslimTarihi = DateTime.Today.AddDays(2)
        };
        s.Kalemler.Add(new SiparisKalemi
        {
            HizmetTuruId = hizmet.Id, HizmetTuru = hizmet, UrunAdi = "Gömlek", Adet = adet, BirimFiyat = hizmet.BirimFiyat
        });
        return _servis.Kaydet(s);
    }

    [Fact]
    public void Yeni_siparise_gunluk_artan_numara_verilir()
    {
        Siparis a = YeniSiparis();
        Siparis b = YeniSiparis();

        string onek = $"KT-{DateTime.Now:yyyyMMdd}-";
        Assert.Equal(onek + "001", a.SiparisNo);
        Assert.Equal(onek + "002", b.SiparisNo);
        Assert.Equal(300m, _servis.GetirDetayli(a.Id)!.ToplamTutar);
    }

    [Fact]
    public void Kalemsiz_veya_musterisiz_siparis_kaydedilemez()
    {
        var ex = Assert.Throws<DogrulamaException>(() => _servis.Kaydet(new Siparis()));
        Assert.Contains(ex.Hatalar, h => h.Contains("Müşteri"));
        Assert.Contains(ex.Hatalar, h => h.Contains("en az bir ürün"));
    }

    [Fact]
    public void Guncellemede_kalemler_eklenir_degisir_silinir()
    {
        Siparis s = YeniSiparis();
        HizmetTuru ikinci = _db.HizmetEkle("Takım Elbise", 400m, 3);

        Siparis duzenlenecek = _servis.GetirDetayli(s.Id)!;
        duzenlenecek.Kalemler.First().Adet = 5;                       // değişen
        duzenlenecek.Kalemler.Add(new SiparisKalemi                   // yeni
        {
            HizmetTuruId = ikinci.Id, HizmetTuru = ikinci, UrunAdi = "Ceket", Adet = 1, BirimFiyat = 400m
        });
        _servis.Kaydet(duzenlenecek);

        Siparis sonuc = _servis.GetirDetayli(s.Id)!;
        Assert.Equal(2, sonuc.Kalemler.Count);
        Assert.Equal(5 * 150m + 400m, sonuc.ToplamTutar);

        // Birinci kalemi sil
        sonuc.Kalemler.Remove(sonuc.Kalemler.First(k => k.UrunAdi == "Gömlek"));
        _servis.Kaydet(sonuc);
        Assert.Single(_servis.GetirDetayli(s.Id)!.Kalemler);

        using var uow = _db.Fabrika.Olustur();
        Assert.Equal(1, uow.SiparisKalemleri.Say());                  // yetim kalem kalmadı
        Assert.Equal(2, uow.HizmetTurleri.Say());                     // hizmet kopyalanmadı
    }

    [Fact]
    public void Siparisin_musterisi_degistirilebilir()
    {
        Siparis s = YeniSiparis();
        Musteri baska = _db.MusteriEkle("Başka", "05550000002");

        Siparis d = _servis.GetirDetayli(s.Id)!;
        d.MusteriId = baska.Id;
        _servis.Kaydet(d);

        Assert.Equal("Başka Müşteri", _servis.GetirDetayli(s.Id)!.MusteriAdi);
    }

    [Fact]
    public void Durum_sirayla_ilerler_atlanamaz()
    {
        Siparis s = YeniSiparis();

        var ex = Assert.Throws<IsKuraliException>(() => _servis.DurumDegistir(s.Id, SiparisDurumu.Hazir));
        Assert.Contains("geçirilemez", ex.Message);

        _servis.DurumDegistir(s.Id, SiparisDurumu.Temizleniyor);
        _servis.DurumDegistir(s.Id, SiparisDurumu.Hazir);
        Assert.Equal(SiparisDurumu.Hazir, _servis.GetirDetayli(s.Id)!.Durum);
    }

    [Fact]
    public void Odemesi_tamamlanmayan_siparis_teslim_edilemez()
    {
        Siparis s = YeniSiparis();          // 300 TL
        _servis.DurumDegistir(s.Id, SiparisDurumu.Temizleniyor);
        _servis.DurumDegistir(s.Id, SiparisDurumu.Hazir);

        _servis.OdemeAl(s.Id, 100m, OdemeTuru.Nakit, "Kapora");
        Assert.Throws<IsKuraliException>(() => _servis.DurumDegistir(s.Id, SiparisDurumu.TeslimEdildi));

        _servis.OdemeAl(s.Id, 200m, OdemeTuru.KrediKarti);
        _servis.DurumDegistir(s.Id, SiparisDurumu.TeslimEdildi);

        Siparis sonuc = _servis.GetirDetayli(s.Id)!;
        Assert.True(sonuc.OdendiMi);
        Assert.NotNull(sonuc.TeslimTarihi);
        Assert.False(sonuc.AktifMi);
    }

    [Fact]
    public void Kalan_borctan_fazla_odeme_alinamaz()
    {
        Siparis s = YeniSiparis();
        var ex = Assert.Throws<IsKuraliException>(() => _servis.OdemeAl(s.Id, 301m, OdemeTuru.Nakit));
        Assert.Contains("kalan borçtan", ex.Message);
        Assert.Throws<DogrulamaException>(() => _servis.OdemeAl(s.Id, 0m, OdemeTuru.Nakit));
    }

    [Fact]
    public void Odeme_alinan_siparis_iptal_edilemez_ve_silinemez()
    {
        Siparis s = YeniSiparis();
        _servis.OdemeAl(s.Id, 50m, OdemeTuru.Nakit);
        Assert.Throws<IsKuraliException>(() => _servis.DurumDegistir(s.Id, SiparisDurumu.Iptal));
        Assert.Throws<IsKuraliException>(() => _servis.Sil(s.Id));
    }

    [Fact]
    public void Toplam_alinan_odemenin_altina_dusurulemez()
    {
        Siparis s = YeniSiparis();          // 300 TL
        _servis.OdemeAl(s.Id, 300m, OdemeTuru.Nakit);

        Siparis d = _servis.GetirDetayli(s.Id)!;
        d.Kalemler.First().Adet = 1;        // 150 TL olurdu
        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(d));
    }

    [Fact]
    public void Teslim_edilmis_siparis_duzenlenemez()
    {
        Siparis s = YeniSiparis();
        _servis.OdemeAl(s.Id, 300m, OdemeTuru.Havale);
        _servis.DurumDegistir(s.Id, SiparisDurumu.Temizleniyor);
        _servis.DurumDegistir(s.Id, SiparisDurumu.Hazir);
        _servis.DurumDegistir(s.Id, SiparisDurumu.TeslimEdildi);

        Siparis d = _servis.GetirDetayli(s.Id)!;
        d.Aciklama = "değişiklik";
        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(d));
    }

    [Fact]
    public void Siparisi_olan_musteri_silinemez()
    {
        YeniSiparis();
        var ex = Assert.Throws<IsKuraliException>(() => new MusteriServisi(_db.Fabrika).Sil(_musteri.Id));
        Assert.Contains("silinemez", ex.Message);
    }

    [Fact]
    public void Odemesiz_siparis_silinince_kalemleri_de_silinir()
    {
        Siparis s = YeniSiparis();
        _servis.Sil(s.Id);
        using var uow = _db.Fabrika.Olustur();
        Assert.Equal(0, uow.Siparisler.Say());
        Assert.Equal(0, uow.SiparisKalemleri.Say());
    }

    [Fact]
    public void Tahmini_teslim_en_uzun_hizmete_gore_hesaplanir()
    {
        var bugun = new DateTime(2026, 12, 1, 15, 0, 0);
        var hizmetler = new[] { new HizmetTuru { TahminiSureGun = 1 }, new HizmetTuru { TahminiSureGun = 4 } };
        Assert.Equal(new DateTime(2026, 12, 5), SiparisServisi.TahminiTeslimHesapla(bugun, hizmetler));
    }
}
