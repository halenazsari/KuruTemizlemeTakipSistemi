namespace KuruTemizleme.Entities;

/// <summary>Kuru temizlemeye kıyafet bırakan müşteri.</summary>
public class Musteri : Kisi
{
    public string? Eposta { get; set; }
    public string? Adres { get; set; }
    public string? Notlar { get; set; }

    public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();

    public override string GorunenAd => $"{AdSoyad} ({Telefon})";
}
