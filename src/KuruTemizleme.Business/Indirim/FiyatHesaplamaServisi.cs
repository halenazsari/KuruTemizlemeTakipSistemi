namespace KuruTemizleme.Business.Indirim;

/// <summary>
/// Kayıtlı indirim kurallarını sırayla dener ve müşteri için en avantajlı olanı seçer.
/// İndirimler birleştirilmez; yalnızca en yüksek tutarlı olan uygulanır.
/// </summary>
public class FiyatHesaplamaServisi
{
    private readonly IReadOnlyList<IIndirimKurali> _kurallar;

    public FiyatHesaplamaServisi(IEnumerable<IIndirimKurali> kurallar)
    {
        _kurallar = kurallar.ToList();
    }

    /// <summary>Varsayılan kurallar: sadakat (%10, 5+ sipariş) ve toptan (%5, 10+ parça).</summary>
    public static FiyatHesaplamaServisi Varsayilan() =>
        new(new IIndirimKurali[] { new SadakatIndirimi(), new ToptanIndirim() });

    public IReadOnlyList<IIndirimKurali> Kurallar => _kurallar;

    public IndirimSonucu EnIyiIndirim(IndirimBaglami baglam)
    {
        return _kurallar
                   .Select(k => k.Hesapla(baglam))
                   .OfType<IndirimSonucu>()
                   .MaxBy(s => s.Tutar)
               ?? IndirimSonucu.Yok;
    }
}
