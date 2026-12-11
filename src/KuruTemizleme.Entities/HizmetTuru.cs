namespace KuruTemizleme.Entities;

/// <summary>
/// Verilen hizmet ve fiyatı (ör. Takım Elbise Kuru Temizleme - 350 TL).
/// </summary>
public class HizmetTuru : BaseEntity
{
    public string Ad { get; set; } = "";
    public HizmetKategorisi Kategori { get; set; } = HizmetKategorisi.KuruTemizleme;
    public decimal BirimFiyat { get; set; }

    /// <summary>Hizmetin ortalama kaç günde tamamlandığı; tahmini teslim tarihi buna göre hesaplanır.</summary>
    public int TahminiSureGun { get; set; } = 2;

    public bool Aktif { get; set; } = true;

    public ICollection<SiparisKalemi> SiparisKalemleri { get; set; } = new List<SiparisKalemi>();

    public override string ToString() => $"{Ad} ({BirimFiyat:N2} ₺)";
}
