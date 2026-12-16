using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace KuruTemizleme.UI.Yardimcilar;

/// <summary>
/// DevExpress'in hazır ikon kütüphanesinden (DevExpress.Images) SVG ikon yükler.
/// SVG ikonlar her ekran ölçeğinde net görünür; ikon bulunamazsa null döner ve düğme ikonsuz kalır.
/// </summary>
public static class Ikonlar
{
    /// <param name="yol">"svgimages/" altındaki yol, ör. "business objects/bo_customer.svg"</param>
    public static SvgImage? Svg(string yol)
    {
        foreach (string aday in new[] { "svgimages/" + yol, "svgimages/" + yol.Replace(" ", "%20") })
        {
            try
            {
                SvgImage? ikon = ImageResourceCache.Default.GetSvgImage(aday);
                if (ikon != null)
                    return ikon;
            }
            catch (Exception)
            {
                // İkon yüklenemezse uygulama çalışmaya devam etmeli; sıradaki yazımı dene.
            }
        }
        return null;
    }
}
