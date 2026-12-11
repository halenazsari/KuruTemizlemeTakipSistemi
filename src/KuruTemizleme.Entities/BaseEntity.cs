namespace KuruTemizleme.Entities;

/// <summary>
/// Tüm veritabanı varlıklarının ortak taban sınıfı.
/// Soyut (abstract) olduğu için doğrudan nesnesi oluşturulamaz.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    /// <summary>Kaydın oluşturulma zamanı (veri erişim katmanı otomatik doldurur).</summary>
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    /// <summary>Kayıt henüz veritabanına eklenmemişse true.</summary>
    public bool YeniKayitMi => Id == 0;
}
