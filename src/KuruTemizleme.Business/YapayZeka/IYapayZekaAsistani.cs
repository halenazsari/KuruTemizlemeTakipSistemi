namespace KuruTemizleme.Business.YapayZeka;

/// <summary>
/// Uygulamanın yapay zekâ ile konuştuğu tek nokta.
/// Bugün Ollama (yerel model) kullanılıyor; ileride başka bir sağlayıcıya geçmek
/// için yalnızca bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface IYapayZekaAsistani
{
    /// <summary>Kullanıcıya gösterilecek ad (ör. "Ollama - gemma3:4b").</summary>
    string Ad { get; }

    /// <summary>Servis çalışıyor ve model yüklü mü?</summary>
    Task<bool> HazirMiAsync(CancellationToken iptal = default);

    /// <summary>Mesaj geçmişini gönderir, asistanın cevabını döndürür.</summary>
    /// <exception cref="YapayZekaException">Servise ulaşılamazsa veya hata dönerse.</exception>
    Task<string> SorAsync(IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default);
}
