using DevExpress.XtraEditors;
using KuruTemizleme.Business.YapayZeka.Gorevler;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.YapayZeka;

/// <summary>Seçili sipariş için yapay zekâ ile müşteriye SMS/WhatsApp mesajı hazırlar.</summary>
public class MusteriMesajiFormu : XtraForm
{
    private readonly Siparis _siparis;
    private readonly ImageComboBoxEdit _tur = Kontroller.EnumCombo<MusteriMesajTuru>();
    private readonly MemoEdit _mesaj = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _olustur = new() { Text = "Mesaj Oluştur", Width = 120 };
    private readonly MarqueeProgressBarControl _ilerleme = YapayZekaYardimcisi.IlerlemeCubugu();

    public MusteriMesajiFormu(Siparis siparis)
    {
        _siparis = siparis;
        Text = $"Müşteri Mesajı - {siparis.SiparisNo} ({siparis.MusteriAdi})";
        Size = new Size(560, 400);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;

        // Siparişin durumuna göre mantıklı mesaj türü önceden seçilir
        _tur.EditValue = siparis switch
        {
            { GecikmisMi: true } => MusteriMesajTuru.GecikmeOzru,
            { Durum: SiparisDurumu.Hazir } => MusteriMesajTuru.SiparisHazir,
            { Durum: SiparisDurumu.TeslimEdildi } => MusteriMesajTuru.TesekkurMesaji,
            { KalanTutar: > 0 } => MusteriMesajTuru.OdemeHatirlatma,
            _ => MusteriMesajTuru.SiparisHazir
        };
        _tur.Width = 180;

        var kopyala = new SimpleButton { Text = "Panoya Kopyala", Width = 120 };
        kopyala.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(_mesaj.Text))
            {
                Clipboard.SetText(_mesaj.Text);
                Mesaj.Bilgi(this, "Mesaj panoya kopyalandı. WhatsApp veya SMS uygulamasına yapıştırabilirsiniz.");
            }
        };

        var ust = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        ust.Controls.AddRange(new Control[] { new LabelControl { Text = "Mesaj türü:", Padding = new Padding(0, 4, 0, 0) }, _tur, _olustur, kopyala });

        var not = new LabelControl
        {
            Dock = DockStyle.Bottom,
            Padding = new Padding(6),
            Text = "Gizlilik: Yapay zekâya müşterinin yalnızca adı gönderilir; telefon ve adres gönderilmez."
        };
        not.Appearance.ForeColor = Color.Gray;

        Controls.Add(_mesaj);
        Controls.Add(_ilerleme);
        Controls.Add(ust);
        Controls.Add(not);

        _olustur.Click += async (_, _) => await Olustur();
    }

    private async Task Olustur()
    {
        if (_tur.EditValue is not MusteriMesajTuru tur)
            return;
        string? cevap = await YapayZekaYardimcisi.CalistirAsync(this, _olustur, _ilerleme,
            () => Servisler.YapayZeka.MusteriMesajiOlusturAsync(_siparis, tur));
        if (cevap != null && !IsDisposed)
            _mesaj.Text = cevap.ReplaceLineEndings(Environment.NewLine);
    }
}
