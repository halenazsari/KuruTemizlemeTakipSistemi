namespace KuruTemizleme.Entities;

/// <summary>
/// Müşteri ve personelin ortak özelliklerini içeren soyut sınıf (kalıtım örneği).
/// Kisi'nin kendi tablosu yoktur; özellikleri Musteriler ve Personeller tablolarına ayrı ayrı yansır.
/// </summary>
public abstract class Kisi : BaseEntity
{
    private string _ad = "";
    private string _soyad = "";
    private string _telefon = "";

    public string Ad
    {
        get => _ad;
        set => _ad = (value ?? "").Trim();
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = (value ?? "").Trim();
    }

    /// <summary>Telefon yalnızca rakamlardan oluşacak şekilde saklanır (ör. 05321234567).</summary>
    public string Telefon
    {
        get => _telefon;
        set => _telefon = new string((value ?? "").Where(char.IsDigit).ToArray());
    }

    public string AdSoyad => $"{Ad} {Soyad}".Trim();

    /// <summary>Ekranda gösterilecek kısa tanım. Alt sınıflar kendine göre değiştirir (çok biçimlilik).</summary>
    public virtual string GorunenAd => AdSoyad;

    public override string ToString() => GorunenAd;
}
