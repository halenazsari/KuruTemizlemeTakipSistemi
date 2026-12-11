namespace KuruTemizleme.Entities;

/// <summary>Bir siparişe yapılan ödeme. Bir sipariş birden fazla ödemeyle (ör. kapora + kalan) kapanabilir.</summary>
public class Odeme : BaseEntity
{
    public int SiparisId { get; set; }
    public Siparis? Siparis { get; set; }

    public decimal Tutar { get; set; }
    public DateTime OdemeTarihi { get; set; } = DateTime.Now;
    public OdemeTuru OdemeTuru { get; set; } = OdemeTuru.Nakit;
    public string? Aciklama { get; set; }
}
