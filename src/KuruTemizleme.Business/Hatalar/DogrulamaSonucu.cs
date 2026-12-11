using System.Text.RegularExpressions;

namespace KuruTemizleme.Business.Hatalar;

/// <summary>
/// Doğrulama sırasında bulunan hataları toplar. Akıcı (fluent) kullanım için
/// metotlar kendisini döndürür.
/// </summary>
public class DogrulamaSonucu
{
    private static readonly Regex EpostaDeseni = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private readonly List<string> _hatalar = new();

    public IReadOnlyList<string> Hatalar => _hatalar;
    public bool GecerliMi => _hatalar.Count == 0;

    public DogrulamaSonucu Ekle(string hata)
    {
        _hatalar.Add(hata);
        return this;
    }

    public DogrulamaSonucu Kontrol(bool kosul, string hata)
    {
        if (!kosul)
            _hatalar.Add(hata);
        return this;
    }

    public DogrulamaSonucu Zorunlu(string? deger, string alanAdi, int enFazla = int.MaxValue)
    {
        if (string.IsNullOrWhiteSpace(deger))
            _hatalar.Add($"{alanAdi} boş bırakılamaz.");
        else if (deger.Length > enFazla)
            _hatalar.Add($"{alanAdi} en fazla {enFazla} karakter olabilir.");
        return this;
    }

    public DogrulamaSonucu Uzunluk(string? deger, string alanAdi, int enFazla)
    {
        if (deger != null && deger.Length > enFazla)
            _hatalar.Add($"{alanAdi} en fazla {enFazla} karakter olabilir.");
        return this;
    }

    /// <summary>Türkiye cep/sabit hat: 0 ile başlayan 11 hane (ör. 05321234567).</summary>
    public DogrulamaSonucu Telefon(string? telefon)
    {
        if (string.IsNullOrWhiteSpace(telefon))
            _hatalar.Add("Telefon boş bırakılamaz.");
        else if (telefon.Length != 11 || telefon[0] != '0')
            _hatalar.Add("Telefon 0 ile başlayan 11 haneli olmalıdır (ör. 0532 123 45 67).");
        return this;
    }

    public DogrulamaSonucu Eposta(string? eposta)
    {
        if (!string.IsNullOrWhiteSpace(eposta) && !EpostaDeseni.IsMatch(eposta))
            _hatalar.Add("E-posta adresi geçerli değil.");
        return this;
    }

    public void HataVarsaFirlat()
    {
        if (!GecerliMi)
            throw new DogrulamaException(_hatalar);
    }
}
