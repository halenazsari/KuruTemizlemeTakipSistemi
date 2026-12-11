using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Business.Indirim;
using KuruTemizleme.Business.Servisler;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Tanimlar;
using KuruTemizleme.UI.Formlar.YapayZeka;
using KuruTemizleme.UI.Uygulama;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Siparisler;

/// <summary>
/// Yeni sipariş oluşturma / mevcut siparişi düzenleme ekranı.
/// Üstte müşteri ve tarih bilgileri, ortada düzenlenebilir ürün tablosu,
/// altta canlı hesaplanan toplamlar ve indirim önerisi bulunur.
/// </summary>
public class SiparisDuzenleFormu : XtraForm
{
    private static readonly string[] SikUrunler =
    {
        "Gömlek", "Pantolon", "Ceket", "Takım elbise", "Elbise", "Etek", "Kazak", "Mont", "Kaban",
        "Trençkot", "Abiye", "Gelinlik", "Kravat", "Yorgan", "Battaniye", "Perde", "Halı", "Nevresim"
    };

    private readonly Siparis _siparis;
    private readonly bool _saltOkunur;
    private readonly BindingList<SiparisKalemi> _kalemler;
    private List<HizmetTuru> _hizmetler = new();

    private readonly SearchLookUpEdit _musteri = new();
    private readonly LookUpEdit _personel = new();
    private readonly DateEdit _teslimAlma = new();
    private readonly DateEdit _tahminiTeslim = new();
    private readonly TextEdit _aciklama = new();
    private readonly LabelControl _musteriNotu = new();
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;
    private readonly SpinEdit _indirim = Kontroller.SayiKutusu(0, 1_000_000, ondalikli: true);
    private readonly LabelControl _indirimAciklamasi = new();
    private readonly LabelControl _araToplam = new(), _toplam = new(), _odenen = new(), _kalan = new();
    private bool _tarihElleDegisti;

    /// <param name="siparis">null ise yeni sipariş oluşturulur.</param>
    public SiparisDuzenleFormu(Siparis? siparis)
    {
        _siparis = siparis ?? new Siparis { TeslimAlmaTarihi = DateTime.Now, TahminiTeslimTarihi = DateTime.Today.AddDays(2) };
        _saltOkunur = !_siparis.AktifMi;
        _kalemler = new BindingList<SiparisKalemi>(_siparis.Kalemler.ToList());

        Text = _siparis.YeniKayitMi ? "Yeni Sipariş"
             : _saltOkunur ? $"Sipariş {_siparis.SiparisNo} ({_siparis.Durum.GorunenAd()} - yalnızca görüntüleme)"
             : $"Sipariş Düzenle - {_siparis.SiparisNo}";
        Size = new Size(1000, 680);
        MinimumSize = new Size(850, 560);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        _gorunum = new GridView(_grid);
        _grid.MainView = _gorunum;

        Controls.Add(UrunBolumuOlustur());
        Controls.Add(UstBolumOlustur());
        Controls.Add(AltBolumOlustur());
    }

    // ------------------------------------------------------------------ Yerleşim

