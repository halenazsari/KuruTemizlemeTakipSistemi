using DevExpress.XtraEditors;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.YapayZeka;

/// <summary>
/// Yapay zekâ çağrılarını arayüzü kilitlemeden (async) çalıştırır:
/// düğmeyi pasifleştirir, ilerleme çubuğunu gösterir, hatayı anlaşılır mesaja çevirir.
/// </summary>
internal static class YapayZekaYardimcisi
{
    public static async Task<string?> CalistirAsync(Control sahip, SimpleButton dugme, MarqueeProgressBarControl ilerleme, Func<Task<string>> islem)
    {
        dugme.Enabled = false;
        ilerleme.Visible = true;
        sahip.UseWaitCursor = true;
        try
        {
            return await islem();
        }
        catch (Exception ex)
        {
            if (!sahip.IsDisposed)
                Mesaj.Hata(sahip, ex);
            return null;
        }
        finally
        {
            if (!sahip.IsDisposed)
            {
                dugme.Enabled = true;
                ilerleme.Visible = false;
                sahip.UseWaitCursor = false;
            }
        }
    }

    public static MarqueeProgressBarControl IlerlemeCubugu() =>
        new() { Visible = false, Height = 14, Dock = DockStyle.Bottom };
}
