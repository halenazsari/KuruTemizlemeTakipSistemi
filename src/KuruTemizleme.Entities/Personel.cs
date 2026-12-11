namespace KuruTemizleme.Entities;

/// <summary>Siparişi teslim alan / işleyen çalışan.</summary>
public class Personel : Kisi
{
    public PersonelGorevi Gorev { get; set; } = PersonelGorevi.Tezgahtar;
    public bool Aktif { get; set; } = true;

    public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();

    public override string GorunenAd => $"{AdSoyad} - {Gorev}";
}
