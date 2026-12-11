using System.Text.Json;
using KuruTemizleme.Business.YapayZeka;

namespace KuruTemizleme.UI.Uygulama;

public class VeritabaniAyarlari
{
    /// <summary>Göreli yol verilirse programın bulunduğu klasöre göre çözülür.</summary>
    public string DosyaYolu { get; set; } = "Veri/kurutemizleme.db";

    /// <summary>Veritabanı boşsa örnek müşteri/sipariş verisi eklensin mi?</summary>
    public bool OrnekVeriYukle { get; set; } = true;
}

/// <summary>
/// appsettings.json dosyasının karşılığı. Dosya yoksa varsayılan değerler kullanılır.
/// appsettings.json kişisel ayar içerebileceği için repoya yüklenmez (.gitignore);
/// repoda yalnızca appsettings.example.json bulunur.
/// </summary>
public class UygulamaAyarlari
{
    public const string DosyaAdi = "appsettings.json";
    public const string OrnekDosyaAdi = "appsettings.example.json";

    public string IsletmeAdi { get; set; } = "Kuru Temizleme";
    public VeritabaniAyarlari Veritabani { get; set; } = new();
    public YapayZekaAyarlari YapayZeka { get; set; } = new();
    public string Tema { get; set; } = "WXI";

    public string VeritabaniTamYolu =>
        Path.IsPathRooted(Veritabani.DosyaYolu)
            ? Veritabani.DosyaYolu
            : Path.Combine(AppContext.BaseDirectory, Veritabani.DosyaYolu);

    /// <summary>Bağlantı dizesi kodda sabit değildir; ayardaki dosya yolundan çalışma anında üretilir.</summary>
    public string BaglantiDizesi => $"Data Source={VeritabaniTamYolu}";

    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>
    /// Önce appsettings.json, yoksa appsettings.example.json okunur.
    /// İkisi de yoksa varsayılanlar kullanılır.
    /// </summary>
    public static UygulamaAyarlari Yukle()
    {
        foreach (string ad in new[] { DosyaAdi, OrnekDosyaAdi })
        {
            string yol = Path.Combine(AppContext.BaseDirectory, ad);
            if (!File.Exists(yol))
                continue;

            try
            {
                return JsonSerializer.Deserialize<UygulamaAyarlari>(File.ReadAllText(yol), JsonSecenekleri)
                       ?? new UygulamaAyarlari();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"{ad} dosyası okunamadı: {ex.Message}", ex);
            }
        }
        return new UygulamaAyarlari();
    }
}
