using KuruTemizleme.Business.Indirim;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

public class IndirimTestleri
{
    private static Siparis Siparis(int adet, decimal birimFiyat)
    {
        var s = new Siparis();
        s.Kalemler.Add(new SiparisKalemi { Adet = adet, BirimFiyat = birimFiyat });
        return s;
    }

    [Fact]
    public void Kosul_saglanmazsa_indirim_yok()
    {
        var sonuc = FiyatHesaplamaServisi.Varsayilan().EnIyiIndirim(new IndirimBaglami(Siparis(2, 100), 1));
        Assert.Same(IndirimSonucu.Yok, sonuc);
    }

    [Fact]
    public void Sadik_musteriye_yuzde_10()
    {
        var sonuc = FiyatHesaplamaServisi.Varsayilan().EnIyiIndirim(new IndirimBaglami(Siparis(2, 100), 5));
        Assert.Equal("Sadakat İndirimi", sonuc.KuralAdi);
        Assert.Equal(20m, sonuc.Tutar);
    }

    [Fact]
    public void Toptan_siparise_yuzde_5()
    {
        var sonuc = FiyatHesaplamaServisi.Varsayilan().EnIyiIndirim(new IndirimBaglami(Siparis(10, 100), 0));
        Assert.Equal("Toptan İndirim", sonuc.KuralAdi);
        Assert.Equal(50m, sonuc.Tutar);
    }

    [Fact]
    public void Iki_kural_uyarsa_en_avantajlisi_secilir_toplanmaz()
    {
        var sonuc = FiyatHesaplamaServisi.Varsayilan().EnIyiIndirim(new IndirimBaglami(Siparis(10, 100), 7));
        Assert.Equal(100m, sonuc.Tutar);     // %10 > %5, ikisi birden uygulanmaz
    }

    [Fact]
    public void Yeni_kural_eklemek_icin_sadece_sinif_yazmak_yeterli()
    {
        var hesap = new FiyatHesaplamaServisi(new IIndirimKurali[] { new SabitTestIndirimi() });
        Assert.Equal(25m, hesap.EnIyiIndirim(new IndirimBaglami(Siparis(1, 100), 0)).Tutar);
    }

    [Fact]
    public void Gecersiz_yuzde_reddedilir() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SadakatIndirimi(5, 150));

    [Fact]
    public void Servis_musterinin_onceki_siparislerini_sayar()
    {
        using var db = new TestVeritabani();
        var musteri = db.MusteriEkle();
        var hizmet = db.HizmetEkle(fiyat: 100m);
        var servis = new SiparisServisi(db.Fabrika);

        Siparis Olustur()
        {
            var s = new Siparis { MusteriId = musteri.Id };
            s.Kalemler.Add(new SiparisKalemi { HizmetTuruId = hizmet.Id, UrunAdi = "Gömlek", Adet = 1, BirimFiyat = 100m });
            return s;
        }

        for (int i = 0; i < 5; i++)
            servis.Kaydet(Olustur());

        IndirimSonucu oneri = servis.IndirimOner(Olustur());
        Assert.Equal(10m, oneri.Tutar);
    }

    private sealed class SabitTestIndirimi : IIndirimKurali
    {
        public string Ad => "Test";
        public IndirimSonucu? Hesapla(IndirimBaglami baglam) => new(Ad, 25m, "test");
    }
}
