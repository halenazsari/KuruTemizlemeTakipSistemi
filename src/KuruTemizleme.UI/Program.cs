using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using KuruTemizleme.UI.Formlar;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Tarih, para ve sayı biçimleri Türkçe
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = tr;
        CultureInfo.DefaultThreadCurrentUICulture = tr;
        Thread.CurrentThread.CurrentCulture = tr;
        Thread.CurrentThread.CurrentUICulture = tr;

        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.SetDPIAware();

        // Yakalanmayan hatalar programı kapatmasın, kullanıcıya anlaşılır mesaj gösterilsin
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesaj.Hata(null, e.Exception);

        UygulamaAyarlari ayarlar;
        try
        {
            ayarlar = UygulamaAyarlari.Yukle();
            UserLookAndFeel.Default.SetSkinStyle(ayarlar.Tema);
            Servisler.Baslat(ayarlar);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Program başlatılamadı:" + Environment.NewLine + ex.Message,
                "Kuru Temizleme Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}
