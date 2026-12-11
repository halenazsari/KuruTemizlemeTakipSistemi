namespace KuruTemizleme.Business.YapayZeka;

/// <summary>appsettings.json içindeki "YapayZeka" bölümü.</summary>
public class YapayZekaAyarlari
{
    public string OllamaAdresi { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "gemma3:4b";
    public int ZamanAsimiSaniye { get; set; } = 120;

    /// <summary>0 = tutarlı/kısa, 1 = yaratıcı. Öneriler için düşük tutulur.</summary>
    public double Sicaklik { get; set; } = 0.4;
}
