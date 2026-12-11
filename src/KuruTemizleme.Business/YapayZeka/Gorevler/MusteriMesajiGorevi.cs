using System.ComponentModel.DataAnnotations;
using System.Globalization;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.YapayZeka.Gorevler;

public enum MusteriMesajTuru
{
    [Display(Name = "Sipariş hazır")] SiparisHazir,
    [Display(Name = "Gecikme özrü")] GecikmeOzru,
    [Display(Name = "Ödeme hatırlatma")] OdemeHatirlatma,
    [Display(Name = "Teşekkür")] TesekkurMesaji
}

/// <summary>Seçilen sipariş için müşteriye gönderilecek SMS/WhatsApp metni hazırlar.</summary>
public class MusteriMesajiGorevi : AsistanGorevi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public MusteriMesajiGorevi(Siparis siparis, MusteriMesajTuru tur, string isletmeAdi)
    {
        Siparis = siparis ?? throw new ArgumentNullException(nameof(siparis));
        Tur = tur;
        IsletmeAdi = string.IsNullOrWhiteSpace(isletmeAdi) ? "Kuru Temizleme" : isletmeAdi.Trim();
    }

    public Siparis Siparis { get; }
    public MusteriMesajTuru Tur { get; }
    public string IsletmeAdi { get; }

    public override string Baslik => "Müşteri Mesajı";

    protected override string SistemTalimati =>
        $"Sen '{IsletmeAdi}' adlı kuru temizleme işletmesinin müşteri ilişkileri sorumlususun. " +
        "Müşteriye SMS veya WhatsApp ile gönderilecek, nazik, samimi ama profesyonel, en fazla 3 cümlelik bir mesaj yaz. " +
        "Sadece mesaj metnini yaz; başlık, açıklama veya seçenek ekleme. Bilgileri değiştirme ve uydurma.";

    private string Amac => Tur switch
    {
        MusteriMesajTuru.SiparisHazir => "Siparişin hazır olduğunu ve teslim alınabileceğini bildir.",
        MusteriMesajTuru.GecikmeOzru => "Siparişin tahmini tarihte yetişmediği için özür dile ve kısa süre içinde hazır olacağını belirt.",
        MusteriMesajTuru.OdemeHatirlatma => "Kalan ödeme tutarını kibarca hatırlat.",
        _ => "Siparişi teslim aldığı ve bizi tercih ettiği için teşekkür et."
    };

    protected override string KullaniciMesajiOlustur()
    {
        string urunler = string.Join(", ", Siparis.Kalemler.Select(k => $"{k.Adet} {k.UrunAdi}"));
        // Not: Telefon, adres gibi kişisel bilgiler modele gönderilmez; yalnızca ad kullanılır.
        string ad = Siparis.Musteri?.Ad ?? "Değerli müşterimiz";

        return string.Join(Environment.NewLine,
            $"Amaç: {Amac}",
            $"Müşteri adı: {ad}",
            $"Sipariş no: {Siparis.SiparisNo}",
            $"Ürünler: {urunler}",
            string.Create(Tr, $"Tahmini teslim: {Siparis.TahminiTeslimTarihi:dd MMMM yyyy}"),
            string.Create(Tr, $"Toplam: {Siparis.ToplamTutar:N2} TL, ödenen: {Siparis.OdenenTutar:N2} TL, kalan: {Siparis.KalanTutar:N2} TL"));
    }
}
