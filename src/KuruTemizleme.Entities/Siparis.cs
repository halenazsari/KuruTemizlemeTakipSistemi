namespace KuruTemizleme.Entities;

/// <summary>
/// Müşterinin bir seferde bıraktığı kıyafetlerin oluşturduğu sipariş (fiş).
/// Tutarlar kalemlerden ve ödemelerden hesaplanır; veritabanında ayrıca saklanmaz.
/// </summary>
public class Siparis : BaseEntity
{
    /// <summary>Fiş numarası, ör. KT-20261211-003.</summary>
    public string SiparisNo { get; set; } = "";

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public int? PersonelId { get; set; }
    public Personel? Personel { get; set; }

    public DateTime TeslimAlmaTarihi { get; set; } = DateTime.Now;
    public DateTime TahminiTeslimTarihi { get; set; } = DateTime.Today.AddDays(2);
    public DateTime? TeslimTarihi { get; set; }

    public SiparisDurumu Durum { get; set; } = SiparisDurumu.TeslimAlindi;

    /// <summary>Sipariş oluşturulurken uygulanan indirim tutarı.</summary>
    public decimal IndirimTutari { get; set; }

    /// <summary>Uygulanan indirim kuralının açıklaması (ör. "Sadakat indirimi %10").</summary>
    public string? IndirimAciklamasi { get; set; }

    public string? Aciklama { get; set; }

    public ICollection<SiparisKalemi> Kalemler { get; set; } = new List<SiparisKalemi>();
    public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();

    // ---- Hesaplanan özellikler (veritabanına yazılmaz) ----

    public int ToplamAdet => Kalemler.Sum(k => k.Adet);
    public decimal AraToplam => Kalemler.Sum(k => k.Tutar);
    public decimal ToplamTutar => Math.Max(0, AraToplam - IndirimTutari);
    public decimal OdenenTutar => Odemeler.Sum(o => o.Tutar);
    public decimal KalanTutar => Math.Max(0, ToplamTutar - OdenenTutar);
    public bool OdendiMi => KalanTutar == 0;

    public bool AktifMi => Durum is not (SiparisDurumu.TeslimEdildi or SiparisDurumu.Iptal);

    /// <summary>Tahmini teslim tarihi geçtiği hâlde müşteriye teslim edilmemişse true.</summary>
    public bool GecikmisMi => AktifMi && TahminiTeslimTarihi.Date < DateTime.Today;

    public string MusteriAdi => Musteri?.AdSoyad ?? "";

    public override string ToString() => $"{SiparisNo} - {MusteriAdi}";
}
