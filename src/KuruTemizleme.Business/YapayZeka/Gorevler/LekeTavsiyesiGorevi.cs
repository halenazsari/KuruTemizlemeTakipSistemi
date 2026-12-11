namespace KuruTemizleme.Business.YapayZeka.Gorevler;

/// <summary>Kumaş türü, renk ve lekeye göre temizlik uzmanına işlem önerisi.</summary>
public class LekeTavsiyesiGorevi : AsistanGorevi
{
    public LekeTavsiyesiGorevi(string urun, string? kumas, string? renk, string leke)
    {
        Urun = urun?.Trim() ?? "";
        Kumas = kumas?.Trim();
        Renk = renk?.Trim();
        Leke = leke?.Trim() ?? "";
    }

    public string Urun { get; }
    public string? Kumas { get; }
    public string? Renk { get; }
    public string Leke { get; }

    public override string Baslik => "Leke Çıkarma Tavsiyesi";

    protected override string SistemTalimati =>
        "Sen 20 yıllık deneyimli bir kuru temizleme ustasısın. Temizlik personeline, verilen kumaş ve leke için " +
        "uygulanacak işlemi öneriyorsun. Cevabında sırasıyla şu başlıklar olsun: 1) Önerilen yöntem (adım adım), " +
        "2) Kullanılacak malzeme/solvent, 3) Dikkat edilmesi gerekenler ve yapılmaması gerekenler, " +
        "4) Müşteriye önceden söylenmesi gereken risk varsa onu belirt. Bakım etiketinin kontrol edilmesini hatırlat.";

    public override string? GirdiHatasi() =>
        string.IsNullOrWhiteSpace(Leke) ? "Leke açıklaması boş olamaz." : null;

    protected override string KullaniciMesajiOlustur()
    {
        var satirlar = new List<string> { $"Ürün: {(Urun.Length > 0 ? Urun : "belirtilmedi")}" };
        if (!string.IsNullOrWhiteSpace(Kumas)) satirlar.Add($"Kumaş: {Kumas}");
        if (!string.IsNullOrWhiteSpace(Renk)) satirlar.Add($"Renk: {Renk}");
        satirlar.Add($"Leke: {Leke}");
        return string.Join(Environment.NewLine, satirlar);
    }
}
