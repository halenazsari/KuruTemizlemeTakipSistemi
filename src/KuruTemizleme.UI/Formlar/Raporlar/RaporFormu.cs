using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using KuruTemizleme.Business.Raporlar;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Raporlar;

/// <summary>
/// Raporlar: hizmet bazında gelir (tablo + grafik), müşteri raporu ve
/// gruplanmış sipariş raporu. Her sekme Excel/PDF'e aktarılabilir ve yazdırılabilir.
/// </summary>
public class RaporFormu : XtraForm
{
    private readonly DateEdit _baslangic = new() { Width = 110 };
    private readonly DateEdit _bitis = new() { Width = 110 };
    private readonly XtraTabControl _sekmeler = new() { Dock = DockStyle.Fill };

    private readonly GridControl _hizmetGrid = new() { Dock = DockStyle.Fill };
    private readonly GridControl _musteriGrid = new() { Dock = DockStyle.Fill };
    private readonly GridControl _siparisGrid = new() { Dock = DockStyle.Fill };
    private readonly DevExpress.XtraCharts.ChartControl _hizmetGrafigi = Grafikler.Olustur("Hizmetlere Göre Gelir");

    public RaporFormu()
    {
        Text = "Raporlar";

        DateTime bugun = DateTime.Today;
        _baslangic.DateTime = new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-1);
        _bitis.DateTime = bugun;

        var arac = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        var listele = Dugme("Raporu Oluştur", Yenile);
        arac.Controls.AddRange(new Control[]
        {
            new LabelControl { Text = "Tarih aralığı:", Padding = new Padding(0, 4, 0, 0) }, _baslangic,
            new LabelControl { Text = "-", Padding = new Padding(0, 4, 0, 0) }, _bitis, listele,
            Dugme("Excel", () => GridYardimcisi.ExcelAktar(AktifGrid, AktifDosyaAdi, this)),
            Dugme("PDF", () => GridYardimcisi.PdfAktar(AktifGrid, AktifDosyaAdi, this)),
            Dugme("Yazdır", () => AktifGrid.ShowRibbonPrintPreview())
        });

        var hizmetBolme = new SplitContainerControl { Dock = DockStyle.Fill, Horizontal = true };
        hizmetBolme.Panel1.Controls.Add(_hizmetGrid);
        hizmetBolme.Panel2.Controls.Add(_hizmetGrafigi);
        hizmetBolme.SplitterPosition = 520;

        Sekme("Hizmet Performansı", hizmetBolme, "HizmetRaporu");
        Sekme("Müşteri Raporu", _musteriGrid, "MusteriRaporu");
        Sekme("Sipariş Raporu", _siparisGrid, "SiparisRaporu");

        Controls.Add(_sekmeler);
        Controls.Add(arac);

