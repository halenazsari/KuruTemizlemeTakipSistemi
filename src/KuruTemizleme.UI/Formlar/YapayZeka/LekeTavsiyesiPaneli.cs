using DevExpress.XtraEditors;
using KuruTemizleme.UI.Uygulama;

namespace KuruTemizleme.UI.Formlar.YapayZeka;

/// <summary>
/// Ürün, kumaş, renk ve leke bilgisine göre yapay zekâdan temizlik önerisi alan panel.
/// Hem Akıllı Asistan ekranında hem de sipariş ekranındaki pencerede kullanılır.
/// </summary>
public class LekeTavsiyesiPaneli : XtraUserControl
{
    private static readonly string[] Kumaslar =
        { "Pamuk", "Keten", "Yün", "İpek", "Polyester", "Viskon", "Kaşmir", "Deri", "Süet", "Kadife", "Denim", "Saten", "Şifon" };

    private readonly ComboBoxEdit _urun = new();
    private readonly ComboBoxEdit _kumas = new();
    private readonly TextEdit _renk = new();
    private readonly MemoEdit _leke = new();
    private readonly MemoEdit _sonuc = new();
    private readonly SimpleButton _sor = new() { Text = "Tavsiye Al", Width = 140 };
    private readonly MarqueeProgressBarControl _ilerleme = YapayZekaYardimcisi.IlerlemeCubugu();

    public LekeTavsiyesiPaneli()
    {
        _urun.Properties.Items.AddRange(new[] { "Gömlek", "Pantolon", "Ceket", "Takım elbise", "Elbise", "Mont", "Kaban", "Abiye", "Gelinlik", "Kazak", "Perde", "Yorgan" });
        _kumas.Properties.Items.AddRange(Kumaslar);
        _kumas.Properties.NullValuePrompt = "Etiketteki kumaş";
        _leke.Properties.NullValuePrompt = "Örn: Yakada kırmızı şarap lekesi, 2 gün önce dökülmüş";
        _sonuc.Properties.ReadOnly = true;
        _sonuc.Properties.ScrollBars = ScrollBars.Vertical;

        var giris = new TableLayoutPanel { Dock = DockStyle.Top, Height = 175, ColumnCount = 2, Padding = new Padding(4) };
        giris.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        giris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void Satir(string etiket, Control kontrol, float yukseklik)
        {
            giris.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            giris.Controls.Add(new LabelControl { Text = etiket, Padding = new Padding(0, 4, 0, 0) });
            kontrol.Dock = DockStyle.Fill;
            giris.Controls.Add(kontrol);
        }

        Satir("Ürün", _urun, 28);
        Satir("Kumaş", _kumas, 28);
        Satir("Renk", _renk, 28);
        Satir("Leke *", _leke, 50);
        var dugmeSatiri = new FlowLayoutPanel { Dock = DockStyle.Fill };
        dugmeSatiri.Controls.Add(_sor);
        dugmeSatiri.Controls.Add(new LabelControl
        {
            Text = "Öneri yapay zekâ tarafından üretilir; uygulamadan önce bakım etiketini kontrol edin.",
            Padding = new Padding(6, 6, 0, 0)
        });
        Satir("", dugmeSatiri, 34);

        var sonucGrubu = new GroupControl { Text = "Öneri", Dock = DockStyle.Fill };
        _sonuc.Dock = DockStyle.Fill;
        sonucGrubu.Controls.Add(_sonuc);
        sonucGrubu.Controls.Add(_ilerleme);

        Controls.Add(sonucGrubu);
        Controls.Add(giris);

        _sor.Click += async (_, _) => await TavsiyeAl();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Küçük ekranda "Öneri" alanı sıfıra inmesin; yer yetmezse panel kaydırılır.
        AutoScroll = true;
        AutoScrollMinSize = LogicalToDeviceUnits(new Size(500, 420));
    }

    public void Doldur(string? urun, string? renk, string? leke)
    {
        _urun.Text = urun;
        _renk.Text = renk;
        _leke.Text = leke;
    }

    private async Task TavsiyeAl()
    {
        _sonuc.Text = "Yapay zekâ düşünüyor...";
        string? cevap = await YapayZekaYardimcisi.CalistirAsync(this, _sor, _ilerleme, () =>
            Servisler.YapayZeka.LekeTavsiyesiAlAsync(_urun.Text, _kumas.Text, _renk.Text, _leke.Text));
        if (!IsDisposed)
            _sonuc.Text = cevap?.ReplaceLineEndings(Environment.NewLine) ?? "";
    }
}
