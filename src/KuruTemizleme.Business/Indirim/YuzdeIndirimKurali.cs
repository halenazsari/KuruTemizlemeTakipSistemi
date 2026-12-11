namespace KuruTemizleme.Business.Indirim;

/// <summary>
/// "Koşul sağlanırsa ara toplamdan % X indirim" türündeki kuralların ortak atası.
/// Alt sınıflar yalnızca koşulu ve açıklamayı tanımlar.
/// </summary>
public abstract class YuzdeIndirimKurali : IIndirimKurali
{
    protected YuzdeIndirimKurali(decimal yuzde)
    {
        if (yuzde is <= 0 or >= 100)
            throw new ArgumentOutOfRangeException(nameof(yuzde), "Yüzde 0 ile 100 arasında olmalıdır.");
        Yuzde = yuzde;
    }

    public decimal Yuzde { get; }
    public abstract string Ad { get; }

    protected abstract bool UygulanabilirMi(IndirimBaglami baglam);
    protected abstract string AciklamaOlustur(IndirimBaglami baglam);

    public IndirimSonucu? Hesapla(IndirimBaglami baglam)
    {
        if (!UygulanabilirMi(baglam))
            return null;

        decimal tutar = Math.Round(baglam.Siparis.AraToplam * Yuzde / 100m, 2, MidpointRounding.AwayFromZero);
        return tutar > 0 ? new IndirimSonucu(Ad, tutar, AciklamaOlustur(baglam)) : null;
    }
}

/// <summary>Sadık müşteri: belirli sayıda siparişi olan müşteriye indirim.</summary>
public class SadakatIndirimi : YuzdeIndirimKurali
{
    public SadakatIndirimi(int gerekenSiparisSayisi = 5, decimal yuzde = 10) : base(yuzde)
    {
        GerekenSiparisSayisi = gerekenSiparisSayisi;
    }

    public int GerekenSiparisSayisi { get; }
    public override string Ad => "Sadakat İndirimi";

    protected override bool UygulanabilirMi(IndirimBaglami baglam) =>
        baglam.MusteriOncekiSiparisSayisi >= GerekenSiparisSayisi;

    protected override string AciklamaOlustur(IndirimBaglami baglam) =>
        $"Sadık müşteri (%{Yuzde:0.##}) - {baglam.MusteriOncekiSiparisSayisi} sipariş";
}

/// <summary>Toptan: tek siparişte çok sayıda parça getirilirse indirim.</summary>
public class ToptanIndirim : YuzdeIndirimKurali
{
    public ToptanIndirim(int gerekenAdet = 10, decimal yuzde = 5) : base(yuzde)
    {
        GerekenAdet = gerekenAdet;
    }

    public int GerekenAdet { get; }
    public override string Ad => "Toptan İndirim";

    protected override bool UygulanabilirMi(IndirimBaglami baglam) =>
        baglam.Siparis.ToplamAdet >= GerekenAdet;

    protected override string AciklamaOlustur(IndirimBaglami baglam) =>
        $"Toptan (%{Yuzde:0.##}) - {baglam.Siparis.ToplamAdet} parça";
}
