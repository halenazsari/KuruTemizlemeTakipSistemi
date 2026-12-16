using System.ComponentModel;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar;
using KuruTemizleme.UI.Formlar.Raporlar;
using KuruTemizleme.UI.Formlar.Siparisler;
using KuruTemizleme.UI.Formlar.Tanimlar;
using KuruTemizleme.UI.Formlar.YapayZeka;
using KuruTemizleme.UI.Uygulama;
using static KuruTemizleme.UI.Tests.ArayuzOrtami;

namespace KuruTemizleme.UI.Tests;

/// <summary>
/// Her ekranın hatasız açıldığını, verileri gösterdiğini ve temel işlemlerin
/// (kaydet, ödeme al, dışa aktar) arayüz üzerinden çalıştığını doğrular.
/// </summary>
public class FormTestleri
{
    private static SimpleButton Dugme(Control form, string metin) =>
        Altlar<SimpleButton>(form).First(b => b.Text == metin);

    private static int SatirSayisi(GridControl grid) => grid.MainView.DataRowCount;

    [Fact]
    public void Ana_pencere_acilir_ve_tum_menu_ikonlari_yuklenir() => StaCalistir(() =>
    {
        FormuAc(new AnaForm(), form =>
        {
            RibbonControl ribbon = Altlar<RibbonControl>(form).Single();
            string[] menuler = { "Pano", "Yeni Sipariş", "Siparişler", "Müşteriler", "Hizmetler / Fiyatlar", "Personel", "Raporlar", "Akıllı Asistan" };
            var dugmeler = ribbon.Items.OfType<BarButtonItem>().Where(d => menuler.Contains(d.Caption)).ToList();

            Assert.Equal(menuler.Length, dugmeler.Select(d => d.Caption).Distinct().Count());
            Assert.All(dugmeler, d => Assert.True(d.ImageOptions.SvgImage != null, $"'{d.Caption}' düğmesinin ikonu yok"));
            Assert.Contains(form.MdiChildren, f => f is PanoFormu);   // açılışta pano açılır
        });
        HataMesajiYok();
    });

    [Fact]
    public void Ana_penceredeki_her_menu_dugmesi_ekrani_acar() => StaCalistir(() =>
    {
        FormuAc(new AnaForm(), form =>
        {
            form.Ac<SiparisListeFormu>();
            form.Ac<MusteriListeFormu>();
            form.Ac<HizmetListeFormu>();
            form.Ac<PersonelListeFormu>();
            form.Ac<RaporFormu>();
            form.Ac<YapayZekaFormu>();
            form.Ac<MusteriListeFormu>();   // ikinci kez açılınca yeni sekme açılmamalı
            Bekle();

            Assert.Equal(7, form.MdiChildren.Length);
        });
        HataMesajiYok();
    });

    [Fact]
    public void Pano_kartlari_grafikleri_ve_tabloyu_doldurur() => StaCalistir(() =>
    {
        FormuAc(new PanoFormu(), form =>
        {
            var grafikler = Altlar<ChartControl>(form).ToList();
            Assert.Equal(2, grafikler.Count);
            Assert.All(grafikler, g => Assert.True(g.Series.Count == 1 && g.Series[0].Points.Count > 0,
                $"'{g.Titles[0].Text}' grafiği boş"));
            Assert.Equal(30, grafikler[0].Series[0].Points.Count);   // son 30 gün

            int beklenen = Servisler.Siparis.AktifSiparisler().Count(s => s.GecikmisMi || s.Durum == SiparisDurumu.Hazir);
            Assert.Equal(beklenen, SatirSayisi(Altlar<GridControl>(form).Single()));

            // 8 özet kartı (2 etiketli renkli paneller)
            Assert.Equal(8, Altlar<PanelControl>(form).Count(p => p.Controls.OfType<LabelControl>().Count() == 2));
        });
        HataMesajiYok();
    });

    [Fact]
    public void Liste_ekranlari_veritabanindaki_tum_kayitlari_gosterir() => StaCalistir(() =>
    {
        FormuAc(new MusteriListeFormu(), f =>
            Assert.Equal(Servisler.Musteri.GetirTumu().Count, SatirSayisi(Altlar<GridControl>(f).First())));
        FormuAc(new HizmetListeFormu(), f =>
            Assert.Equal(Servisler.HizmetTuru.GetirTumu().Count, SatirSayisi(Altlar<GridControl>(f).First())));
        FormuAc(new PersonelListeFormu(), f =>
            Assert.Equal(Servisler.Personel.GetirTumu().Count, SatirSayisi(Altlar<GridControl>(f).First())));
        FormuAc(new SiparisListeFormu(), f =>
            Assert.True(SatirSayisi(Altlar<GridControl>(f).First()) > 0, "Sipariş listesi boş"));
        HataMesajiYok();
    });

    [Fact]
    public void Rapor_ekrani_tum_sekmeleri_doldurur() => StaCalistir(() =>
    {
        FormuAc(new RaporFormu(), form =>
        {
            Dugme(form, "Raporu Oluştur").PerformClick();
            Bekle();
            var gridler = Altlar<GridControl>(form).ToList();
            Assert.Equal(3, gridler.Count);
            Assert.All(gridler, g => Assert.True(SatirSayisi(g) > 0, $"{g.Name} raporu boş"));
        });
        HataMesajiYok();
    });

