using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.YapayZeka;

/// <summary>
/// Akıllı Asistan ekranı:
///  1) İşletme Asistanı: güncel verilerle sohbet ("Bu hafta işler nasıl?")
///  2) Leke Tavsiyesi: kumaş/leke için temizlik önerisi
/// Yapay zekâ bilgisayarda çalışan Ollama ile çalışır; veriler dışarı gönderilmez.
/// </summary>
public class YapayZekaFormu : XtraForm
{
    private static readonly string[] OrnekSorular =
    {
        "Bu hafta işler nasıl gidiyor?",
        "Geciken siparişler için ne yapmalıyım?",
        "Hangi hizmete kampanya yapmalıyım?",
        "Tahsilatı nasıl artırabilirim?"
    };

    private readonly MemoEdit _sohbet = new() { Dock = DockStyle.Fill };
    private readonly TextEdit _soru = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _gonder = new() { Text = "Gönder", Dock = DockStyle.Right, Width = 100 };
    private readonly MarqueeProgressBarControl _ilerleme = YapayZekaYardimcisi.IlerlemeCubugu();
    private readonly LabelControl _durum = new() { Dock = DockStyle.Fill, Padding = new Padding(6, 6, 0, 0) };

    public YapayZekaFormu()
    {
        Text = "Akıllı Asistan (Yapay Zekâ)";

        var sekmeler = new XtraTabControl { Dock = DockStyle.Fill };
        var sohbetSayfasi = new XtraTabPage { Text = "İşletme Asistanı" };
        var lekeSayfasi = new XtraTabPage { Text = "Leke Tavsiyesi" };
        sohbetSayfasi.Controls.Add(SohbetBolumuOlustur());
        lekeSayfasi.Controls.Add(new LekeTavsiyesiPaneli { Dock = DockStyle.Fill });
        sekmeler.TabPages.AddRange(new[] { sohbetSayfasi, lekeSayfasi });

        var ust = new PanelControl { Dock = DockStyle.Top, Height = 36 };
        var test = new SimpleButton { Text = "Bağlantıyı Test Et", Dock = DockStyle.Right, Width = 140 };
        test.Click += async (_, _) => await DurumuKontrolEt();
        ust.Controls.Add(_durum);
        ust.Controls.Add(test);

        Controls.Add(sekmeler);
        Controls.Add(ust);
    }

    private Control SohbetBolumuOlustur()
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

        _sohbet.Properties.ReadOnly = true;
        _sohbet.Properties.ScrollBars = ScrollBars.Vertical;
        _sohbet.Properties.Appearance.Font = new Font("Segoe UI", 10);
        _sohbet.Text = "Merhaba! İşletmenizin güncel verilerine bakarak sorularınızı cevaplayabilirim." +
                       Environment.NewLine + "Aşağıdaki örnek sorulardan birine tıklayabilir ya da kendi sorunuzu yazabilirsiniz." +
                       Environment.NewLine;

        var ornekler = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
        foreach (string ornek in OrnekSorular)
        {
            var d = new SimpleButton { Text = ornek, AutoSize = true };
            d.Click += async (_, _) =>
            {
                _soru.Text = ornek;
                await Gonder();
            };
            ornekler.Controls.Add(d);
        }

        var temizle = new SimpleButton { Text = "Temizle", Dock = DockStyle.Right, Width = 80 };
        temizle.Click += (_, _) =>
        {
            Servisler.YapayZeka.SohbetiTemizle();
            _sohbet.Text = "";
        };

        var giris = new PanelControl { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(3) };
        _soru.Properties.NullValuePrompt = "Sorunuzu yazın ve Enter'a basın...";
        _soru.Properties.MaxLength = 500;
        _soru.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await Gonder();
            }
        };
        _gonder.Click += async (_, _) => await Gonder();
        giris.Controls.Add(_soru);
        giris.Controls.Add(_gonder);
        giris.Controls.Add(temizle);

        panel.Controls.Add(_sohbet);
        panel.Controls.Add(ornekler);
        panel.Controls.Add(_ilerleme);
        panel.Controls.Add(giris);
        return panel;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await DurumuKontrolEt();
    }

    private async Task DurumuKontrolEt()
    {
        _durum.Text = "Yapay zekâ bağlantısı kontrol ediliyor...";
        bool hazir = await Servisler.YapayZeka.HazirMiAsync();
        if (IsDisposed) return;

        var ayar = Servisler.Ayarlar.YapayZeka;
        _durum.Text = hazir
            ? $"✔ Hazır: {Servisler.YapayZeka.AsistanAdi} ({ayar.OllamaAdresi})"
            : $"✖ Ulaşılamadı. Ollama'yı başlatın ve modeli indirin:  ollama pull {ayar.Model}";
        _durum.Appearance.ForeColor = hazir ? Color.SeaGreen : Color.Firebrick;
    }

    private async Task Gonder()
    {
        string soru = _soru.Text.Trim();
        if (soru.Length == 0 || !_gonder.Enabled)
            return;

        Ekle("Siz", soru);
        _soru.Text = "";
        string? cevap = await YapayZekaYardimcisi.CalistirAsync(this, _gonder, _ilerleme,
            () => Servisler.YapayZeka.IsletmeyeSorAsync(soru));
        if (cevap != null && !IsDisposed)
            Ekle("Asistan", cevap);
    }

    private void Ekle(string kim, string metin)
    {
        _sohbet.Text += $"{Environment.NewLine}[{DateTime.Now:HH:mm}] {kim}:{Environment.NewLine}{metin.ReplaceLineEndings(Environment.NewLine)}{Environment.NewLine}";
        _sohbet.SelectionStart = _sohbet.Text.Length;
        _sohbet.ScrollToCaret();
    }
}
