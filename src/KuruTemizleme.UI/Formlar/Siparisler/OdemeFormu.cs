using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Siparisler;

/// <summary>Seçili sipariş için ödeme (tahsilat) alma penceresi.</summary>
public class OdemeFormu : XtraForm
{
    private readonly Siparis _siparis;
    private readonly CalcEdit _tutar = new();
    private readonly RadioGroup _tur = new();
    private readonly TextEdit _aciklama = new();

    public OdemeFormu(Siparis siparis)
    {
        _siparis = siparis;
        Text = $"Ödeme Al - {siparis.SiparisNo}";
        ClientSize = new Size(400, 300);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void Satir(string etiket, Control kontrol, int yukseklik = 28)
        {
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            tablo.Controls.Add(new LabelControl { Text = etiket, Padding = new Padding(0, 4, 0, 0) });
            kontrol.Dock = DockStyle.Fill;
            tablo.Controls.Add(kontrol);
        }

        LabelControl Bilgi(string metin, bool kalin = false)
        {
            var l = new LabelControl { Text = metin, Padding = new Padding(0, 4, 0, 0) };
            if (kalin) l.Appearance.Font = new Font(l.Appearance.Font ?? Font, FontStyle.Bold);
            return l;
        }

        Satir("Müşteri:", Bilgi(siparis.MusteriAdi));
        Satir("Sipariş toplamı:", Bilgi($"{siparis.ToplamTutar:n2} ₺"));
        Satir("Önceden ödenen:", Bilgi($"{siparis.OdenenTutar:n2} ₺"));
        Satir("Kalan:", Bilgi($"{siparis.KalanTutar:n2} ₺", kalin: true));

        _tutar.Value = siparis.KalanTutar;
        _tutar.Properties.Mask.EditMask = "n2";
        Satir("Alınan tutar (₺):", _tutar);

        foreach (var (deger, ad) in EnumExtensions.TumDegerler<OdemeTuru>())
            _tur.Properties.Items.Add(new RadioGroupItem(deger, ad));
        _tur.EditValue = OdemeTuru.Nakit;
        _tur.Properties.Columns = 3;
        Satir("Ödeme türü:", _tur, 34);

        _aciklama.Properties.MaxLength = 200;
        _aciklama.Properties.NullValuePrompt = "Örn: Kapora";
        Satir("Açıklama:", _aciklama);

        var kaydet = new SimpleButton { Text = "Ödemeyi Kaydet", Width = 130 };
        var vazgec = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel };
        kaydet.Click += (_, _) => Kaydet();
        var dugmeler = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        dugmeler.Controls.AddRange(new Control[] { vazgec, kaydet });
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        tablo.Controls.Add(new Label());
        tablo.Controls.Add(dugmeler);

        Controls.Add(tablo);
        AcceptButton = kaydet;
        CancelButton = vazgec;
    }

    private void Kaydet()
    {
        var tur = _tur.EditValue is OdemeTuru t ? t : OdemeTuru.Nakit;
        if (Mesaj.Dene(this, () => Servisler.Siparis.OdemeAl(_siparis.Id, _tutar.Value, tur, _aciklama.Text)))
            DialogResult = DialogResult.OK;
    }
}
