namespace KuruTemizleme.Entities;

/// <summary>Siparişteki tek bir kıyafet/ürün satırı (ör. 2 adet gömlek - ütü).</summary>
public class SiparisKalemi : BaseEntity
{
    public int SiparisId { get; set; }
    public Siparis? Siparis { get; set; }

    public int HizmetTuruId { get; set; }
    public HizmetTuru? HizmetTuru { get; set; }

    /// <summary>Kıyafetin cinsi, ör. "Gömlek", "Takım elbise", "Mont".</summary>
    public string UrunAdi { get; set; } = "";

    public string? Renk { get; set; }

    /// <summary>Leke, yırtık vb. notlar. Yapay zeka leke danışmanı bu bilgiyi kullanır.</summary>
    public string? LekeNotu { get; set; }

    public int Adet { get; set; } = 1;

    /// <summary>Sipariş anındaki fiyat. Hizmet fiyatı sonradan değişse de eski siparişler etkilenmez.</summary>
    public decimal BirimFiyat { get; set; }

    public decimal Tutar => Adet * BirimFiyat;

    public string HizmetAdi => HizmetTuru?.Ad ?? "";
}
