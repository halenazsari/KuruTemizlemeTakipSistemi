using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Temel;
using KuruTemizleme.UI.Formlar.YapayZeka;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Siparisler;

/// <summary>
/// Sipariş listesi: tarih/durum filtresi, ana-detay görünüm (ürünler ve ödemeler),
/// renkli durum gösterimi, durum ilerletme, ödeme alma ve yapay zekâ ile müşteri mesajı.
/// </summary>
public class SiparisListeFormu : ListeFormu<Siparis>
{
    private const string KalemIliskisi = "Ürünler";
    private const string OdemeIliskisi = "Ödemeler";

    private readonly DateEdit _baslangic = new();
    private readonly DateEdit _bitis = new();
    private readonly ImageComboBoxEdit _durum = Kontroller.EnumCombo<SiparisDurumu>();
    private readonly CheckEdit _sadeceAktif = new() { Text = "Yalnızca aktif siparişler", Checked = true };
    private GridView _kalemGorunumu = null!;
    private GridView _odemeGorunumu = null!;

    public SiparisListeFormu() : base("Siparişler")
    {
        DugmeEkle("Durumu İlerlet", "Next", DurumuIlerlet);
        DugmeEkle("Ödeme Al", "Currency", OdemeAl);
        DugmeEkle("İptal Et", "Cancel", IptalEt);
        DugmeEkle("Müşteri Mesajı (YZ)", "Mail", MusteriMesaji);

        FiltreCubuguOlustur();
        AnaDetayAyarla();
        Gorunum.RowStyle += SatirRengi;
    }

    protected override string DosyaOneki => "Siparisler";

