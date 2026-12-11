namespace KuruTemizleme.Business.Hatalar;

/// <summary>
/// Kullanıcının girdiği bilgiler geçersiz olduğunda fırlatılır.
/// Birden fazla hatayı aynı anda taşıyabilir; arayüz hepsini tek mesajda gösterir.
/// </summary>
public class DogrulamaException : Exception
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaException(IEnumerable<string> hatalar)
        : this(hatalar.ToList())
    {
    }

    private DogrulamaException(List<string> hatalar)
        : base("Lütfen aşağıdaki alanları kontrol edin:" + Environment.NewLine + "• " + string.Join(Environment.NewLine + "• ", hatalar))
    {
        Hatalar = hatalar;
    }
}
