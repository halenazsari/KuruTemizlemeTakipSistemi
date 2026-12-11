using DevExpress.XtraEditors;

namespace KuruTemizleme.UI.Formlar.YapayZeka;

/// <summary>Sipariş ekranından açılan leke tavsiyesi penceresi (seçili ürünle dolu gelir).</summary>
public class LekeTavsiyesiFormu : XtraForm
{
    public LekeTavsiyesiFormu(string? urun, string? renk, string? leke)
    {
        Text = "Leke Çıkarma Tavsiyesi (Yapay Zekâ)";
        Size = new Size(640, 560);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;

        var panel = new LekeTavsiyesiPaneli { Dock = DockStyle.Fill };
        panel.Doldur(urun, renk, leke);
        Controls.Add(panel);
    }
}
