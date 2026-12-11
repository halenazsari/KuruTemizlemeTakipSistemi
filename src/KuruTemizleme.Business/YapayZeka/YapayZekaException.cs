namespace KuruTemizleme.Business.YapayZeka;

/// <summary>Yapay zekâ servisiyle ilgili, kullanıcıya gösterilebilir hata.</summary>
public class YapayZekaException : Exception
{
    public YapayZekaException(string mesaj, Exception? ic = null) : base(mesaj, ic)
    {
    }
}
