using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KuruTemizleme.Entities;

namespace KuruTemizleme.UI.Yardimcilar;

/// <summary>Sık kullanılan editörleri hazır ayarlarıyla oluşturur.</summary>
public static class Kontroller
{
    /// <summary>Enum değerlerini görünen adlarıyla listeleyen açılır kutu.</summary>
    public static ImageComboBoxEdit EnumCombo<TEnum>() where TEnum : struct, Enum
    {
        var combo = new ImageComboBoxEdit();
        foreach (var (deger, ad) in EnumExtensions.TumDegerler<TEnum>())
            combo.Properties.Items.Add(new ImageComboBoxItem(ad, deger));
        combo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        return combo;
    }

    public static SpinEdit SayiKutusu(decimal min, decimal max, bool ondalikli)
    {
        var spin = new SpinEdit();
        spin.Properties.MinValue = min;
        spin.Properties.MaxValue = max;
        spin.Properties.IsFloatValue = ondalikli;
        spin.Properties.EditMask = ondalikli ? "n2" : "n0";
        spin.Properties.Increment = ondalikli ? 10 : 1;
        return spin;
    }
}