    private void FiltreCubuguOlustur()
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6, 6, 6, 0) };

        _baslangic.EditValue = DateTime.Today.AddDays(-30);
        _bitis.EditValue = DateTime.Today;
        _baslangic.Width = _bitis.Width = 110;

        _durum.Properties.Items.Insert(0, new ImageComboBoxItem("(Tümü)", null));
        _durum.SelectedIndex = 0;
        _durum.Width = 130;
        _sadeceAktif.AutoSizeInLayoutControl = true;
        _sadeceAktif.Width = 180;

        var uygula = new SimpleButton { Text = "Listele", AutoSize = true };
        uygula.Click += (_, _) => Yenile();
        _sadeceAktif.CheckedChanged += (_, _) => Yenile();

        panel.Controls.AddRange(new Control[]
        {
            Etiket("Teslim alma:"), _baslangic, Etiket("-"), _bitis,
            Etiket("Durum:"), _durum, _sadeceAktif, uygula
        });
        Controls.Add(panel);
    }

    private static LabelControl Etiket(string metin) =>
        new() { Text = metin, Padding = new Padding(4, 4, 0, 0) };

    /// <summary>Her siparişin altında açılan "Ürünler" ve "Ödemeler" alt tabloları.</summary>
    private void AnaDetayAyarla()
    {
        _kalemGorunumu = new GridView(Grid);
        GridYardimcisi.ListeAyarla(_kalemGorunumu, grupPaneli: false);
        _kalemGorunumu.OptionsFind.AlwaysVisible = false;
        GridYardimcisi.Sutun(_kalemGorunumu, nameof(SiparisKalemi.HizmetAdi), "Hizmet");
        GridYardimcisi.Sutun(_kalemGorunumu, nameof(SiparisKalemi.UrunAdi), "Ürün");
        GridYardimcisi.Sutun(_kalemGorunumu, nameof(SiparisKalemi.Renk), "Renk");
        GridYardimcisi.Sutun(_kalemGorunumu, nameof(SiparisKalemi.LekeNotu), "Leke / Not");
        GridYardimcisi.Sutun(_kalemGorunumu, nameof(SiparisKalemi.Adet), "Adet");
        GridYardimcisi.ParaSutunu(_kalemGorunumu, nameof(SiparisKalemi.BirimFiyat), "Birim Fiyat", toplam: false);
        GridYardimcisi.ParaSutunu(_kalemGorunumu, nameof(SiparisKalemi.Tutar), "Tutar");

        _odemeGorunumu = new GridView(Grid);
        GridYardimcisi.ListeAyarla(_odemeGorunumu, grupPaneli: false);
        GridYardimcisi.EnumAdlariniGoster(_odemeGorunumu);
        _odemeGorunumu.OptionsFind.AlwaysVisible = false;
        GridYardimcisi.TarihSutunu(_odemeGorunumu, nameof(Odeme.OdemeTarihi), "Tarih", saatli: true);
        GridYardimcisi.Sutun(_odemeGorunumu, nameof(Odeme.OdemeTuru), "Ödeme Türü");
        GridYardimcisi.ParaSutunu(_odemeGorunumu, nameof(Odeme.Tutar), "Tutar");
        GridYardimcisi.Sutun(_odemeGorunumu, nameof(Odeme.Aciklama), "Açıklama");

        Grid.LevelTree.Nodes.Add(KalemIliskisi, _kalemGorunumu);
        Grid.LevelTree.Nodes.Add(OdemeIliskisi, _odemeGorunumu);

        Grid.ShowOnlyPredefinedDetails = true;
        Gorunum.OptionsDetail.EnableMasterViewMode = true;
        Gorunum.MasterRowGetRelationCount += (_, e) => e.RelationCount = 2;
        Gorunum.MasterRowGetRelationName += (_, e) => e.RelationName = e.RelationIndex == 0 ? KalemIliskisi : OdemeIliskisi;
        Gorunum.MasterRowGetRelationDisplayCaption += (_, e) => e.RelationName = e.RelationIndex == 0 ? KalemIliskisi : OdemeIliskisi;
        Gorunum.MasterRowEmpty += (_, e) =>
        {
            var s = Gorunum.GetRow(e.RowHandle) as Siparis;
            e.IsEmpty = s == null || (e.RelationIndex == 0 ? s.Kalemler.Count == 0 : s.Odemeler.Count == 0);
        };
        Gorunum.MasterRowGetChildList += (_, e) =>
        {
            if (Gorunum.GetRow(e.RowHandle) is Siparis s)
                e.ChildList = e.RelationIndex == 0 ? s.Kalemler.ToList() : s.Odemeler.OrderBy(o => o.OdemeTarihi).ToList();
        };
    }

    protected override void SutunlariOlustur()
    {
        GridYardimcisi.Sutun(Gorunum, nameof(Siparis.SiparisNo), "Sipariş No");
        GridYardimcisi.Sutun(Gorunum, nameof(Siparis.MusteriAdi), "Müşteri");
        GridYardimcisi.TarihSutunu(Gorunum, nameof(Siparis.TeslimAlmaTarihi), "Teslim Alma", saatli: true);
        GridYardimcisi.TarihSutunu(Gorunum, nameof(Siparis.TahminiTeslimTarihi), "Tahmini Teslim");
        GridYardimcisi.Sutun(Gorunum, nameof(Siparis.Durum), "Durum");
        GridYardimcisi.Sutun(Gorunum, nameof(Siparis.ToplamAdet), "Parça").Summary.Add(SummaryItemType.Sum, nameof(Siparis.ToplamAdet), "{0}");
        GridYardimcisi.ParaSutunu(Gorunum, nameof(Siparis.ToplamTutar), "Toplam");
        GridYardimcisi.ParaSutunu(Gorunum, nameof(Siparis.OdenenTutar), "Ödenen");
        GridYardimcisi.ParaSutunu(Gorunum, nameof(Siparis.KalanTutar), "Kalan");
        GridYardimcisi.Sutun(Gorunum, "Personel.AdSoyad", "Teslim Alan");
        GridYardimcisi.Sutun(Gorunum, nameof(Siparis.Aciklama), "Açıklama");

        Gorunum.Columns[nameof(Siparis.SiparisNo)].Summary.Add(SummaryItemType.Count, nameof(Siparis.SiparisNo), "{0} sipariş");
        Gorunum.GroupSummary.Add(SummaryItemType.Sum, nameof(Siparis.ToplamTutar), null, "Toplam: {0:n2} ₺");
    }

    protected override List<Siparis> VerileriGetir()
    {
        SiparisDurumu? durum = _durum.EditValue as SiparisDurumu?;
        List<Siparis> liste = Servisler.Siparis.Listele(_baslangic.EditValue as DateTime?, _bitis.EditValue as DateTime?, durum);
        return _sadeceAktif.Checked && durum == null ? liste.Where(s => s.AktifMi).ToList() : liste;
    }

    /// <summary>Geciken siparişler kırmızı, hazır olanlar yeşil, kapanmış olanlar soluk gösterilir.</summary>
    private void SatirRengi(object? sender, RowStyleEventArgs e)
    {
        if (Gorunum.GetRow(e.RowHandle) is not Siparis s)
            return;

        if (s.GecikmisMi)
        {
            e.Appearance.BackColor = Color.FromArgb(255, 220, 220);
            e.Appearance.ForeColor = Color.DarkRed;
        }
        else if (s.Durum == SiparisDurumu.Hazir)
        {
            e.Appearance.BackColor = Color.FromArgb(220, 245, 220);
            e.Appearance.ForeColor = Color.DarkGreen;
        }
        else if (!s.AktifMi)
        {
            e.Appearance.ForeColor = Color.Gray;
        }
    }

    protected override bool YeniKayitAc()
    {
        using var form = new SiparisDuzenleFormu(null);
        return SonucuIsle(form.ShowDialog(this));
    }

    protected override bool DuzenlemeAc(Siparis kayit)
    {
        Siparis? detay = Servisler.Siparis.GetirDetayli(kayit.Id);
        if (detay == null)
            return true;    // başka yerden silinmiş, listeyi yenile
        using var form = new SiparisDuzenleFormu(detay);
        return SonucuIsle(form.ShowDialog(this));
    }

    private bool SonucuIsle(DialogResult sonuc)
    {
        if (sonuc != DialogResult.OK)
            return false;
        (MdiParent as AnaForm)?.SiparislerDegisti();
        return true;
    }

    protected override void KayitSil(Siparis kayit) => Servisler.Siparis.Sil(kayit.Id);

    protected override string SilmeOnayMetni(Siparis kayit) =>
        $"{kayit.SiparisNo} numaralı sipariş tamamen silinsin mi?{Environment.NewLine}(Ödeme alınmışsa silinemez; iptal etmeyi kullanın.)";

    private Siparis? SeciliSiparis()
    {
        Siparis? s = Secili;
        if (s == null)
            Mesaj.Bilgi(this, "Lütfen önce listeden bir sipariş seçin.");
        return s;
    }

    private void Degisti()
    {
        if (MdiParent is AnaForm ana)
            ana.SiparislerDegisti();
        else
            Yenile();
    }

    private void DurumuIlerlet()
    {
        Siparis? s = SeciliSiparis();
        if (s == null) return;

        SiparisDurumu? sonraki = SiparisServisi.IzinVerilenDurumlar(s.Durum)
            .Cast<SiparisDurumu?>()
            .FirstOrDefault(d => d != SiparisDurumu.Iptal);
        if (sonraki == null)
        {
            Mesaj.Bilgi(this, $"Bu sipariş '{s.Durum.GorunenAd()}' durumunda; ilerletilecek aşama yok.");
            return;
        }

        // Teslimden önce ödeme tamamlanmalı: kullanıcıya ödeme ekranını aç
        if (sonraki == SiparisDurumu.TeslimEdildi && !s.OdendiMi)
        {
            if (!Mesaj.Onay(this, $"Siparişin {s.KalanTutar:n2} ₺ ödemesi kalmış. Şimdi ödeme alınsın mı?"))
                return;
            using var odeme = new OdemeFormu(s);
            if (odeme.ShowDialog(this) != DialogResult.OK)
                return;
        }

        if (!Mesaj.Onay(this, $"{s.SiparisNo}: '{s.Durum.GorunenAd()}' → '{sonraki.Value.GorunenAd()}' olarak değiştirilsin mi?"))
        {
            Degisti();
            return;
        }

        Mesaj.Dene(this, () => Servisler.Siparis.DurumDegistir(s.Id, sonraki.Value));
        Degisti();
    }

    private void IptalEt()
    {
        Siparis? s = SeciliSiparis();
        if (s == null) return;
        if (!Mesaj.Onay(this, $"{s.SiparisNo} numaralı sipariş iptal edilsin mi?"))
            return;
        if (Mesaj.Dene(this, () => Servisler.Siparis.DurumDegistir(s.Id, SiparisDurumu.Iptal)))
            Degisti();
    }

    private void OdemeAl()
    {
        Siparis? s = SeciliSiparis();
        if (s == null) return;
        if (s.OdendiMi)
        {
            Mesaj.Bilgi(this, "Bu siparişin ödemesi tamamlanmış.");
            return;
        }
        using var form = new OdemeFormu(s);
        if (form.ShowDialog(this) == DialogResult.OK)
            Degisti();
    }

    private void MusteriMesaji()
    {
        Siparis? s = SeciliSiparis();
        if (s == null) return;
        using var form = new MusteriMesajiFormu(s);
        form.ShowDialog(this);
    }
}
