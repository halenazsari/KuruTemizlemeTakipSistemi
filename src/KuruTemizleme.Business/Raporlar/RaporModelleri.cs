using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Raporlar;

/// <summary>Ana ekrandaki özet kutucuklarının verisi.</summary>
public class PanoOzeti
{
    public int AktifSiparis { get; init; }
    public int TeslimeHazir { get; init; }
    public int Geciken { get; init; }
    public int BugunAlinan { get; init; }
    public decimal BugunTahsilat { get; init; }
    public decimal BuAyTahsilat { get; init; }
    public decimal ToplamAlacak { get; init; }
    public int MusteriSayisi { get; init; }
}

public record GunlukTahsilat(DateTime Tarih, decimal Tutar, int OdemeSayisi);

public record HizmetRaporSatiri(string HizmetAdi, string Kategori, int Adet, decimal Tutar);

public record DurumDagilimi(SiparisDurumu Durum, string DurumAdi, int SiparisSayisi);

public record MusteriRaporSatiri(int MusteriId, string AdSoyad, string Telefon, int SiparisSayisi, decimal ToplamHarcama, decimal Borc);