    private Control UstBolumOlustur()
    {
        var grup = new GroupControl { Text = "Sipariş Bilgileri", Dock = DockStyle.Top, Height = 150 };
        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4, Padding = new Padding(6) };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        for (int i = 0; i < 4; i++)
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        // Müşteri: arama yapılabilen açılır liste + hızlı müşteri ekleme
        _musteri.Properties.DisplayMember = nameof(Musteri.GorunenAd);
        _musteri.Properties.ValueMember = nameof(Musteri.Id);
        _musteri.Properties.NullText = "Müşteri arayın veya seçin...";
        var musteriGorunumu = (GridView)_musteri.Properties.PopupView;
        musteriGorunumu.Columns.AddVisible(nameof(Musteri.AdSoyad), "Ad Soyad");
        musteriGorunumu.Columns.AddVisible(nameof(Musteri.Telefon), "Telefon");
        musteriGorunumu.Columns.AddVisible(nameof(Musteri.Notlar), "Notlar");
        _musteri.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Plus) { ToolTip = "Yeni müşteri ekle" });
        _musteri.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Plus) YeniMusteri();
        };
        _musteri.EditValueChanged += (_, _) => MusteriDegisti();

        _personel.Properties.DisplayMember = nameof(Personel.AdSoyad);
        _personel.Properties.ValueMember = nameof(Personel.Id);
        _personel.Properties.NullText = "(Seçilmedi)";
        _personel.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.AdSoyad), "Personel"));
        _personel.Properties.AllowNullInput = DefaultBoolean.True;

        _teslimAlma.Properties.CalendarTimeEditing = DefaultBoolean.True;
        _teslimAlma.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        _teslimAlma.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        _teslimAlma.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
        _teslimAlma.Properties.EditFormat.FormatType = FormatType.DateTime;
        _tahminiTeslim.EditValueChanged += (_, _) => _tarihElleDegisti = _tahminiTeslim.ContainsFocus;

        _aciklama.Properties.MaxLength = 500;
        _musteriNotu.Appearance.ForeColor = Color.DarkOrange;
        _musteriNotu.AutoSizeMode = LabelAutoSizeMode.None;
        _musteriNotu.Dock = DockStyle.Fill;

        void Ekle(string etiket, Control kontrol, int sutun, int satir, int yayilim = 1)
        {
            tablo.Controls.Add(new LabelControl { Text = etiket, Padding = new Padding(0, 4, 0, 0) }, sutun, satir);
            kontrol.Dock = DockStyle.Fill;
            tablo.Controls.Add(kontrol, sutun + 1, satir);
            if (yayilim > 1) tablo.SetColumnSpan(kontrol, yayilim);
        }

        Ekle("Müşteri *", _musteri, 0, 0);
        Ekle("Teslim alan", _personel, 2, 0);
        Ekle("Teslim alma", _teslimAlma, 0, 1);
        Ekle("Tahmini teslim *", _tahminiTeslim, 2, 1);
        Ekle("Açıklama", _aciklama, 0, 2, 3);
        Ekle("Müşteri notu", _musteriNotu, 0, 3, 3);

        grup.Controls.Add(tablo);
        return grup;
    }

    private Control UrunBolumuOlustur()
    {
        var grup = new GroupControl { Text = "Ürünler", Dock = DockStyle.Fill };
        var arac = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };

        SimpleButton Dugme(string metin, string ikon, Action islem)
        {
            var d = new SimpleButton { Text = metin, AutoSize = true, Enabled = !_saltOkunur };
            d.ImageOptions.ImageUri.Uri = ikon + ";Size16x16";
            d.Click += (_, _) => islem();
            arac.Controls.Add(d);
            return d;
        }

        Dugme("Ürün Ekle", "Add", UrunEkle);
        Dugme("Seçili Ürünü Sil", "Delete", UrunSil);
        var yz = Dugme("Leke Tavsiyesi (Yapay Zekâ)", "Lightbulb", LekeTavsiyesi);
        yz.Enabled = true;      // salt okunur siparişte de tavsiye alınabilir

        IzgaraAyarla();
        grup.Controls.Add(_grid);
        grup.Controls.Add(arac);
        return grup;
    }

    private void IzgaraAyarla()
    {
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowFooter = true;
        _gorunum.OptionsView.NewItemRowPosition = NewItemRowPosition.None;
        _gorunum.OptionsBehavior.Editable = !_saltOkunur;
        _gorunum.OptionsCustomization.AllowSort = false;
        _gorunum.OptionsCustomization.AllowGroup = false;

        // Hizmet seçimi: açılır liste
        var hizmetSecimi = new RepositoryItemLookUpEdit
        {
            DisplayMember = nameof(HizmetTuru.Ad),
            ValueMember = nameof(HizmetTuru.Id),
            NullText = "Hizmet seçin...",
            DropDownRows = 14
        };
        hizmetSecimi.Columns.Add(new LookUpColumnInfo(nameof(HizmetTuru.Ad), "Hizmet"));
        hizmetSecimi.Columns.Add(new LookUpColumnInfo(nameof(HizmetTuru.Kategori), "Kategori"));
        hizmetSecimi.Columns.Add(new LookUpColumnInfo(nameof(HizmetTuru.BirimFiyat), "Fiyat")
        {
            FormatType = FormatType.Numeric,
            FormatString = "n2"
        });

        var urunSecimi = new RepositoryItemComboBox();
        urunSecimi.Items.AddRange(SikUrunler);

        var adet = new RepositoryItemSpinEdit { MinValue = 1, MaxValue = 999, IsFloatValue = false };
        var fiyat = new RepositoryItemSpinEdit { MinValue = 0, MaxValue = 100_000, IsFloatValue = true, Increment = 10 };
        // Sayı değişir değişmez toplamlar güncellensin
        adet.EditValueChanged += (_, _) => _gorunum.PostEditor();
        fiyat.EditValueChanged += (_, _) => _gorunum.PostEditor();
        hizmetSecimi.EditValueChanged += (_, _) => _gorunum.PostEditor();

        _grid.RepositoryItems.AddRange(new RepositoryItem[] { hizmetSecimi, urunSecimi, adet, fiyat });

        var hizmet = GridYardimcisi.Sutun(_gorunum, nameof(SiparisKalemi.HizmetTuruId), "Hizmet *", 220);
        hizmet.ColumnEdit = hizmetSecimi;
        GridYardimcisi.Sutun(_gorunum, nameof(SiparisKalemi.UrunAdi), "Ürün *", 120).ColumnEdit = urunSecimi;
        GridYardimcisi.Sutun(_gorunum, nameof(SiparisKalemi.Renk), "Renk", 80);
        GridYardimcisi.Sutun(_gorunum, nameof(SiparisKalemi.LekeNotu), "Leke / Not", 200);
        GridYardimcisi.Sutun(_gorunum, nameof(SiparisKalemi.Adet), "Adet", 60).ColumnEdit = adet;
        GridYardimcisi.ParaSutunu(_gorunum, nameof(SiparisKalemi.BirimFiyat), "Birim Fiyat", toplam: false).ColumnEdit = fiyat;
        var tutar = GridYardimcisi.ParaSutunu(_gorunum, nameof(SiparisKalemi.Tutar), "Tutar");
        tutar.OptionsColumn.AllowEdit = false;
        tutar.OptionsColumn.AllowFocus = false;

        _gorunum.CellValueChanged += (_, e) =>
        {
            if (e.Column.FieldName == nameof(SiparisKalemi.HizmetTuruId))
                HizmetSecildi(_gorunum.GetRow(e.RowHandle) as SiparisKalemi);
            ToplamlariGuncelle();
        };

        _grid.DataSource = _kalemler;
    }

    private Control AltBolumOlustur()
    {
        var panel = new PanelControl { Dock = DockStyle.Bottom, Height = 120 };
        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 3, Padding = new Padding(8) };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        for (int i = 0; i < 3; i++)
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

        LabelControl Etiket(string metin) => new() { Text = metin, Padding = new Padding(0, 6, 0, 0) };
        foreach (var l in new[] { _araToplam, _toplam, _odenen, _kalan })
            l.Padding = new Padding(0, 6, 0, 0);
        _toplam.Appearance.Font = new Font(Font.FontFamily, 11, FontStyle.Bold);
        _kalan.Appearance.Font = new Font(Font.FontFamily, 9, FontStyle.Bold);
        _indirimAciklamasi.Padding = new Padding(4, 6, 0, 0);
        _indirimAciklamasi.Appearance.ForeColor = Color.SeaGreen;

        _indirim.Dock = DockStyle.Fill;
        _indirim.Enabled = !_saltOkunur;
        _indirim.EditValueChanged += (_, _) =>
        {
            if (_indirim.ContainsFocus) _indirimAciklamasi.Text = _indirim.Value > 0 ? "Elle girilen indirim" : "";
            ToplamlariGuncelle();
        };
        var oner = new SimpleButton { Text = "İndirim Öner", Dock = DockStyle.Fill, Enabled = !_saltOkunur };
        oner.Click += (_, _) => IndirimOner();

        tablo.Controls.Add(Etiket("Ara toplam:"), 0, 0);
        tablo.Controls.Add(_araToplam, 1, 0);
        tablo.Controls.Add(Etiket("İndirim (₺):"), 0, 1);
        tablo.Controls.Add(_indirim, 1, 1);
        tablo.Controls.Add(oner, 2, 1);
        tablo.Controls.Add(_indirimAciklamasi, 3, 1);
        tablo.Controls.Add(Etiket("TOPLAM:"), 0, 2);
        tablo.Controls.Add(_toplam, 1, 2);
        tablo.Controls.Add(Etiket("Ödenen:"), 2, 0);
        tablo.Controls.Add(_odenen, 3, 0);
        tablo.Controls.Add(Etiket("Kalan:"), 2, 2);
        tablo.Controls.Add(_kalan, 3, 2);

        var kaydet = new SimpleButton { Text = "Kaydet", Dock = DockStyle.Fill, Enabled = !_saltOkunur };
        kaydet.ImageOptions.ImageUri.Uri = "Save;Size16x16";
        kaydet.Click += (_, _) => Kaydet();
        var kapat = new SimpleButton { Text = _saltOkunur ? "Kapat" : "Vazgeç", Dock = DockStyle.Fill, DialogResult = DialogResult.Cancel };
        tablo.Controls.Add(kaydet, 5, 1);
        tablo.Controls.Add(kapat, 5, 2);
        CancelButton = kapat;

        panel.Controls.Add(tablo);
        return panel;
    }

    // ------------------------------------------------------------------ Veri

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Mesaj.Dene(this, ListeleriYukle);

        _musteri.EditValue = _siparis.MusteriId > 0 ? _siparis.MusteriId : null;
        _personel.EditValue = _siparis.PersonelId;
        _teslimAlma.DateTime = _siparis.TeslimAlmaTarihi;
        _tahminiTeslim.DateTime = _siparis.TahminiTeslimTarihi;
        _aciklama.Text = _siparis.Aciklama;
        _indirim.Value = _siparis.IndirimTutari;
        _indirimAciklamasi.Text = _siparis.IndirimAciklamasi;
        _tarihElleDegisti = !_siparis.YeniKayitMi;

        foreach (Control c in new Control[] { _musteri, _personel, _teslimAlma, _tahminiTeslim, _aciklama })
            c.Enabled = !_saltOkunur;

        if (_siparis.YeniKayitMi)
            UrunEkle();
        ToplamlariGuncelle();
    }

    private void ListeleriYukle()
    {
        // Pasif hizmetler yeni ürünlerde seçilemez ama eski ürünlerde adı görünmeye devam eder
        var kullanilan = _kalemler.Select(k => k.HizmetTuruId).ToHashSet();
        _hizmetler = Servisler.HizmetTuru.GetirTumu().Where(h => h.Aktif || kullanilan.Contains(h.Id)).ToList();
        ((RepositoryItemLookUpEdit)_gorunum.Columns[nameof(SiparisKalemi.HizmetTuruId)].ColumnEdit).DataSource = _hizmetler;

        _musteri.Properties.DataSource = Servisler.Musteri.GetirTumu();

        var personeller = Servisler.Personel.GetirTumu()
            .Where(p => p.Aktif || p.Id == _siparis.PersonelId).ToList();
        _personel.Properties.DataSource = personeller;
    }

    private void MusteriDegisti()
    {
        var musteri = _musteri.GetSelectedDataRow() as Musteri;
        _musteriNotu.Text = string.IsNullOrWhiteSpace(musteri?.Notlar) ? "" : "⚠ " + musteri.Notlar;
    }

    private void YeniMusteri()
    {
        using var form = new MusteriDuzenleFormu(new Musteri());
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        _musteri.Properties.DataSource = Servisler.Musteri.GetirTumu();
        _musteri.EditValue = form.KaydedilenMusteri.Id;
    }

    private void UrunEkle()
    {
        _gorunum.CloseEditor();
        _kalemler.Add(new SiparisKalemi { Adet = 1 });
        _gorunum.FocusedRowHandle = _gorunum.GetRowHandle(_kalemler.Count - 1);
        _gorunum.FocusedColumn = _gorunum.Columns[nameof(SiparisKalemi.HizmetTuruId)];
        _grid.Focus();
        _gorunum.ShowEditor();
    }

    private void UrunSil()
    {
        if (_gorunum.GetFocusedRow() is not SiparisKalemi kalem)
            return;
        _gorunum.CloseEditor();
        _kalemler.Remove(kalem);
        ToplamlariGuncelle();
    }

    /// <summary>Hizmet seçilince birim fiyat ve tahmini teslim tarihi otomatik dolar.</summary>
    private void HizmetSecildi(SiparisKalemi? kalem)
    {
        if (kalem == null)
            return;
        HizmetTuru? hizmet = _hizmetler.FirstOrDefault(h => h.Id == kalem.HizmetTuruId);
        kalem.HizmetTuru = hizmet;
        if (hizmet == null)
            return;

        kalem.BirimFiyat = hizmet.BirimFiyat;
        if (string.IsNullOrWhiteSpace(kalem.UrunAdi))
            kalem.UrunAdi = UrunAdiTahmin(hizmet.Ad);
        _gorunum.RefreshData();

        if (!_tarihElleDegisti)
        {
            var secilenler = _kalemler.Select(k => _hizmetler.FirstOrDefault(h => h.Id == k.HizmetTuruId)).OfType<HizmetTuru>();
            _tahminiTeslim.DateTime = SiparisServisi.TahminiTeslimHesapla(_teslimAlma.DateTime, secilenler);
        }
    }

    private static string UrunAdiTahmin(string hizmetAdi) =>
        SikUrunler.FirstOrDefault(u => hizmetAdi.Contains(u, StringComparison.CurrentCultureIgnoreCase)) ?? "";

    /// <summary>Formdaki bilgileri sipariş nesnesine aktarır.</summary>
    private Siparis FormdanOku()
    {
        _gorunum.CloseEditor();
        _gorunum.UpdateCurrentRow();

        _siparis.MusteriId = _musteri.EditValue is int musteriId ? musteriId : 0;
        _siparis.PersonelId = _personel.EditValue as int?;
        _siparis.TeslimAlmaTarihi = _teslimAlma.DateTime;
        _siparis.TahminiTeslimTarihi = _tahminiTeslim.DateTime;
        _siparis.Aciklama = string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text.Trim();
        _siparis.IndirimTutari = _indirim.Value;
        _siparis.IndirimAciklamasi = string.IsNullOrWhiteSpace(_indirimAciklamasi.Text) ? null : _indirimAciklamasi.Text;
        _siparis.Kalemler = _kalemler.ToList();
        return _siparis;
    }

    private void ToplamlariGuncelle()
    {
        decimal ara = _kalemler.Sum(k => k.Tutar);
        decimal toplam = Math.Max(0, ara - _indirim.Value);
        decimal kalan = Math.Max(0, toplam - _siparis.OdenenTutar);

        _araToplam.Text = $"{ara:n2} ₺";
        _toplam.Text = $"{toplam:n2} ₺";
        _odenen.Text = $"{_siparis.OdenenTutar:n2} ₺";
        _kalan.Text = $"{kalan:n2} ₺";
        _kalan.Appearance.ForeColor = kalan > 0 ? Color.Firebrick : Color.SeaGreen;
    }

    private void IndirimOner()
    {
        Siparis s = FormdanOku();
        IndirimSonucu sonuc = Servisler.Siparis.IndirimOner(s);
        if (sonuc.Tutar <= 0)
        {
            Mesaj.Bilgi(this, "Bu sipariş için uygulanabilecek bir indirim yok." + Environment.NewLine +
                              "(Sadakat: 5+ sipariş → %10, Toptan: 10+ parça → %5)");
            return;
        }
        _indirim.Value = sonuc.Tutar;
        _indirimAciklamasi.Text = sonuc.Aciklama;
        ToplamlariGuncelle();
    }

    private void LekeTavsiyesi()
    {
        _gorunum.CloseEditor();
        var kalem = _gorunum.GetFocusedRow() as SiparisKalemi;
        using var form = new LekeTavsiyesiFormu(kalem?.UrunAdi, kalem?.Renk, kalem?.LekeNotu);
        form.ShowDialog(this);
    }

    private void Kaydet()
    {
        Siparis s = FormdanOku();
        bool yeni = s.YeniKayitMi;
        if (!Mesaj.Dene(this, () => Servisler.Siparis.Kaydet(s)))
            return;

        if (yeni)
        {
            Mesaj.Bilgi(this, $"Sipariş kaydedildi.{Environment.NewLine}Sipariş numarası: {s.SiparisNo}");
            Siparis? kayitli = Servisler.Siparis.GetirDetayli(s.Id);
            if (kayitli != null && Mesaj.Onay(this, "Şimdi ödeme (veya kapora) alınsın mı?"))
            {
                using var odeme = new OdemeFormu(kayitli);
                odeme.ShowDialog(this);
            }
        }
        DialogResult = DialogResult.OK;
    }
}
