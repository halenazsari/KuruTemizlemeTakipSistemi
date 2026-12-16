using System.Globalization;
using System.Reflection;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

// Servisler statik olduğu için arayüz testleri sırayla çalışmalı.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace KuruTemizleme.UI.Tests;

/// <summary>Testlerde gösterilmek istenen bir mesaj kutusu.</summary>
public record GosterilenMesaj(string Metin, MessageBoxIcon Ikon);

/// <summary>
/// Arayüz testleri için ortak ortam: geçici bir veritabanı (örnek veriyle),
/// erişilemeyen bir yapay zekâ adresi ve mesaj kutularını ekrana değil listeye yazan bir kaydedici.
/// </summary>
public static class ArayuzOrtami
{
    private static readonly object Kilit = new();
    private static bool _hazir;

    public static List<GosterilenMesaj> Mesajlar { get; } = new();

    /// <summary>Onay sorularına verilecek cevap (varsayılan: Evet).</summary>
    public static DialogResult OnayCevabi { get; set; } = DialogResult.Yes;

    public static string VeritabaniYolu { get; } =
        Path.Combine(Path.GetTempPath(), $"kt_arayuz_test_{Guid.NewGuid():N}.db");

    public static void Hazirla()
    {
        lock (Kilit)
        {
            Mesajlar.Clear();
            OnayCevabi = DialogResult.Yes;
            if (_hazir)
                return;

            CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = tr;
            CultureInfo.DefaultThreadCurrentUICulture = tr;

            Mesaj.Goster = (_, metin, dugmeler, ikon) =>
            {
                lock (Mesajlar)
                    Mesajlar.Add(new GosterilenMesaj(metin, ikon));
                return dugmeler == MessageBoxButtons.YesNo ? OnayCevabi : DialogResult.OK;
            };

            var ayarlar = new UygulamaAyarlari { IsletmeAdi = "Test Kuru Temizleme" };
            ayarlar.Veritabani.DosyaYolu = VeritabaniYolu;
            ayarlar.Veritabani.OrnekVeriYukle = true;
            ayarlar.YapayZeka.OllamaAdresi = "http://127.0.0.1:9";   // bilerek kapalı
            ayarlar.YapayZeka.ZamanAsimiSaniye = 2;
            Servisler.Baslat(ayarlar);
            _hazir = true;
        }
    }

    /// <summary>Hata (kırmızı) veya uyarı türünde mesaj gösterilmediğini doğrular.</summary>
    public static void HataMesajiYok()
    {
        var sorunlar = Mesajlar.Where(m => m.Ikon is MessageBoxIcon.Error or MessageBoxIcon.Warning).ToList();
        Assert.True(sorunlar.Count == 0,
            "Beklenmeyen mesaj gösterildi: " + string.Join(" | ", sorunlar.Select(m => m.Metin)));
    }

    /// <summary>
    /// WinForms kontrolleri STA iş parçacığı ister; test gövdesini böyle bir iş parçacığında çalıştırır
    /// ve oradaki hatayı teste geri fırlatır.
    /// </summary>
    public static void StaCalistir(Action islem)
    {
        Exception? hata = null;
        var thread = new Thread(() =>
        {
            try
            {
                Hazirla();
                islem();
            }
            catch (Exception ex)
            {
                hata = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        // DevExpress deneme sürümü ilk açılışta bir bilgi penceresi gösterir; kullanıcının kapatmasına süre tanınır.
        if (!thread.Join(TimeSpan.FromMinutes(5)))
            throw new TimeoutException(
                "Arayüz testi 5 dakikada bitmedi. DevExpress deneme sürümü penceresi açık kalmış olabilir; kapatıp testi tekrar çalıştırın.");
        if (hata != null)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(hata).Throw();
    }

    /// <summary>Formu gösterir, yüklenmesini bekler, işlemi çalıştırır ve kapatır.</summary>
    public static void FormuAc<TForm>(TForm form, Action<TForm>? kontrol = null) where TForm : Form
    {
        try
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(0, 0);
            form.Show();
            Bekle();
            kontrol?.Invoke(form);
        }
        finally
        {
            form.Close();
            form.Dispose();
        }
    }

    /// <summary>Bekleyen pencere mesajlarını işler (yükleme, çizim vb.).</summary>
    public static void Bekle()
    {
        for (int i = 0; i < 5; i++)
        {
            Application.DoEvents();
            Thread.Sleep(20);
        }
    }

    public static IEnumerable<T> Altlar<T>(Control kok) where T : Control
    {
        foreach (Control c in kok.Controls)
        {
            if (c is T t)
                yield return t;
            foreach (T alt in Altlar<T>(c))
                yield return alt;
        }
    }

    /// <summary>Formun özel (private) alanını okur; form içindeki kutuları doldurmak için.</summary>
    public static T Alan<T>(object nesne, string ad)
    {
        for (Type? tip = nesne.GetType(); tip != null; tip = tip.BaseType)
        {
            FieldInfo? alan = tip.GetField(ad, BindingFlags.Instance | BindingFlags.NonPublic);
            if (alan != null)
                return (T)alan.GetValue(nesne)!;
        }
        throw new MissingFieldException(nesne.GetType().Name, ad);
    }
}
