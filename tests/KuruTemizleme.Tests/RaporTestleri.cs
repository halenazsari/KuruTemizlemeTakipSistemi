using KuruTemizleme.Business.Raporlar;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

public class RaporTestleri
{
    [Fact]
    public void Pano_ozeti_ve_tahsilat_dogru_hesaplanir()
    {
        using var db = new TestVeritabani();
        var musteri = db.MusteriEkle();
        var hizmet = db.HizmetEkle(fiyat: 200m);
        var servis = new SiparisServisi(db.Fabrika);

        Siparis Olustur(DateTime tahmini)
        {
            var s = new Siparis { MusteriId = musteri.Id, TeslimAlmaTarihi = DateTime.Today.AddDays(-5), TahminiTeslimTarihi = tahmini };
            s.Kalemler.Add(new SiparisKalemi { HizmetTuruId = hizmet.Id, UrunAdi = "Ceket", Adet = 1, BirimFiyat = 200m });
            return servis.Kaydet(s);
        }

        var gecikmis = Olustur(DateTime.Today.AddDays(-1));
        var zamaninda = Olustur(DateTime.Today.AddDays(1));
        servis.OdemeAl(zamaninda.Id, 50m, OdemeTuru.Nakit);

        var rapor = new RaporServisi(db.Fabrika);
        PanoOzeti ozet = rapor.PanoOzetiGetir();

        Assert.Equal(2, ozet.AktifSiparis);
        Assert.Equal(1, ozet.Geciken);
        Assert.Equal(50m, ozet.BugunTahsilat);
        Assert.Equal(350m, ozet.ToplamAlacak);
        Assert.Equal(gecikmis.Id, Assert.Single(rapor.GecikenSiparisler()).Id);

        var gunluk = rapor.GunlukTahsilatlar(7);
        Assert.Equal(7, gunluk.Count);
        Assert.Equal(50m, gunluk[^1].Tutar);

        var hizmetler = rapor.HizmetPerformansi();
        Assert.Equal(400m, Assert.Single(hizmetler).Tutar);

        Assert.Equal(5, rapor.DurumDagilimiGetir().Count);
        Assert.Contains("Geciken siparişler", rapor.IsletmeOzetiMetni());
    }

    [Fact]
    public void Ornek_veri_tutarli_yuklenir()
    {
        using var db = new TestVeritabani();
        // Boş veritabanına örnek veri ekle
        using (KuruTemizlemeDbContext ctx = db.Fabrika.BaglamOlustur())
            VeritabaniBaslatici.Baslat(ctx, ornekVeriEkle: true);

        var siparisler = new SiparisServisi(db.Fabrika).Listele();
        Assert.True(siparisler.Count >= 20);
        // Teslim edilenlerin hepsi ödenmiş olmalı (iş kuralıyla tutarlı örnek veri)
        Assert.All(siparisler.Where(s => s.Durum == SiparisDurumu.TeslimEdildi), s => Assert.True(s.OdendiMi));
        Assert.All(siparisler, s => Assert.True(s.OdenenTutar <= s.ToplamTutar));

        var musteriRaporu = new RaporServisi(db.Fabrika).MusteriRaporu();
        Assert.NotEmpty(musteriRaporu);
    }
}
