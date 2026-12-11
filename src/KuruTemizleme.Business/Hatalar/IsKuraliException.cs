namespace KuruTemizleme.Business.Hatalar;

/// <summary>
/// Bilgiler doğru olsa bile işletme kuralına aykırı bir işlem istendiğinde fırlatılır.
/// Örnek: ödemesi tamamlanmamış siparişi teslim etmek.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj)
    {
    }
}