        HizmetIzgarasi();
        MusteriIzgarasi();
        SiparisIzgarasi();
    }

    private static SimpleButton Dugme(string metin, Action islem)
    {
        var d = new SimpleButton { Text = metin, AutoSize = true };
        d.Click += (_, _) => islem();
        return d;
    }

    private void Sekme(string baslik, Control icerik, string dosyaAdi)
    {
        var sayfa = new XtraTabPage { Text = baslik, Tag = dosyaAdi };
        sayfa.Controls.Add(icerik);
        _sekmeler.TabPages.Add(sayfa);
    }

    private GridControl AktifGrid => _sekmeler.SelectedTabPageIndex switch
    {
        0 => _hizmetGrid,
        1 => _musteriGrid,
        _ => _siparisGrid
    };

    private string AktifDosyaAdi => _sekmeler.SelectedTabPage?.Tag as string ?? "Rapor";

    private static GridView Gorunum(GridControl grid)
    {
        var v = new GridView(grid);
        grid.MainView = v;
        GridYardimcisi.ListeAyarla(v);
        GridYardimcisi.EnumAdlariniGoster(v);
        return v;
    }

    private void HizmetIzgarasi()
    {
        var v = Gorunum(_hizmetGrid);
        GridYardimcisi.Sutun(v, nameof(HizmetRaporSatiri.Kategori), "Kategori");
        GridYardimcisi.Sutun(v, nameof(HizmetRaporSatiri.HizmetAdi), "Hizmet");
        GridYardimcisi.Sutun(v, nameof(HizmetRaporSatiri.Adet), "Adet").Summary.Add(SummaryItemType.Sum, nameof(HizmetRaporSatiri.Adet), "{0}");
        GridYardimcisi.ParaSutunu(v, nameof(HizmetRaporSatiri.Tutar), "Gelir");
    }

    private void MusteriIzgarasi()
    {
        var v = Gorunum(_musteriGrid);
        GridYardimcisi.Sutun(v, nameof(MusteriRaporSatiri.AdSoyad), "Müşteri");
        GridYardimcisi.Sutun(v, nameof(MusteriRaporSatiri.Telefon), "Telefon");
        GridYardimcisi.Sutun(v, nameof(MusteriRaporSatiri.SiparisSayisi), "Sipariş Sayısı");
        GridYardimcisi.ParaSutunu(v, nameof(MusteriRaporSatiri.ToplamHarcama), "Toplam Harcama");
        GridYardimcisi.ParaSutunu(v, nameof(MusteriRaporSatiri.Borc), "Borç");
        v.RowStyle += (_, e) =>
        {
            if (v.GetRow(e.RowHandle) is MusteriRaporSatiri { Borc: > 0 })
                e.Appearance.ForeColor = Color.Firebrick;
        };
    }

    private void SiparisIzgarasi()
    {
        var v = Gorunum(_siparisGrid);
        var durum = GridYardimcisi.Sutun(v, nameof(Siparis.Durum), "Durum");
        GridYardimcisi.Sutun(v, nameof(Siparis.SiparisNo), "Sipariş No");
        GridYardimcisi.Sutun(v, nameof(Siparis.MusteriAdi), "Müşteri");
        GridYardimcisi.TarihSutunu(v, nameof(Siparis.TeslimAlmaTarihi), "Teslim Alma");
        GridYardimcisi.TarihSutunu(v, nameof(Siparis.TeslimTarihi), "Teslim Edilme");
        GridYardimcisi.Sutun(v, nameof(Siparis.ToplamAdet), "Parça");
        GridYardimcisi.ParaSutunu(v, nameof(Siparis.IndirimTutari), "İndirim");
        GridYardimcisi.ParaSutunu(v, nameof(Siparis.ToplamTutar), "Toplam");
        GridYardimcisi.ParaSutunu(v, nameof(Siparis.KalanTutar), "Kalan");

        // Durumlara göre gruplu, her grubun altında toplam
        durum.GroupIndex = 0;
        v.GroupSummary.Add(SummaryItemType.Count, nameof(Siparis.SiparisNo), null, "{0} sipariş");
        v.GroupSummary.Add(SummaryItemType.Sum, nameof(Siparis.ToplamTutar), null, "Toplam {0:n2} ₺");
        v.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleIfExpanded;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private void Yenile()
    {
        if (_bitis.DateTime.Date < _baslangic.DateTime.Date)
        {
            Mesaj.Uyari(this, "Bitiş tarihi başlangıçtan önce olamaz.");
            return;
        }

        Mesaj.Dene(this, () =>
        {
            DateTime bas = _baslangic.DateTime, bit = _bitis.DateTime;

            List<HizmetRaporSatiri> hizmetler = Servisler.Rapor.HizmetPerformansi(bas, bit);
            _hizmetGrid.DataSource = hizmetler;
            Grafikler.CubukCiz(_hizmetGrafigi, "Gelir", hizmetler.Take(10).Select(h => (h.HizmetAdi, h.Tutar)));

            _musteriGrid.DataSource = Servisler.Rapor.MusteriRaporu();
            _siparisGrid.DataSource = Servisler.Siparis.Listele(bas, bit);

            foreach (var grid in new[] { _hizmetGrid, _musteriGrid, _siparisGrid })
            {
                var v = (GridView)grid.MainView;
                v.BestFitColumns();
                v.ExpandAllGroups();
            }
        });
    }
}
