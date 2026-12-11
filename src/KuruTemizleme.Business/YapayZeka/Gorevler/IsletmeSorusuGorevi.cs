namespace KuruTemizleme.Business.YapayZeka.Gorevler;

/// <summary>
/// İşletme sahibinin serbest sorusu ("Bu hafta işler nasıl?", "Hangi hizmete kampanya yapalım?").
/// Modele güncel veritabanı özeti bağlam olarak verilir; böylece cevap gerçek verilere dayanır.
/// </summary>
public class IsletmeSorusuGorevi : AsistanGorevi
{
    public IsletmeSorusuGorevi(string soru, string veriOzeti)
    {
        Soru = soru?.Trim() ?? "";
        VeriOzeti = veriOzeti ?? "";
    }

    public string Soru { get; }
    public string VeriOzeti { get; }

    public override string Baslik => "İşletme Asistanı";

    protected override string SistemTalimati =>
        "Sen bir kuru temizleme işletmesinin iş analisti asistanısın. Sana işletmenin güncel verilerinin özeti " +
        "veriliyor. Soruları yalnızca bu verilere ve genel işletme bilgisine dayanarak cevapla. Verilerde olmayan " +
        "bir sayıyı uydurma. Uygunsa somut, uygulanabilir 2-3 öneri ver.";

    public override string? GirdiHatasi() =>
        string.IsNullOrWhiteSpace(Soru) ? "Soru boş olamaz." : null;

    protected override string KullaniciMesajiOlustur() =>
        $"İşletme verileri:{Environment.NewLine}{VeriOzeti}{Environment.NewLine}Soru: {Soru}";
}
