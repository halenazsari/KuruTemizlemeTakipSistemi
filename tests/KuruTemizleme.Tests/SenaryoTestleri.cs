using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.Raporlar;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

/// <summary>
/// Uçtan uca senaryolar: bir siparişin dükkâna gelişinden teslimine kadar
/// geçtiği tüm adımlar ve bunların raporlara yansıması.
/// </summary>
public class SenaryoTestleri : IDisposable
{
    private readonly TestVeritabani _db = new();
    private readonly SiparisServisi _siparis;
    private readonly RaporServisi _rapor;

    public SenaryoTestleri()
    {
        _siparis = new SiparisServisi(_db.Fabrika);
        _rapor = new RaporServisi(_db.Fabrika);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Siparis_alinir_temizlenir_odenir_ve_teslim_edilir()
    {
        Musteri musteri = _db.MusteriEkle("Elif", "05551234567");
        HizmetTuru kuru = _db.HizmetEkle("Ceket Kuru Temizleme", 250m, gun: 3);
        HizmetTuru utu = _db.HizmetEkle("Gömlek Ütü", 50m, gun: 1);

        // 1) Sipariş alınır: 12 parça olduğu için toptan indirimi önerilir
        var yeni = new Siparis { MusteriId = musteri.Id, Musteri = musteri };
        yeni.Kalemler.Add(new SiparisKalemi { HizmetTuruId = kuru.Id, HizmetTuru = kuru, UrunAdi = "Ceket", Adet = 2, BirimFiyat = 250m });
        yeni.Kalemler.Add(new SiparisKalemi { HizmetTuruId = utu.Id, HizmetTuru = utu, UrunAdi = "Gömlek", Adet = 10, BirimFiyat = 50m });
        yeni.TahminiTeslimTarihi = SiparisServisi.TahminiTeslimHesapla(DateTime.Today, new[] { kuru, utu });
        Assert.Equal(DateTime.Today.AddDays(3), yeni.TahminiTeslimTarihi.Date);

        var indirim = _siparis.IndirimOner(yeni);
        Assert.True(indirim.Tutar > 0);
        yeni.IndirimTutari = indirim.Tutar;
        yeni.IndirimAciklamasi = indirim.Aciklama;

        Siparis kayitli = _siparis.Kaydet(yeni);
        Assert.Equal(950m, _siparis.GetirDetayli(kayitli.Id)!.ToplamTutar);   // 1000 - %5

        // 2) Kapora alınır
        _siparis.OdemeAl(kayitli.Id, 200m, OdemeTuru.Nakit, "Kapora");
        Assert.Equal(750m, _rapor.PanoOzetiGetir().ToplamAlacak);

        // 3) Temizlenir ve hazır olur
        _siparis.DurumDegistir(kayitli.Id, SiparisDurumu.Temizleniyor);
        _siparis.DurumDegistir(kayitli.Id, SiparisDurumu.Hazir);
        Assert.Equal(1, _rapor.PanoOzetiGetir().TeslimeHazir);

        // 4) Borç kapanmadan teslim edilemez, kalan ödenince teslim edilir
        Assert.Throws<IsKuraliException>(() => _siparis.DurumDegistir(kayitli.Id, SiparisDurumu.TeslimEdildi));
        _siparis.OdemeAl(kayitli.Id, 750m, OdemeTuru.KrediKarti);
        _siparis.DurumDegistir(kayitli.Id, SiparisDurumu.TeslimEdildi);

        Siparis son = _siparis.GetirDetayli(kayitli.Id)!;
        Assert.Equal(SiparisDurumu.TeslimEdildi, son.Durum);
        Assert.NotNull(son.TeslimTarihi);
        Assert.True(son.OdendiMi);

        // 5) Raporlar güncel
        PanoOzeti ozet = _rapor.PanoOzetiGetir();
        Assert.Equal(0, ozet.AktifSiparis);
        Assert.Equal(950m, ozet.BugunTahsilat);
        Assert.Equal(0m, ozet.ToplamAlacak);

        MusteriRaporSatiri satir = Assert.Single(_rapor.MusteriRaporu());
        Assert.Equal(950m, satir.ToplamHarcama);
        Assert.Equal(0m, satir.Borc);

        // 6) Teslim edilen sipariş artık değiştirilemez
        Assert.Throws<IsKuraliException>(() => _siparis.OdemeSil(son.Odemeler.First().Id));
        Assert.Throws<IsKuraliException>(() => _siparis.Sil(son.Id));
    }

    [Fact]
    public void Odeme_iade_edilince_siparis_iptal_edilebilir_ve_raporlardan_cikar()
    {
        Musteri musteri = _db.MusteriEkle();
        HizmetTuru hizmet = _db.HizmetEkle("Mont Yıkama", 180m);
        var s = new Siparis { MusteriId = musteri.Id };
        s.Kalemler.Add(new SiparisKalemi { HizmetTuruId = hizmet.Id, UrunAdi = "Mont", Adet = 1, BirimFiyat = 180m });
        Siparis kayitli = _siparis.Kaydet(s);
        Odeme kapora = _siparis.OdemeAl(kayitli.Id, 100m, OdemeTuru.Nakit);

        Assert.Throws<IsKuraliException>(() => _siparis.DurumDegistir(kayitli.Id, SiparisDurumu.Iptal));

        _siparis.OdemeSil(kapora.Id);                       // iade
        _siparis.DurumDegistir(kayitli.Id, SiparisDurumu.Iptal);

        Assert.Throws<IsKuraliException>(() => _siparis.OdemeAl(kayitli.Id, 10m, OdemeTuru.Nakit));
        Assert.Throws<IsKuraliException>(() => _siparis.DurumDegistir(kayitli.Id, SiparisDurumu.Temizleniyor));

        PanoOzeti ozet = _rapor.PanoOzetiGetir();
        Assert.Equal(0, ozet.AktifSiparis);
        Assert.Equal(0m, ozet.ToplamAlacak);
        Assert.Empty(_rapor.HizmetPerformansi());
        Assert.Empty(_rapor.MusteriRaporu());
        Assert.Equal(1, _rapor.DurumDagilimiGetir().Single(d => d.Durum == SiparisDurumu.Iptal).SiparisSayisi);
    }

    [Fact]
    public void Hazir_siparis_tekrar_temizlige_gonderilebilir()
    {
        var s = new Siparis { MusteriId = _db.MusteriEkle().Id };
        s.Kalemler.Add(new SiparisKalemi { HizmetTuruId = _db.HizmetEkle().Id, UrunAdi = "Elbise", Adet = 1, BirimFiyat = 100m });
        int id = _siparis.Kaydet(s).Id;

        _siparis.DurumDegistir(id, SiparisDurumu.Temizleniyor);
        _siparis.DurumDegistir(id, SiparisDurumu.Hazir);
        _siparis.DurumDegistir(id, SiparisDurumu.Temizleniyor);   // leke çıkmadıysa geri gönderilir

        Assert.Equal(SiparisDurumu.Temizleniyor, _siparis.GetirDetayli(id)!.Durum);
    }

    [Fact]
    public void Tarih_ve_durum_filtresi_dogru_calisir()
    {
        int musteriId = _db.MusteriEkle().Id;
        int hizmetId = _db.HizmetEkle().Id;
        Siparis Olustur(DateTime tarih)
        {
            var s = new Siparis { MusteriId = musteriId, TeslimAlmaTarihi = tarih, TahminiTeslimTarihi = tarih.AddDays(2) };
            s.Kalemler.Add(new SiparisKalemi { HizmetTuruId = hizmetId, UrunAdi = "Gömlek", Adet = 1, BirimFiyat = 100m });
            return _siparis.Kaydet(s);
        }

        Olustur(DateTime.Today.AddDays(-20));
        Siparis yakin = Olustur(DateTime.Today.AddDays(-2));
        _siparis.DurumDegistir(yakin.Id, SiparisDurumu.Temizleniyor);

        Assert.Equal(2, _siparis.Listele().Count);
        Assert.Single(_siparis.Listele(baslangic: DateTime.Today.AddDays(-7)));
        Assert.Equal(yakin.Id, Assert.Single(_siparis.Listele(durum: SiparisDurumu.Temizleniyor)).Id);
        Assert.Single(_rapor.GecikenSiparisler());   // 20 gün önceki sipariş gecikmiş
    }
}
