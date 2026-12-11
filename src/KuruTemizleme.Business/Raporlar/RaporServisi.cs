using System.Globalization;
using System.Text;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Raporlar;

/// <summary>
/// Ana ekran ve rapor ekranı için özet bilgiler üretir.
/// Not: SQLite ondalık sayıları metin olarak sakladığı için toplama/sıralama
/// işlemleri veriler belleğe alındıktan sonra LINQ ile yapılır.
/// </summary>
public class RaporServisi
{
    private readonly IUnitOfWorkFactory _fabrika;

    public RaporServisi(IUnitOfWorkFactory fabrika)
    {
        _fabrika = fabrika;
    }

    private List<Siparis> Siparisler(DateTime? baslangic = null, DateTime? bitis = null)
    {
        using IUnitOfWork uow = _fabrika.Olustur();
        return uow.Siparisler.GetirDetayli(baslangic, bitis);
    }

    private List<Odeme> Odemeler()
    {
        using IUnitOfWork uow = _fabrika.Olustur();
        return uow.Odemeler.GetirTumu();
    }

    public PanoOzeti PanoOzetiGetir()
    {
        List<Siparis> siparisler = Siparisler();
        List<Odeme> odemeler = Odemeler();
        DateTime bugun = DateTime.Today;
        DateTime ayBasi = new(bugun.Year, bugun.Month, 1);

        int musteriSayisi;
        using (IUnitOfWork uow = _fabrika.Olustur())
            musteriSayisi = uow.Musteriler.Say();

        return new PanoOzeti
        {
            AktifSiparis = siparisler.Count(s => s.AktifMi),
            TeslimeHazir = siparisler.Count(s => s.Durum == SiparisDurumu.Hazir),
            Geciken = siparisler.Count(s => s.GecikmisMi),
            BugunAlinan = siparisler.Count(s => s.TeslimAlmaTarihi.Date == bugun),
            BugunTahsilat = odemeler.Where(o => o.OdemeTarihi.Date == bugun).Sum(o => o.Tutar),
            BuAyTahsilat = odemeler.Where(o => o.OdemeTarihi >= ayBasi).Sum(o => o.Tutar),
            ToplamAlacak = siparisler.Where(s => s.Durum != SiparisDurumu.Iptal).Sum(s => s.KalanTutar),
            MusteriSayisi = musteriSayisi
        };
    }

    /// <summary>Son <paramref name="gunSayisi"/> günün günlük tahsilatı (boş günler 0 ile).</summary>
    public List<GunlukTahsilat> GunlukTahsilatlar(int gunSayisi = 30)
    {
        DateTime ilkGun = DateTime.Today.AddDays(-(gunSayisi - 1));
        var gruplar = Odemeler()
            .Where(o => o.OdemeTarihi.Date >= ilkGun)
            .GroupBy(o => o.OdemeTarihi.Date)
            .ToDictionary(g => g.Key, g => (Tutar: g.Sum(o => o.Tutar), Sayi: g.Count()));

        return Enumerable.Range(0, gunSayisi)
            .Select(i => ilkGun.AddDays(i))
            .Select(gun => gruplar.TryGetValue(gun, out var d)
                ? new GunlukTahsilat(gun, d.Tutar, d.Sayi)
                : new GunlukTahsilat(gun, 0, 0))
            .ToList();
    }

    public List<HizmetRaporSatiri> HizmetPerformansi(DateTime? baslangic = null, DateTime? bitis = null)
    {
        return Siparisler(baslangic, bitis)
            .Where(s => s.Durum != SiparisDurumu.Iptal)
            .SelectMany(s => s.Kalemler)
            .GroupBy(k => new { k.HizmetTuruId, Ad = k.HizmetAdi, Kategori = k.HizmetTuru?.Kategori })
            .Select(g => new HizmetRaporSatiri(
                g.Key.Ad,
                g.Key.Kategori?.GorunenAd() ?? "",
                g.Sum(k => k.Adet),
                g.Sum(k => k.Tutar)))
            .OrderByDescending(r => r.Tutar)
            .ToList();
    }

