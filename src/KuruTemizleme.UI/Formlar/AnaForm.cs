using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Ribbon;
using KuruTemizleme.UI.Formlar.Raporlar;
using KuruTemizleme.UI.Formlar.Siparisler;
using KuruTemizleme.UI.Formlar.Tanimlar;
using KuruTemizleme.UI.Formlar.YapayZeka;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar;

/// <summary>
/// Ana pencere: üstte Ribbon menü, ortada sekmeli belge alanı (DocumentManager),
/// altta durum çubuğu. Her modül ayrı bir sekmede açılır; aynı modül ikinci kez açılmaz.
/// </summary>
public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon;
    private readonly BarStaticItem _yapayZekaDurumu;

    public AnaForm()
    {
        Text = $"{Servisler.Ayarlar.IsletmeAdi} - Kuru Temizleme Takip Sistemi";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1000, 650);
        IsMdiContainer = true;

        _ribbon = new RibbonControl
        {
            ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False,
            RibbonStyle = RibbonControlStyle.Office2019,
            ShowToolbarCustomizeItem = false
        };
        Ribbon = _ribbon;
        Controls.Add(_ribbon);

        var durumCubugu = new RibbonStatusBar { Ribbon = _ribbon };
        StatusBar = durumCubugu;
        Controls.Add(durumCubugu);

        var belgeYoneticisi = new DocumentManager { MdiParent = this, View = new TabbedView() };
        ((TabbedView)belgeYoneticisi.View).DocumentProperties.AllowClose = true;

        // --- Ana Sayfa sekmesi ---
        var anaSayfa = new RibbonPage("Ana Sayfa");
        _ribbon.Pages.Add(anaSayfa);

        var islemler = Grup(anaSayfa, "İşlemler");
        Dugme(islemler, "Pano", "chart/chart.svg", () => Ac<PanoFormu>());
        Dugme(islemler, "Yeni Sipariş", "outlook inspired/neworder.svg", YeniSiparis);
        Dugme(islemler, "Siparişler", "format/listbullets.svg", () => Ac<SiparisListeFormu>());

        var tanimlar = Grup(anaSayfa, "Tanımlar");
        Dugme(tanimlar, "Müşteriler", "business objects/bo_customer.svg", () => Ac<MusteriListeFormu>());
        Dugme(tanimlar, "Hizmetler / Fiyatlar", "business objects/bo_product.svg", () => Ac<HizmetListeFormu>());
        Dugme(tanimlar, "Personel", "business objects/bo_employee.svg", () => Ac<PersonelListeFormu>());

        var raporlar = Grup(anaSayfa, "Raporlar");
        Dugme(raporlar, "Raporlar", "business objects/bo_report.svg", () => Ac<RaporFormu>());

        var yapayZeka = Grup(anaSayfa, "Yapay Zekâ");
        Dugme(yapayZeka, "Akıllı Asistan", "miscellaneous/ai.svg", () => Ac<YapayZekaFormu>());

        // --- Görünüm sekmesi ---
        var gorunum = new RibbonPage("Görünüm");
        _ribbon.Pages.Add(gorunum);
        var tema = Grup(gorunum, "Tema");
        var temaGalerisi = new SkinRibbonGalleryBarItem();
        _ribbon.Items.Add(temaGalerisi);
        tema.ItemLinks.Add(temaGalerisi);

        // --- Durum çubuğu ---
        var veritabani = new BarStaticItem { Caption = "Veritabanı: " + Servisler.Ayarlar.VeritabaniTamYolu };
        _yapayZekaDurumu = new BarStaticItem { Caption = "Yapay zekâ: kontrol ediliyor..." };
        _ribbon.Items.AddRange(new BarItem[] { veritabani, _yapayZekaDurumu });
        durumCubugu.ItemLinks.Add(veritabani);
        durumCubugu.ItemLinks.Add(_yapayZekaDurumu).BeginGroup = true;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Ac<PanoFormu>();

        bool hazir = await Servisler.YapayZeka.HazirMiAsync();
        if (IsDisposed) return;   // kontrol sürerken pencere kapatıldıysa
        _yapayZekaDurumu.Caption = hazir
            ? $"Yapay zekâ: hazır ({Servisler.YapayZeka.AsistanAdi})"
            : $"Yapay zekâ: kapalı - Ollama çalışmıyor veya '{Servisler.Ayarlar.YapayZeka.Model}' modeli yüklü değil";
    }

    private static RibbonPageGroup Grup(RibbonPage sayfa, string baslik)
    {
        var grup = new RibbonPageGroup(baslik) { AllowTextClipping = false };
        sayfa.Groups.Add(grup);
        return grup;
    }

    private void Dugme(RibbonPageGroup grup, string baslik, string ikon, Action islem)
    {
        var dugme = new BarButtonItem(_ribbon.Manager, baslik) { RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.SvgImage = Ikonlar.Svg(ikon);
        dugme.ItemClick += (_, _) => islem();
        grup.ItemLinks.Add(dugme);
    }

    /// <summary>Modül zaten açıksa öne getirir, değilse yeni sekmede açar.</summary>
    public TForm Ac<TForm>() where TForm : Form, new()
    {
        TForm? acik = MdiChildren.OfType<TForm>().FirstOrDefault();
        if (acik != null)
        {
            acik.Activate();
            return acik;
        }

        var form = new TForm { MdiParent = this };
        form.Show();
        return form;
    }

    private void YeniSiparis()
    {
        using var form = new SiparisDuzenleFormu(null);
        if (form.ShowDialog(this) == DialogResult.OK)
            SiparislerDegisti();
    }

    /// <summary>Sipariş eklendi/değişti: açık olan liste ve pano yenilensin.</summary>
    public void SiparislerDegisti()
    {
        foreach (Form f in MdiChildren)
        {
            if (f is SiparisListeFormu liste) liste.Yenile();
            if (f is PanoFormu pano) pano.Yenile();
        }
    }
}