    [Fact]
    public void Musteri_formu_doldurulup_kaydedilir() => StaCalistir(() =>
    {
        var form = new MusteriDuzenleFormu(new Musteri());
        FormuAc(form, f =>
        {
            Alan<TextEdit>(f, "_ad").Text = "Arayüz";
            Alan<TextEdit>(f, "_soyad").Text = "Testi";
            Alan<TextEdit>(f, "_telefon").Text = "0500 999 88 77";
            Alan<TextEdit>(f, "_eposta").Text = "arayuz@ornek.com";
            Dugme(f, "Kaydet").PerformClick();

            Assert.Equal(DialogResult.OK, f.DialogResult);
        });
        HataMesajiYok();
        Musteri kayitli = Assert.Single(Servisler.Musteri.Ara("05009998877"));
        Assert.Equal("Arayüz Testi", kayitli.AdSoyad);
    });

    [Fact]
    public void Eksik_bilgiyle_kaydet_uyari_gosterir_ve_pencere_kapanmaz() => StaCalistir(() =>
    {
        FormuAc(new MusteriDuzenleFormu(new Musteri()), f =>
        {
            Dugme(f, "Kaydet").PerformClick();
            Assert.NotEqual(DialogResult.OK, f.DialogResult);
        });
        GosterilenMesaj uyari = Assert.Single(Mesajlar);
        Assert.Equal(MessageBoxIcon.Warning, uyari.Ikon);
        Assert.Contains("Ad", uyari.Metin);
    });

    [Fact]
    public void Diger_duzenleme_formlari_mevcut_kaydi_acar() => StaCalistir(() =>
    {
        HizmetTuru hizmet = Servisler.HizmetTuru.GetirTumu().First();
        Personel personel = Servisler.Personel.GetirTumu().First();
        FormuAc(new HizmetDuzenleFormu(hizmet), f => Assert.Equal("Hizmet Düzenle", f.Text));
        FormuAc(new PersonelDuzenleFormu(personel), f => Assert.Equal("Personel Düzenle", f.Text));
        HataMesajiYok();
    });

    [Fact]
    public void Yeni_siparis_formdan_kaydedilir() => StaCalistir(() =>
    {
        Musteri musteri = Servisler.Musteri.GetirTumu().First();
        HizmetTuru hizmet = Servisler.HizmetTuru.GetirAktifler().First();
        int onceki = Servisler.Siparis.Listele().Count;
        OnayCevabi = DialogResult.No;   // "Şimdi ödeme alınsın mı?" → Hayır

        FormuAc(new SiparisDuzenleFormu(null), f =>
        {
            Alan<SearchLookUpEdit>(f, "_musteri").EditValue = musteri.Id;
            SiparisKalemi kalem = Assert.Single(Alan<BindingList<SiparisKalemi>>(f, "_kalemler"));
            kalem.HizmetTuruId = hizmet.Id;
            kalem.UrunAdi = "Test Ceketi";
            kalem.Adet = 2;
            kalem.BirimFiyat = hizmet.BirimFiyat;
            Dugme(f, "Kaydet").PerformClick();

            Assert.Equal(DialogResult.OK, f.DialogResult);
        });

        HataMesajiYok();
        Assert.Contains(Mesajlar, m => m.Metin.Contains("Sipariş numarası"));
        Assert.Equal(onceki + 1, Servisler.Siparis.Listele().Count);
        Siparis son = Servisler.Siparis.Listele().OrderByDescending(s => s.Id).First();
        Assert.Equal(hizmet.BirimFiyat * 2, son.ToplamTutar);
    });

    [Fact]
    public void Mevcut_siparis_acilir_ve_odeme_formundan_odeme_alinir() => StaCalistir(() =>
    {
        Siparis siparis = Servisler.Siparis.AktifSiparisler().First(s => s.KalanTutar >= 10);
        Siparis detay = Servisler.Siparis.GetirDetayli(siparis.Id)!;

        FormuAc(new SiparisDuzenleFormu(detay), f =>
            Assert.Equal(detay.Kalemler.Count, Alan<BindingList<SiparisKalemi>>(f, "_kalemler").Count));

        FormuAc(new OdemeFormu(detay), f =>
        {
            Alan<CalcEdit>(f, "_tutar").Value = 10m;
            Dugme(f, "Ödemeyi Kaydet").PerformClick();
            Assert.Equal(DialogResult.OK, f.DialogResult);
        });

        HataMesajiYok();
        Assert.Equal(detay.OdenenTutar + 10m, Servisler.Siparis.GetirDetayli(siparis.Id)!.OdenenTutar);
    });

    [Fact]
    public void Yapay_zeka_ekranlari_ollama_kapaliyken_de_acilir() => StaCalistir(() =>
    {
        Siparis siparis = Servisler.Siparis.Listele().First();
        FormuAc(new YapayZekaFormu());
        FormuAc(new LekeTavsiyesiFormu("Gömlek", "Beyaz", "Kahve lekesi"));
        FormuAc(new MusteriMesajiFormu(Servisler.Siparis.GetirDetayli(siparis.Id)!));
        Assert.DoesNotContain(Mesajlar, m => m.Ikon == MessageBoxIcon.Error);
    });

    [Fact]
    public void Tablolar_excel_ve_pdf_olarak_disa_aktarilir() => StaCalistir(() =>
    {
        string klasor = Path.Combine(Path.GetTempPath(), "kt_aktarim_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(klasor);
        try
        {
            FormuAc(new SiparisListeFormu(), f =>
            {
                GridControl grid = Altlar<GridControl>(f).First();
                string xlsx = Path.Combine(klasor, "siparisler.xlsx");
                string pdf = Path.Combine(klasor, "siparisler.pdf");
                grid.ExportToXlsx(xlsx);
                grid.ExportToPdf(pdf);

                Assert.True(new FileInfo(xlsx).Length > 1000, "Excel dosyası oluşmadı");
                Assert.True(new FileInfo(pdf).Length > 1000, "PDF dosyası oluşmadı");
            });
        }
        finally
        {
            Directory.Delete(klasor, recursive: true);
        }
    });
}
