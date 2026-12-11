using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace KuruTemizleme.Business.YapayZeka;

/// <summary>
/// Bilgisayarda çalışan Ollama sunucusunun /api/chat uç noktasını kullanır.
/// İnternet ya da API anahtarı gerekmez; veriler bilgisayardan dışarı çıkmaz.
/// Kurulum: https://ollama.com  →  komut satırında: ollama pull gemma3:4b
/// </summary>
public sealed class OllamaAsistani : IYapayZekaAsistani, IDisposable
{
    private readonly HttpClient _http;
    private readonly YapayZekaAyarlari _ayarlar;
    private readonly bool _httpBizim;

    public OllamaAsistani(YapayZekaAyarlari ayarlar, HttpClient? http = null)
    {
        _ayarlar = ayarlar ?? throw new ArgumentNullException(nameof(ayarlar));
        _httpBizim = http == null;
        _http = http ?? new HttpClient();
        _http.BaseAddress ??= new Uri(ayarlar.OllamaAdresi.TrimEnd('/') + "/");
        if (_httpBizim)
            _http.Timeout = TimeSpan.FromSeconds(Math.Max(10, ayarlar.ZamanAsimiSaniye));
    }

    public string Ad => $"Ollama - {_ayarlar.Model}";

    public async Task<bool> HazirMiAsync(CancellationToken iptal = default)
    {
        try
        {
            var cevap = await _http.GetFromJsonAsync<EtiketCevabi>("api/tags", iptal).ConfigureAwait(false);
            return cevap?.Models?.Any(m => ModelEslesiyor(m.Name)) == true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            return false;
        }
    }

    private bool ModelEslesiyor(string? ad)
    {
        if (string.IsNullOrEmpty(ad))
            return false;
        // "gemma3" yazıldıysa "gemma3:latest" de kabul edilir
        string istenen = _ayarlar.Model.Contains(':') ? _ayarlar.Model : _ayarlar.Model + ":latest";
        return string.Equals(ad, istenen, StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> SorAsync(IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default)
    {
        if (mesajlar.Count == 0)
            throw new ArgumentException("En az bir mesaj gönderilmelidir.", nameof(mesajlar));

        var istek = new SohbetIstegi
        {
            Model = _ayarlar.Model,
            Stream = false,
            Options = new SecenekBilgisi { Temperature = _ayarlar.Sicaklik },
            Messages = mesajlar.Select(m => new MesajBilgisi { Role = RolAdi(m.Rol), Content = m.Icerik }).ToList()
        };

        HttpResponseMessage yanit;
        try
        {
            yanit = await _http.PostAsJsonAsync("api/chat", istek, iptal).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException(
                $"Ollama'ya ulaşılamadı ({_ayarlar.OllamaAdresi}). Ollama uygulamasının açık olduğundan emin olun.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException(
                $"Yapay zekâ {_ayarlar.ZamanAsimiSaniye} saniye içinde cevap vermedi. İlk çalıştırmada model yüklenirken bu normaldir; tekrar deneyin.", ex);
        }

        using (yanit)
        {
            if (!yanit.IsSuccessStatusCode)
            {
                string govde = await yanit.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
                if (govde.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    throw new YapayZekaException(
                        $"'{_ayarlar.Model}' modeli yüklü değil. Komut satırında şunu çalıştırın: ollama pull {_ayarlar.Model}");
                throw new YapayZekaException($"Ollama hata döndürdü ({(int)yanit.StatusCode}): {govde}");
            }

            SohbetCevabi? cevap;
            try
            {
                cevap = await yanit.Content.ReadFromJsonAsync<SohbetCevabi>(iptal).ConfigureAwait(false);
            }
            catch (System.Text.Json.JsonException ex)
            {
                throw new YapayZekaException("Ollama'dan gelen cevap okunamadı.", ex);
            }

            string? metin = cevap?.Message?.Content?.Trim();
            if (string.IsNullOrEmpty(metin))
                throw new YapayZekaException("Yapay zekâ boş bir cevap döndürdü.");
            return metin;
        }
    }

    private static string RolAdi(MesajRolu rol) => rol switch
    {
        MesajRolu.Sistem => "system",
        MesajRolu.Asistan => "assistant",
        _ => "user"
    };

    public void Dispose()
    {
        if (_httpBizim)
            _http.Dispose();
    }

    // --- Ollama JSON sözleşmesi --------------------------------------------

    private sealed class SohbetIstegi
    {
        [JsonPropertyName("model")] public string Model { get; set; } = "";
        [JsonPropertyName("messages")] public List<MesajBilgisi> Messages { get; set; } = new();
        [JsonPropertyName("stream")] public bool Stream { get; set; }
        [JsonPropertyName("options")] public SecenekBilgisi? Options { get; set; }
    }

    private sealed class SecenekBilgisi
    {
        [JsonPropertyName("temperature")] public double Temperature { get; set; }
    }

    private sealed class MesajBilgisi
    {
        [JsonPropertyName("role")] public string Role { get; set; } = "";
        [JsonPropertyName("content")] public string? Content { get; set; }
    }

    private sealed class SohbetCevabi
    {
        [JsonPropertyName("message")] public MesajBilgisi? Message { get; set; }
    }

    private sealed class EtiketCevabi
    {
        [JsonPropertyName("models")] public List<ModelBilgisi>? Models { get; set; }
    }

    private sealed class ModelBilgisi
    {
        [JsonPropertyName("name")] public string? Name { get; set; }
    }
}
