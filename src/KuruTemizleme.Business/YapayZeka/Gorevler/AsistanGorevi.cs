namespace KuruTemizleme.Business.YapayZeka.Gorevler;

/// <summary>
/// Yapay zekâya verilen her iş (leke tavsiyesi, müşteri mesajı, işletme sorusu)
/// bu soyut sınıftan türer. Her görev kendi "sistem talimatını" ve kullanıcı
/// mesajını üretir; gönderme işi YapayZekaServisi'ndedir (polimorfizm).
/// </summary>
public abstract class AsistanGorevi
{
    protected const string OrtakKurallar =
        "Her zaman Türkçe cevap ver. Kısa, net ve maddeli yaz. Emin olmadığın konuda tahmin yürütme, bunu açıkça söyle.";

    /// <summary>Ekranda gösterilecek görev adı.</summary>
    public abstract string Baslik { get; }

    /// <summary>Modelin rolünü ve uyması gereken kuralları anlatan talimat.</summary>
    protected abstract string SistemTalimati { get; }

    /// <summary>Kullanıcı girdilerinden modele gidecek soruyu oluşturur.</summary>
    protected abstract string KullaniciMesajiOlustur();

    /// <summary>Girdiler eksikse hata mesajı döndürür; her şey yolundaysa null.</summary>
    public virtual string? GirdiHatasi() => null;

    public virtual IReadOnlyList<SohbetMesaji> MesajlariOlustur() => new[]
    {
        SohbetMesaji.Sistem(SistemTalimati + " " + OrtakKurallar),
        SohbetMesaji.Kullanici(KullaniciMesajiOlustur())
    };
}
