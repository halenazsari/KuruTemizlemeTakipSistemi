using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using KuruTemizleme.Entities;

namespace KuruTemizleme.UI.Yardimcilar;

/// <summary>Tüm listelerde aynı görünüm ve davranış için GridView ayarları.</summary>
public static class GridYardimcisi
{
    public static void ListeAyarla(GridView gorunum, bool grupPaneli = true)
    {
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.ReadOnly = true;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        gorunum.OptionsView.ShowGroupPanel = grupPaneli;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.EnableAppearanceEvenRow = true;
        gorunum.OptionsFind.AlwaysVisible = true;
        gorunum.OptionsFind.FindNullPrompt = "Aramak için yazın...";
        gorunum.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
    }

    public static GridColumn Sutun(GridView gorunum, string alan, string baslik, int genislik = 0)
    {
        GridColumn sutun = gorunum.Columns.AddVisible(alan, baslik);
        if (genislik > 0)
            sutun.Width = genislik;
        return sutun;
    }

    public static GridColumn ParaSutunu(GridView gorunum, string alan, string baslik, bool toplam = true)
    {
        GridColumn sutun = Sutun(gorunum, alan, baslik, 90);
        sutun.DisplayFormat.FormatType = FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "n2";
        sutun.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
        if (toplam)
        {
            sutun.Summary.Add(SummaryItemType.Sum, alan, "{0:n2} ₺");
            gorunum.OptionsView.ShowFooter = true;
        }
        return sutun;
    }

    public static GridColumn TarihSutunu(GridView gorunum, string alan, string baslik, bool saatli = false)
    {
        GridColumn sutun = Sutun(gorunum, alan, baslik, saatli ? 110 : 85);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = saatli ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy";
        return sutun;
    }

    /// <summary>Enum değerlerini [Display] adlarıyla gösterir (ör. TeslimAlindi → "Teslim Alındı").</summary>
    public static void EnumAdlariniGoster(GridView gorunum)
    {
        gorunum.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is Enum deger)
                e.DisplayText = deger.GorunenAd();
        };
    }

    public static T? SeciliKayit<T>(GridView gorunum) where T : class =>
        gorunum.GetFocusedRow() as T;

    /// <summary>Çift tıklama bir satırın üzerindeyse işlemi çalıştırır.</summary>
    public static void CiftTiklama(GridView gorunum, Action islem)
    {
        gorunum.DoubleClick += (_, _) =>
        {
            var nokta = gorunum.GridControl.PointToClient(Control.MousePosition);
            if (gorunum.CalcHitInfo(nokta).InRow)
                islem();
        };
    }

    public static void ExcelAktar(GridControl grid, string dosyaOneki, IWin32Window sahip)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{dosyaOneki}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };
        if (dialog.ShowDialog(sahip) != DialogResult.OK)
            return;
        if (Mesaj.Dene(sahip, () => grid.ExportToXlsx(dialog.FileName)))
            DosyayiAcSor(sahip, dialog.FileName);
    }

    public static void PdfAktar(GridControl grid, string dosyaOneki, IWin32Window sahip)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = $"{dosyaOneki}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        };
        if (dialog.ShowDialog(sahip) != DialogResult.OK)
            return;
        if (Mesaj.Dene(sahip, () => { using var baski = Baski(grid); baski.ExportToPdf(dialog.FileName); }))
            DosyayiAcSor(sahip, dialog.FileName);
    }

    public static void Onizle(GridControl grid)
    {
        var baski = Baski(grid);
        baski.ShowRibbonPreview(DevExpress.LookAndFeel.UserLookAndFeel.Default);
    }

    // Dikey sayfada sütunlar kesiliyordu; listeler yatay A4'e basılır.
    private static PrintableComponentLink Baski(GridControl grid)
    {
        var baski = new PrintableComponentLink(new PrintingSystem())
        {
            Component = grid,
            Landscape = true,
            PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4
        };
        baski.CreateDocument();
        return baski;
    }

    private static void DosyayiAcSor(IWin32Window sahip, string dosya)
    {
        if (Mesaj.Onay(sahip, "Dosya kaydedildi. Şimdi açmak ister misiniz?"))
            Mesaj.Dene(sahip, () => System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(dosya) { UseShellExecute = true }));
    }
}
