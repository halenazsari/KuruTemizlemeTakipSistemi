using DevExpress.XtraEditors;
using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.YapayZeka;
using KuruTemizleme.DataAccess;

namespace KuruTemizleme.UI.Yardimcilar;

/// <summary>Kullanıcıya gösterilen mesaj kutuları için ortak yardımcı.</summary>
public static class Mesaj
{
    private const string Baslik = "Kuru Temizleme Takip";

    public static void Bilgi(IWin32Window? sahip, string metin) =>
        XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(IWin32Window? sahip, string metin) =>
        XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Onay(IWin32Window? sahip, string metin) =>
        XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// Hata türüne göre uygun mesajı gösterir. Beklenen (iş kuralı, doğrulama, veritabanı,
    /// yapay zekâ) hatalar uyarı olarak; beklenmeyenler ayrıntısıyla hata olarak gösterilir.
    /// </summary>
    public static void Hata(IWin32Window? sahip, Exception ex)
    {
        switch (ex)
        {
            case DogrulamaException or IsKuraliException or VeriErisimException or YapayZekaException:
                Uyari(sahip, ex.Message);
                break;
            default:
                XtraMessageBox.Show(sahip,
                    "Beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message,
                    Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }

    /// <summary>İşlemi çalıştırır; hata olursa mesaj gösterip false döner.</summary>
    public static bool Dene(IWin32Window? sahip, Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception ex)
        {
            Hata(sahip, ex);
            return false;
        }
    }
}
