using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Raporlar;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Siparisler;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Raporlar;

/// <summary>
/// Açılış ekranı (pano): günün özet kartları, son 30 günün tahsilat grafiği,
/// sipariş durum dağılımı ve dikkat gerektiren (geciken / teslime hazır) siparişler.
/// </summary>
public class PanoFormu : XtraForm
{
    // Kartlar tek satırda durur; pencere darsa yatay kaydırma çubuğu çıkar (alt satıra taşıp gizlenmez).
    private readonly FlowLayoutPanel _kartlar = new() { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };
    private readonly DevExpress.XtraCharts.ChartControl _tahsilatGrafigi = Grafikler.Olustur("Son 30 Günün Tahsilatı");
    private readonly DevExpress.XtraCharts.ChartControl _durumGrafigi = Grafikler.Olustur("Sipariş Durumları");
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    public PanoFormu()
    {
        Text = "Pano";
        // Küçük ekranda grafikler ve tablo ezilmesin: pencere bu boyuttan küçükse kaydırma çubuğu çıkar.
        AutoScroll = true;
        AutoScrollMinSize = LogicalToDeviceUnits(new Size(760, 720));
        _gorunum = new GridView(_grid);
        _grid.MainView = _gorunum;

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        // Sabit piksel değerleri ekran ölçeğine (DPI) göre büyütülür; %150-200 ölçekte kartlar kesilmez.
        _kartlar.Padding = new Padding(LogicalToDeviceUnits(6));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(132)));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        tablo.Controls.Add(_kartlar, 0, 0);
        tablo.SetColumnSpan(_kartlar, 2);
        tablo.Controls.Add(_tahsilatGrafigi, 0, 1);
        tablo.Controls.Add(_durumGrafigi, 1, 1);

        var grup = new GroupControl { Text = "Dikkat Gerektiren Siparişler (geciken ve teslime hazır)", Dock = DockStyle.Fill };
        grup.Controls.Add(_grid);
        tablo.Controls.Add(grup, 0, 2);
        tablo.SetColumnSpan(grup, 2);

        var yenile = new SimpleButton { Text = "Yenile", Dock = DockStyle.Top };
        yenile.Click += (_, _) => Yenile();

        Controls.Add(tablo);
        Controls.Add(yenile);

        IzgaraAyarla();
    }

    private void IzgaraAyarla()
    {
        GridYardimcisi.ListeAyarla(_gorunum, grupPaneli: false);
        GridYardimcisi.EnumAdlariniGoster(_gorunum);
        _gorunum.OptionsFind.AlwaysVisible = false;
        GridYardimcisi.Sutun(_gorunum, nameof(Siparis.SiparisNo), "Sipariş No");
        GridYardimcisi.Sutun(_gorunum, nameof(Siparis.MusteriAdi), "Müşteri");
        GridYardimcisi.Sutun(_gorunum, "Musteri.Telefon", "Telefon");
        GridYardimcisi.Sutun(_gorunum, nameof(Siparis.Durum), "Durum");
        GridYardimcisi.TarihSutunu(_gorunum, nameof(Siparis.TahminiTeslimTarihi), "Tahmini Teslim");
        GridYardimcisi.Sutun(_gorunum, nameof(Siparis.ToplamAdet), "Parça");
        GridYardimcisi.ParaSutunu(_gorunum, nameof(Siparis.KalanTutar), "Kalan Ödeme");

        _gorunum.RowStyle += (_, e) =>
        {
            if (_gorunum.GetRow(e.RowHandle) is Siparis { GecikmisMi: true })
                e.Appearance.ForeColor = Color.Firebrick;
        };
        GridYardimcisi.CiftTiklama(_gorunum, () =>
        {
            if (_gorunum.GetFocusedRow() is not Siparis s || Servisler.Siparis.GetirDetayli(s.Id) is not { } detay)
                return;
            using var form = new SiparisDuzenleFormu(detay);
            if (form.ShowDialog(this) == DialogResult.OK)
                (MdiParent as AnaForm)?.SiparislerDegisti();
        });
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    public void Yenile() => Mesaj.Dene(this, () =>
    {
        PanoOzeti ozet = Servisler.Rapor.PanoOzetiGetir();
        KartlariCiz(ozet);

        Grafikler.GunlukSutunCiz(_tahsilatGrafigi, "Tahsilat",
            Servisler.Rapor.GunlukTahsilatlar(30).Select(g => (g.Tarih, g.Tutar)));
        Grafikler.HalkaCiz(_durumGrafigi, "Durum",
            Servisler.Rapor.DurumDagilimiGetir().Select(d => (d.DurumAdi, d.SiparisSayisi)));

        _grid.DataSource = Servisler.Siparis.AktifSiparisler()
            .Where(s => s.GecikmisMi || s.Durum == SiparisDurumu.Hazir)
            .OrderByDescending(s => s.GecikmisMi)
            .ThenBy(s => s.TahminiTeslimTarihi)
            .ToList();
        _gorunum.BestFitColumns();
    });

    private void KartlariCiz(PanoOzeti o)
    {
        _kartlar.SuspendLayout();
        _kartlar.Controls.Clear();
        _kartlar.Controls.Add(Kart("Aktif Sipariş", o.AktifSiparis.ToString(), Color.SteelBlue));
        _kartlar.Controls.Add(Kart("Teslime Hazır", o.TeslimeHazir.ToString(), Color.SeaGreen));
        _kartlar.Controls.Add(Kart("Geciken", o.Geciken.ToString(), o.Geciken > 0 ? Color.Firebrick : Color.Gray));
        _kartlar.Controls.Add(Kart("Bugün Gelen", o.BugunAlinan.ToString(), Color.MediumPurple));
        _kartlar.Controls.Add(Kart("Bugünkü Tahsilat", $"{o.BugunTahsilat:n0} ₺", Color.DarkCyan));
        _kartlar.Controls.Add(Kart("Bu Ay Tahsilat", $"{o.BuAyTahsilat:n0} ₺", Color.Teal));
        _kartlar.Controls.Add(Kart("Toplam Alacak", $"{o.ToplamAlacak:n0} ₺", Color.DarkOrange));
        _kartlar.Controls.Add(Kart("Müşteri", o.MusteriSayisi.ToString(), Color.SlateGray));
        _kartlar.ResumeLayout();
    }

    private Control Kart(string baslik, string deger, Color renk)
    {
        var panel = new PanelControl { Size = LogicalToDeviceUnits(new Size(150, 90)), Margin = new Padding(LogicalToDeviceUnits(5)) };
        panel.Appearance.BackColor = renk;
        panel.Appearance.Options.UseBackColor = true;
        panel.LookAndFeel.UseDefaultLookAndFeel = false;
        panel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        var degerEtiketi = new LabelControl { Text = deger, Location = new Point(LogicalToDeviceUnits(12), LogicalToDeviceUnits(14)) };
        degerEtiketi.Appearance.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        degerEtiketi.Appearance.ForeColor = Color.White;

        var baslikEtiketi = new LabelControl { Text = baslik, Location = new Point(LogicalToDeviceUnits(12), LogicalToDeviceUnits(60)) };
        baslikEtiketi.Appearance.Font = new Font("Segoe UI", 9.5f);
        baslikEtiketi.Appearance.ForeColor = Color.White;

        panel.Controls.Add(degerEtiketi);
        panel.Controls.Add(baslikEtiketi);
        return panel;
    }
}