    public List<DurumDagilimi> DurumDagilimiGetir()
    {
        var sayilar = Siparisler().GroupBy(s => s.Durum).ToDictionary(g => g.Key, g => g.Count());
        return EnumExtensions.TumDegerler<SiparisDurumu>()
            .Select(d => new DurumDagilimi(d.Key, d.Value, sayilar.GetValueOrDefault(d.Key)))
            .ToList();
    }

    public List<Siparis> GecikenSiparisler() =>
        Siparisler().Where(s => s.GecikmisMi).OrderBy(s => s.TahminiTeslimTarihi).ToList();

    public List<MusteriRaporSatiri> MusteriRaporu()
    {
        List<Siparis> siparisler = Siparisler().Where(s => s.Durum != SiparisDurumu.Iptal).ToList();
        return siparisler
            .GroupBy(s => s.MusteriId)
            .Select(g =>
            {
                Musteri? m = g.First().Musteri;
                return new MusteriRaporSatiri(
                    g.Key,
                    m?.AdSoyad ?? "",
                    m?.Telefon ?? "",
                    g.Count(),
                    g.Sum(s => s.ToplamTutar),
                    g.Sum(s => s.KalanTutar));
            })
            .OrderByDescending(r => r.ToplamHarcama)
            .ToList();
    }

    /// <summary>
    /// Yapay zekâ asistanına "bağlam" olarak verilecek kısa işletme özeti.
    /// Müşterilerin telefon/e-posta gibi kişisel bilgileri bilerek eklenmez.
    /// </summary>
    public string IsletmeOzetiMetni()
    {
        CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");
        PanoOzeti ozet = PanoOzetiGetir();
        var sb = new StringBuilder();

        sb.AppendLine(string.Create(tr, $"Tarih: {DateTime.Today:dd MMMM yyyy dddd}"));
        sb.AppendLine(string.Create(tr, $"Aktif sipariş: {ozet.AktifSiparis}, teslime hazır: {ozet.TeslimeHazir}, geciken: {ozet.Geciken}, bugün alınan: {ozet.BugunAlinan}"));
        sb.AppendLine(string.Create(tr, $"Bugünkü tahsilat: {ozet.BugunTahsilat:N2} TL, bu ayki tahsilat: {ozet.BuAyTahsilat:N2} TL, toplam alacak: {ozet.ToplamAlacak:N2} TL"));
        sb.AppendLine($"Kayıtlı müşteri sayısı: {ozet.MusteriSayisi}");

        sb.AppendLine("Sipariş durumları: " + string.Join(", ",
            DurumDagilimiGetir().Select(d => $"{d.DurumAdi} {d.SiparisSayisi}")));

        sb.AppendLine("Son 30 günde en çok gelir getiren hizmetler:");
        foreach (HizmetRaporSatiri h in HizmetPerformansi(DateTime.Today.AddDays(-30)).Take(5))
            sb.AppendLine(string.Create(tr, $"- {h.HizmetAdi}: {h.Adet} adet, {h.Tutar:N2} TL"));

        List<GunlukTahsilat> son7 = GunlukTahsilatlar(7);
        sb.AppendLine("Son 7 günün tahsilatı: " + string.Join(", ",
            son7.Select(g => string.Create(tr, $"{g.Tarih:dd.MM} {g.Tutar:N0} TL"))));

        List<Siparis> geciken = GecikenSiparisler();
        if (geciken.Count > 0)
            sb.AppendLine("Geciken siparişler: " + string.Join(", ",
                geciken.Take(10).Select(s => $"{s.SiparisNo} ({(DateTime.Today - s.TahminiTeslimTarihi.Date).Days} gün)")));

        return sb.ToString();
    }
}
