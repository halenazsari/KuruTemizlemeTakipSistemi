using DevExpress.XtraEditors;
using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.YapayZeka;
using KuruTemizleme.DataAccess;

namespace KuruTemizleme.UI.Yardimcilar;

/// <summary>Kullanıcıya gösterilen mesaj kutuları için ortak yardımcı.</summary>
public static class Mesaj
{
    private const string Baslik = "Kuru Temizleme Takip";

    /// <summary>
    /// Mesaj kutusunu gösteren fonksiyon. Arayüz testlerinde ekranda pencere açılıp
    /// testi kilitlemesin diye test projesi bunu kendi kaydedicisiyle değiştirir.
    /// </summary>
    internal static Func<IWin32Window?, string, MessageBoxButtons, MessageBoxIcon, DialogResult> Goster { get; set; } =
        (sahip, metin, dugmeler, ikon) => XtraMessageBox.Show(sahip, metin, Baslik, dugmeler, ikon);

    public static void Bilgi(IWin32Window? sahip, string metin) =>
        Goster(sahip, metin, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(IWin32Window? sahip, string metin) =>
        Goster(sahip, metin, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Onay(IWin32Window? sahip, string metin) =>
        Goster(sahip, metin, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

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
                Goster(sahip,
                    "Beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
