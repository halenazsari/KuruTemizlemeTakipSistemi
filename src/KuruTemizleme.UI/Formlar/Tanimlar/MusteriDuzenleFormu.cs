using DevExpress.XtraEditors;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Temel;
using KuruTemizleme.UI.Uygulama;

namespace KuruTemizleme.UI.Formlar.Tanimlar;

public class MusteriDuzenleFormu : DuzenlemeFormu<Musteri>
{
    private TextEdit _ad = null!, _soyad = null!, _telefon = null!, _eposta = null!;
    private MemoEdit _adres = null!, _notlar = null!;

    public MusteriDuzenleFormu(Musteri musteri) : base(musteri, "Müşteri", new Size(480, 400))
    {
    }

    /// <summary>Kaydedilen müşteri (sipariş ekranından hızlı ekleme için).</summary>
    public Musteri KaydedilenMusteri => Kayit;

    protected override void AlanlariOlustur()
    {
        _ad = MetinAlani("Ad *", 50);
        _soyad = MetinAlani("Soyad *", 50);
        _telefon = MetinAlani("Telefon *", 20);
        _telefon.Properties.NullValuePrompt = "05XX XXX XX XX";
        _eposta = MetinAlani("E-posta", 100);
        _adres = CokSatirliAlan("Adres", 250);
        _notlar = CokSatirliAlan("Notlar", 500, 70);
        _notlar.Properties.NullValuePrompt = "Örn: Gömlekleri askıda istiyor.";
    }

    protected override void FormaYaz()
    {
        _ad.Text = Kayit.Ad;
        _soyad.Text = Kayit.Soyad;
        _telefon.Text = Kayit.Telefon;
        _eposta.Text = Kayit.Eposta;
        _adres.Text = Kayit.Adres;
        _notlar.Text = Kayit.Notlar;
    }

    protected override void FormdanOku()
    {
        Kayit.Ad = _ad.Text;
        Kayit.Soyad = _soyad.Text;
        Kayit.Telefon = _telefon.Text;
        Kayit.Eposta = BosIseNull(_eposta.Text);
        Kayit.Adres = BosIseNull(_adres.Text);
        Kayit.Notlar = BosIseNull(_notlar.Text);
    }

    protected override void Kaydet() => Servisler.Musteri.Kaydet(Kayit);
}
