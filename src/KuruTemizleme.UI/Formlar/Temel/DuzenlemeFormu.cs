using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Temel;

/// <summary>
/// Tek bir kaydı ekleme/düzenleme pencerelerinin ortak atası.
/// Yerleşim (LayoutControl), Kaydet/Vazgeç düğmeleri ve hata gösterimi buradadır.
/// Alt sınıf alanları oluşturur, kayıt ↔ form aktarımını ve kaydetmeyi tanımlar.
/// </summary>
public abstract class DuzenlemeFormu<T> : XtraForm where T : BaseEntity
{
    protected T Kayit { get; }
    protected LayoutControl Yerlesim { get; }

    protected DuzenlemeFormu(T kayit, string varlikAdi, Size boyut)
    {
        Kayit = kayit;
        Text = kayit.YeniKayitMi ? $"Yeni {varlikAdi}" : $"{varlikAdi} Düzenle";
        ClientSize = boyut;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        Yerlesim = new LayoutControl { Dock = DockStyle.Fill };
        Yerlesim.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(8);

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 46, BorderStyle = BorderStyles.NoBorder };
        var kaydet = new SimpleButton { Text = "Kaydet", Size = new Size(100, 30), Anchor = AnchorStyles.Right | AnchorStyles.Top };
        var vazgec = new SimpleButton { Text = "Vazgeç", Size = new Size(100, 30), Anchor = AnchorStyles.Right | AnchorStyles.Top, DialogResult = DialogResult.Cancel };
        kaydet.ImageOptions.ImageUri.Uri = "Save;Size16x16";
        kaydet.Location = new Point(boyut.Width - 220, 8);
        vazgec.Location = new Point(boyut.Width - 112, 8);
        kaydet.Click += (_, _) => KaydetTiklandi();
        altPanel.Controls.Add(kaydet);
        altPanel.Controls.Add(vazgec);

        Controls.Add(Yerlesim);
        Controls.Add(altPanel);
        AcceptButton = kaydet;
        CancelButton = vazgec;
    }

    protected abstract void AlanlariOlustur();
    protected abstract void FormaYaz();
    protected abstract void FormdanOku();
    protected abstract void Kaydet();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yerlesim.BeginUpdate();
        AlanlariOlustur();
        Yerlesim.Root.AddItem(new EmptySpaceItem());
        Yerlesim.EndUpdate();
        FormaYaz();
    }

    private void KaydetTiklandi()
    {
        FormdanOku();
        if (Mesaj.Dene(this, Kaydet))
            DialogResult = DialogResult.OK;
    }

    // ---- Alan oluşturma yardımcıları --------------------------------------

    protected LayoutControlItem Alan(string etiket, Control kontrol)
    {
        LayoutControlItem oge = Yerlesim.Root.AddItem(etiket, kontrol);
        oge.TextAlignMode = TextAlignModeItem.AutoSize;
        return oge;
    }

    protected TextEdit MetinAlani(string etiket, int enFazla)
    {
        var edit = new TextEdit();
        edit.Properties.MaxLength = enFazla;
        Alan(etiket, edit);
        return edit;
    }

    protected MemoEdit CokSatirliAlan(string etiket, int enFazla, int yukseklik = 60)
    {
        var memo = new MemoEdit();
        memo.Properties.MaxLength = enFazla;
        LayoutControlItem oge = Alan(etiket, memo);
        oge.SizeConstraintsType = SizeConstraintsType.Custom;
        oge.MinSize = new Size(100, yukseklik);
        oge.MaxSize = new Size(0, yukseklik);
        return memo;
    }

    protected CheckEdit OnayAlani(string metin)
    {
        var check = new CheckEdit { Text = metin };
        LayoutControlItem oge = Alan(" ", check);
        oge.TextVisible = false;
        return check;
    }

    protected ImageComboBoxEdit EnumAlani<TEnum>(string etiket) where TEnum : struct, Enum
    {
        var combo = Kontroller.EnumCombo<TEnum>();
        Alan(etiket, combo);
        return combo;
    }

    protected SpinEdit SayiAlani(string etiket, decimal min, decimal max, bool ondalikli)
    {
        var spin = Kontroller.SayiKutusu(min, max, ondalikli);
        Alan(etiket, spin);
        return spin;
    }

    protected static string? BosIseNull(string? metin) =>
        string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
