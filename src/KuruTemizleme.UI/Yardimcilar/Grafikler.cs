using DevExpress.Utils;
using DevExpress.XtraCharts;

namespace KuruTemizleme.UI.Yardimcilar;

/// <summary>Pano ve rapor ekranlarındaki grafikleri oluşturur.</summary>
public static class Grafikler
{
    public static ChartControl Olustur(string baslik)
    {
        var grafik = new ChartControl { Dock = DockStyle.Fill };
        grafik.Titles.Add(new ChartTitle { Text = baslik, Font = new Font("Segoe UI", 11, FontStyle.Bold) });
        grafik.Legend.Visibility = DefaultBoolean.False;
        return grafik;
    }

    /// <summary>Günlük tutarlar için sütun grafiği.</summary>
    public static void GunlukSutunCiz(ChartControl grafik, string seriAdi, IEnumerable<(DateTime Tarih, decimal Tutar)> veriler)
    {
        grafik.Series.Clear();
        var seri = new Series(seriAdi, ViewType.Bar) { ArgumentScaleType = ScaleType.DateTime };
        foreach (var (tarih, tutar) in veriler)
            seri.Points.Add(new SeriesPoint(tarih, (double)tutar));
        seri.ToolTipPointPattern = "{A:dd.MM.yyyy}: {V:n2} ₺";
        grafik.Series.Add(seri);
        grafik.ToolTipEnabled = DefaultBoolean.True;

        if (grafik.Diagram is XYDiagram diyagram)
        {
            diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
            diyagram.AxisX.Label.TextPattern = "{A:dd.MM}";
            diyagram.AxisY.Label.TextPattern = "{V:n0} ₺";
        }
    }

    /// <summary>Kategori adı → değer için yatay çubuk grafik.</summary>
    public static void CubukCiz(ChartControl grafik, string seriAdi, IEnumerable<(string Ad, decimal Deger)> veriler)
    {
        grafik.Series.Clear();
        var seri = new Series(seriAdi, ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var (ad, deger) in veriler.Reverse())
            seri.Points.Add(new SeriesPoint(ad, (double)deger));
        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V:n0} ₺";
        grafik.Series.Add(seri);
        if (grafik.Diagram is XYDiagram diyagram)
            diyagram.Rotated = true;
    }

    /// <summary>Halka (pasta) grafik.</summary>
    public static void HalkaCiz(ChartControl grafik, string seriAdi, IEnumerable<(string Ad, int Deger)> veriler)
    {
        grafik.Series.Clear();
        var seri = new Series(seriAdi, ViewType.Doughnut);
        foreach (var (ad, deger) in veriler.Where(v => v.Deger > 0))
            seri.Points.Add(new SeriesPoint(ad, deger));
        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{A}: {V}";
        seri.LegendTextPattern = "{A}";
        grafik.Series.Add(seri);
        grafik.Legend.Visibility = DefaultBoolean.True;
    }
}
