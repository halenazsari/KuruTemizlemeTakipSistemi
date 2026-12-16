# Arayüzün DevExpress ile Hazırlanması

Bu belge, Kuru Temizleme Takip Sistemi'nin arayüzünün DevExpress WinForms bileşenleriyle nasıl oluşturulduğunu adım adım anlatır. Her adımda hangi bileşenin neden seçildiği ve projedeki ilgili kod gösterilir.

Arayüz projesi: `src/KuruTemizleme.UI`

---

## 1. DevExpress'in projeye eklenmesi

**1.1. Kurulum.** DevExpress'in sitesinden **Unified Component Installer** indirildi ve DevExpress hesabıyla giriş yapılarak *WinForms Controls* deneme sürümü (v26.1) kuruldu. Kurulum, Visual Studio'ya DevExpress şablonlarını ve lisans bilgisini ekler.

**1.2. NuGet paketleri.** Arayüz projesine yalnızca kullanılan iki paket eklendi (`KuruTemizleme.UI.csproj`):

```xml
<PackageReference Include="DevExpress.Win.Grid" Version="26.1.7" />
<PackageReference Include="DevExpress.Win.Charts" Version="26.1.7" />
```

- `DevExpress.Win.Grid`: Izgara (GridControl), editörler, Ribbon, LayoutControl, mesaj kutuları ve temalar. Bu paket diğer temel DevExpress paketlerini (Utils, Data, Images…) kendiliğinden getirir.
- `DevExpress.Win.Charts`: Grafikler (ChartControl).

Projede `<UseWindowsForms>true</UseWindowsForms>` ve hedef çatı `net10.0-windows` olarak ayarlıdır.

> Derleme sırasında görülen `DX1000: For evaluation purposes only` uyarısı deneme sürümünden kaynaklanır, hata değildir.

---

## 2. Uygulamanın başlatılması: tema ve ekran ölçeği

`Program.cs` içinde, ilk pencere açılmadan önce DevExpress'e özgü iki ayar yapılır:

```csharp
ApplicationConfiguration.Initialize();
WindowsFormsSettings.SetDPIAware();                 // yüksek çözünürlüklü ekranlarda net görünüm
...
UserLookAndFeel.Default.SetSkinStyle(ayarlar.Tema); // tüm pencerelere "WXI" teması
Application.Run(new AnaForm());
```

- **`WindowsFormsSettings.SetDPIAware()`**: Windows'ta ekran ölçeği %125–%200 olsa bile yazıların ve ikonların bulanıklaşmamasını sağlar.
- **`UserLookAndFeel.Default.SetSkinStyle(...)`**: Tek satırla bütün DevExpress kontrollerine aynı görünümü (skin) uygular. Tema adı `appsettings.json` dosyasından okunur, varsayılanı Windows 11 tarzındaki **WXI** temasıdır.

---

## 3. Ana pencere: RibbonForm ve şerit menü

**Dosya:** `Formlar/AnaForm.cs`

Ana pencere, standart `Form` yerine **`RibbonForm`** sınıfından türetildi. Böylece pencere Office programlarındaki gibi üstte bir şerit menü (Ribbon) ve altta bir durum çubuğu taşır.

```csharp
public class AnaForm : RibbonForm
{
    public AnaForm()
    {
        IsMdiContainer = true;

        _ribbon = new RibbonControl
        {
            ShowApplicationButton = DefaultBoolean.False,
            RibbonStyle = RibbonControlStyle.Office2019
        };
        Ribbon = _ribbon;
        Controls.Add(_ribbon);

        var durumCubugu = new RibbonStatusBar { Ribbon = _ribbon };
        StatusBar = durumCubugu;
        Controls.Add(durumCubugu);
        ...
```

Ribbon üç katmandan oluşur:

| Katman | DevExpress sınıfı | Projedeki örnek |
|---|---|---|
| Sekme | `RibbonPage` | "Ana Sayfa", "Görünüm" |
| Grup | `RibbonPageGroup` | "İşlemler", "Tanımlar", "Raporlar", "Yapay Zekâ" |
| Düğme | `BarButtonItem` | "Pano", "Yeni Sipariş", "Müşteriler"… |

Aynı kodu sekiz kez yazmamak için düğmeler küçük bir yardımcı metotla eklenir:

```csharp
private void Dugme(RibbonPageGroup grup, string baslik, string ikon, Action islem)
{
    var dugme = new BarButtonItem(_ribbon.Manager, baslik) { RibbonStyle = RibbonItemStyles.Large };
    dugme.ImageOptions.SvgImage = Ikonlar.Svg(ikon);   // DevExpress'in hazır SVG ikonu
    dugme.ItemClick += (_, _) => islem();
    grup.ItemLinks.Add(dugme);
}

// Kullanım:
Dugme(tanimlar, "Müşteriler", "business objects/bo_customer.svg", () => Ac<MusteriListeFormu>());
```

**Durum çubuğu**, `BarStaticItem` öğeleriyle veritabanı dosyasının yolunu ve yapay zekâ bağlantısının durumunu ("hazır" / "kapalı") gösterir.

**Tema seçici:** "Görünüm" sekmesine **`SkinRibbonGalleryBarItem`** eklendi. Bu hazır bileşen, DevExpress'in bütün temalarını küçük resimleriyle listeler. Kullanıcı tıkladığı anda tüm program o temaya geçer, bunun için ek kod gerekmez.

---

## 4. Ekranların sekme olarak açılması: DocumentManager

Her modül (Pano, Siparişler, Müşteriler…) ayrı bir pencere yerine ana pencerenin içinde **sekme** olarak açılır. Bunu **`DocumentManager`** bileşeni ve **`TabbedView`** görünümü sağlar:

```csharp
var belgeYoneticisi = new DocumentManager { MdiParent = this, View = new TabbedView() };
((TabbedView)belgeYoneticisi.View).DocumentProperties.AllowClose = true;
```

Ana pencere `IsMdiContainer = true` olduğu için, `MdiParent` özelliği ayarlanan her form otomatik olarak yeni bir sekmeye yerleşir. Aynı ekranın iki kez açılmaması için generic bir metot yazıldı:

```csharp
public TForm Ac<TForm>() where TForm : Form, new()
{
    TForm? acik = MdiChildren.OfType<TForm>().FirstOrDefault();
    if (acik != null) { acik.Activate(); return acik; }   // zaten açıksa öne getir

    var form = new TForm { MdiParent = this };
    form.Show();
    return form;
}
```

---

## 5. Ortak liste ekranı: GridControl + kalıtım

**Dosyalar:** `Formlar/Temel/ListeFormu.cs`, `Yardimcilar/GridYardimcisi.cs`

Müşteriler, Personel, Hizmetler ve Siparişler ekranlarının hepsi aynı yapıdadır: üstte bir araç çubuğu, ortada bir tablo. Bu ortak yapı bir kez, **generic ve abstract** bir temel formda yazıldı:

```csharp
public abstract class ListeFormu<T> : XtraForm where T : BaseEntity
{
    protected GridControl Grid { get; }
    protected GridView Gorunum { get; }

    protected ListeFormu(string baslik)
    {
        Grid = new GridControl { Dock = DockStyle.Fill };
        Gorunum = new GridView(Grid);
        Grid.MainView = Gorunum;
        GridYardimcisi.ListeAyarla(Gorunum);
        ...
        DugmeEkle("Yeni", "Add", YeniEkle);
        DugmeEkle("Düzenle", "Edit", SeciliyiDuzenle);
        DugmeEkle("Sil", "Delete", SeciliyiSil);
        DugmeEkle("Yenile", "Refresh", Yenile);
        DugmeEkle("Excel", "ExportToXLSX", () => GridYardimcisi.ExcelAktar(Grid, DosyaOneki, this));
        DugmeEkle("PDF", "ExportToPDF", () => GridYardimcisi.PdfAktar(Grid, DosyaOneki, this));
        DugmeEkle("Yazdır", "Print", () => Grid.ShowRibbonPrintPreview());
    }

    protected abstract void SutunlariOlustur();
    protected abstract List<T> VerileriGetir();
    protected abstract bool YeniKayitAc();
    protected abstract bool DuzenlemeAc(T kayit);
    protected abstract void KayitSil(T kayit);
}
```

- **`XtraForm`**: DevExpress temasını alan form sınıfı. Projedeki bütün formlar bundan türer.
- **`GridControl`**: Tablonun kendisi. Veri `Grid.DataSource = liste;` satırıyla bağlanır.
- **`GridView`**: Tablonun nasıl görüneceğini ve davranacağını belirler.

### Izgaranın ortak ayarları

`GridYardimcisi.ListeAyarla` her listede aynı davranışı sağlar:

```csharp
gorunum.OptionsBehavior.Editable = false;            // listede doğrudan düzenleme yok
gorunum.OptionsView.ShowGroupPanel = true;           // sütun sürükleyerek gruplama
gorunum.OptionsView.EnableAppearanceEvenRow = true;  // satırlar sırayla renkli
gorunum.OptionsFind.AlwaysVisible = true;            // tablonun üstünde arama kutusu
gorunum.OptionsFind.FindNullPrompt = "Aramak için yazın...";
```

Bu birkaç satırla, ek kod yazmadan şunlar elde edildi:
- Tüm sütunlarda anlık **arama**
- Sütun başlığına tıklayarak **sıralama**, başlıktaki süzgeç simgesiyle **filtreleme**
- Sütunu üstteki alana sürükleyerek **gruplama**

Para sütunları sağa yaslanır, `n2` biçiminde gösterilir ve tablonun altında **toplamları** görünür:

```csharp
sutun.DisplayFormat.FormatType = FormatType.Numeric;
sutun.DisplayFormat.FormatString = "n2";
sutun.Summary.Add(SummaryItemType.Sum, alan, "{0:n2} ₺");
gorunum.OptionsView.ShowFooter = true;
```

Veritabanında `TeslimAlindi` olarak duran durum değerleri, tabloda `CustomColumnDisplayText` olayıyla "Teslim Alındı" şeklinde Türkçe gösterilir.

### Yeni bir liste ekranı eklemek

Temel form sayesinde bir liste ekranı yalnızca kendine özgü kısımları yazar. Müşteri listesinin tamamı (`Formlar/Tanimlar/MusteriListeFormu.cs`) şöyledir:

```csharp
public class MusteriListeFormu : ListeFormu<Musteri>
{
    public MusteriListeFormu() : base("Müşteriler") { }

    protected override void SutunlariOlustur()
    {
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Ad), "Ad");
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Soyad), "Soyad");
        GridYardimcisi.Sutun(Gorunum, nameof(Musteri.Telefon), "Telefon");
        ...
    }

    protected override List<Musteri> VerileriGetir() => Servisler.Musteri.GetirTumu();

    protected override bool YeniKayitAc()
    {
        using var form = new MusteriDuzenleFormu(new Musteri());
        return form.ShowDialog(this) == DialogResult.OK;
    }
    ...
}
```

Arama, filtre, Excel/PDF, yazdırma ve silme onayı temel formdan **miras** alınır.

---

## 6. Sipariş listesi: ana–detay (master–detail) tablo

**Dosya:** `Formlar/Siparisler/SiparisListeFormu.cs`

Sipariş listesinde her satırın solunda bir **+** işareti vardır. Tıklanınca siparişin altında iki alt tablo açılır: **Ürünler** ve **Ödemeler**. Bu, GridControl'ün ana–detay özelliğiyle yapıldı. Aynı GridControl'e iki ek `GridView` eklenir ve hangi satırın altında hangi listenin görüneceği olaylarla bildirilir:

```csharp
_kalemGorunumu = new GridView(Grid);
_odemeGorunumu = new GridView(Grid);
Grid.LevelTree.Nodes.Add("Ürünler", _kalemGorunumu);
Grid.LevelTree.Nodes.Add("Ödemeler", _odemeGorunumu);

Gorunum.OptionsDetail.EnableMasterViewMode = true;
Gorunum.MasterRowGetRelationCount += (_, e) => e.RelationCount = 2;
Gorunum.MasterRowGetChildList += (_, e) => { /* siparişin kalemleri veya ödemeleri */ };
```

Ayrıca:
- **`RowStyle`** olayıyla geciken siparişler kırmızı, teslime hazır olanlar yeşil gösterilir.
- Üstteki filtre çubuğunda tarih aralığı için **`DateEdit`**, durum için **`ImageComboBoxEdit`**, "yalnızca aktifler" için **`CheckEdit`** kullanılır.
- Araç çubuğuna "Durumu İlerlet", "Ödeme Al", "İptal Et" ve "Müşteri Mesajı (YZ)" düğmeleri eklenir.

---

## 7. Kayıt düzenleme formları: LayoutControl

**Dosyalar:** `Formlar/Temel/DuzenlemeFormu.cs` ve `Formlar/Tanimlar/*DuzenleFormu.cs`

Müşteri, personel ve hizmet ekleme/düzenleme pencereleri **`LayoutControl`** ile yerleştirildi. LayoutControl, her alanı etiketiyle birlikte otomatik hizalar ve pencere boyutu değişince yerleşimi kendisi ayarlar. Bu yüzden konum ve boyutları tek tek piksel olarak vermek gerekmez.

Ortak yapı yine generic bir temel formdadır:

```csharp
public abstract class DuzenlemeFormu<T> : XtraForm where T : BaseEntity
{
    protected LayoutControl Yerlesim { get; }

    protected TextEdit MetinAlani(string etiket, int enFazla)
    {
        var edit = new TextEdit();
        edit.Properties.MaxLength = enFazla;     // veritabanı alan uzunluğuyla aynı
        Yerlesim.Root.AddItem(etiket, edit);     // etiket + kutu tek satırda
        return edit;
    }
    // CokSatirliAlan (MemoEdit), OnayAlani (CheckEdit), EnumAlani (ImageComboBoxEdit), SayiAlani (SpinEdit)...
}
```

Alt sınıf yalnızca hangi alanların olacağını söyler (`MusteriDuzenleFormu.cs`):

```csharp
protected override void AlanlariOlustur()
{
    _ad      = MetinAlani("Ad *", 50);
    _soyad   = MetinAlani("Soyad *", 50);
    _telefon = MetinAlani("Telefon *", 20);
    _telefon.Properties.NullValuePrompt = "05XX XXX XX XX";   // kutu boşken görünen ipucu
    _eposta  = MetinAlani("E-posta", 100);
    _adres   = CokSatirliAlan("Adres", 250);
    _notlar  = CokSatirliAlan("Notlar", 500, 70);
}
```

"Kaydet"e basıldığında form, kutulardaki değerleri nesneye aktarır ve iş katmanına gönderir. Doğrulama hatası olursa (ör. telefon eksik) hatalar bir **`XtraMessageBox`** ile listelenir ve pencere kapanmaz.

---

## 8. Sipariş formu: gelişmiş editörler

**Dosya:** `Formlar/Siparisler/SiparisDuzenleFormu.cs`

Sipariş formu en kapsamlı ekrandır ve birçok DevExpress editörünü birlikte kullanır:

| Alan | Bileşen | Neden |
|---|---|---|
| Müşteri | **`SearchLookUpEdit`** | Açılır listede ad, telefon ve notlarla arama yapılabilir. Yanındaki **+** düğmesi (`EditorButton`) yeni müşteri ekler. |
| Teslim alan personel | **`LookUpEdit`** | Basit açılır liste. Boş bırakılabilir. |
| Tarihler | **`DateEdit`** | Takvimden seçim; teslim alma alanında saat de seçilebilir. |
| Ürünler | **`GridControl`** (düzenlenebilir) | Hizmet sütunu içinde açılır liste (`RepositoryItemLookUpEdit`), adet ve fiyat sütunları doğrudan tabloda değiştirilir. |
| İndirim | **`SpinEdit`** | Sayı kutusu, yukarı/aşağı oklarıyla. |
| Bölümler | **`GroupControl`** | "Sipariş Bilgileri" ve "Ürünler" başlıklı çerçeveler. |

Müşteri seçim kutusunun ayarı örnek olarak:

```csharp
_musteri.Properties.DisplayMember = nameof(Musteri.GorunenAd);
_musteri.Properties.ValueMember = nameof(Musteri.Id);
var musteriGorunumu = (GridView)_musteri.Properties.PopupView;
musteriGorunumu.Columns.AddVisible(nameof(Musteri.AdSoyad), "Ad Soyad");
musteriGorunumu.Columns.AddVisible(nameof(Musteri.Telefon), "Telefon");
_musteri.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Plus) { ToolTip = "Yeni müşteri ekle" });
```

Ürün tablosu değiştikçe ara toplam, indirim, toplam, ödenen ve kalan tutarlar anında güncellenir. "Leke Tavsiyesi (Yapay Zekâ)" düğmesi seçili ürünün leke bilgisini yapay zekâ asistanına gönderir.

Ödeme penceresinde (`OdemeFormu.cs`) tutar için **`CalcEdit`** (hesap makineli sayı kutusu), ödeme türü için **`RadioGroup`** kullanıldı.

---

## 9. Pano ve grafikler: ChartControl

**Dosyalar:** `Formlar/Raporlar/PanoFormu.cs`, `Yardimcilar/Grafikler.cs`

Program açılınca gelen Pano ekranı üç bölümden oluşur:

1. **Özet kartları:** Aktif sipariş, teslime hazır, geciken, bugünkü tahsilat… Her kart renkli bir **`PanelControl`** ve içinde iki **`LabelControl`**'dür.
2. **İki grafik (`ChartControl`):** Son 30 günün tahsilatı ve sipariş durumlarının dağılımı.
3. **"Dikkat Gerektiren Siparişler" tablosu:** **`GroupControl`** içinde bir GridControl.

Grafik oluşturma ortak bir yardımcıda toplandı:

```csharp
public static ChartControl Olustur(string baslik)
{
    var grafik = new ChartControl { Dock = DockStyle.Fill };
    grafik.Titles.Add(new ChartTitle { Text = baslik });
    return grafik;
}
```

Grafiğe veri, bir **`Series`** (seri) ve onun **`SeriesPoint`** (nokta) öğeleriyle verilir. Grafik türü `ViewType` ile seçilir:

```csharp
// Sütun grafik: her gün için tahsilat tutarı
var seri = new Series("Tahsilat", ViewType.Bar) { ArgumentScaleType = ScaleType.DateTime };
foreach (var (tarih, tutar) in veriler)
    seri.Points.Add(new SeriesPoint(tarih, (double)tutar));
seri.ToolTipPointPattern = "{A:dd.MM.yyyy}: {V:n2} ₺";   // fareyle üstüne gelince
grafik.Series.Add(seri);

// Halka grafik: her durumdaki sipariş sayısı
var seri = new Series("Durum", ViewType.Doughnut);
seri.Label.TextPattern = "{A}: {V}";                     // "Hazır: 3"
```

Rapor ekranında aynı yardımcıyla yatay çubuk grafik (`ViewType.Bar` + `Rotated = true`) çizilir.

Küçük ekranlarda grafiklerin ezilmemesi için pano kaydırılabilir yapıldı, kart boyutları da ekran ölçeğine göre büyütülür (`LogicalToDeviceUnits`).

---

## 10. Raporlar: sekmeler ve bölünmüş alan

**Dosya:** `Formlar/Raporlar/RaporFormu.cs`

- **`XtraTabControl`** ile üç sekme: *Hizmet Performansı*, *Müşteri Raporu*, *Sipariş Raporu*.
- Hizmet sekmesinde **`SplitContainerControl`** ile ekran ikiye bölündü: solda tablo, sağda grafik. Ortadaki çizgi sürüklenerek oranlar değiştirilebilir.
- Üstteki tarih aralığıyla rapor yeniden oluşturulur.

---

## 11. Dışa aktarma ve yazdırma

GridControl'ün hazır yöntemleri kullanıldı. Kullanıcı bir `SaveFileDialog` ile dosya yerini seçer:

```csharp
grid.ExportToXlsx(dosyaYolu);     // Excel
grid.ExportToPdf(dosyaYolu);      // PDF
grid.ShowRibbonPrintPreview();    // Ribbon'lu baskı önizleme penceresi
```

Tabloda o anda uygulanmış filtre, sıralama, gruplama ve toplamlar dosyaya da aynen yansır.

---

## 12. Mesaj kutuları: XtraMessageBox

**Dosya:** `Yardimcilar/Mesaj.cs`

Windows'un standart `MessageBox`'ı yerine temaya uyan **`XtraMessageBox`** kullanıldı. Tüm mesajlar tek bir sınıftan geçer:

```csharp
Mesaj.Bilgi(this, "Sipariş kaydedildi.");
Mesaj.Uyari(this, "Lütfen önce listeden bir kayıt seçin.");
if (Mesaj.Onay(this, "Bu müşteri silinsin mi?")) { ... }
Mesaj.Dene(this, () => Servisler.Musteri.Kaydet(m));   // hata olursa uygun mesajı gösterir
```

`Mesaj.Dene`, iş kuralı ve doğrulama hatalarını sarı **uyarı** olarak, beklenmeyen hataları kırmızı **hata** olarak gösterir. Böylece program hiçbir hatada kapanmaz.

---

## 13. İkonlar: DevExpress.Images

Menü ve düğme ikonları için resim dosyası eklenmedi. DevExpress'in kendi ikon kütüphanesi kullanıldı.

- **Ribbon düğmeleri**, her ölçekte net görünen **SVG** ikonlar kullanır (`Yardimcilar/Ikonlar.cs`):

  ```csharp
  ImageResourceCache.Default.GetSvgImage("svgimages/business objects/bo_customer.svg");
  ```

- **Araç çubuğu düğmeleri** için ikonun adı yazılır, DevExpress doğru boyuttaki resmi kendisi bulur:

  ```csharp
  dugme.ImageOptions.ImageUri.Uri = "Edit;Size16x16";
  ```

İkon adları, Visual Studio'da bir DevExpress düğmesinin özelliklerindeki **Image Picker / DX Image Gallery** penceresinden aranarak bulunabilir.

---

## 14. Yapay zekâ ekranları

**Klasör:** `Formlar/YapayZeka/`

- **Akıllı Asistan** (`YapayZekaFormu.cs`): Sohbet geçmişi için salt okunur bir **`MemoEdit`**, soru için **`TextEdit`**, gönder için **`SimpleButton`**.
- **Leke Tavsiyesi** paneli: Ürün ve kumaş için **`ComboBoxEdit`**, leke açıklaması için **`MemoEdit`**.
- **Müşteri Mesajı**: Mesaj türü için **`ImageComboBoxEdit`**.
- Yapay zekâ cevap üretirken ekranın donmaması için istekler `async/await` ile arka planda yapılır. Bu sırada **`MarqueeProgressBarControl`** (sürekli akan ilerleme çubuğu) gösterilir ve düğmeler geçici olarak kapatılır.

---

## 15. Neden Visual Studio tasarımcısı yerine kod?

Formlar, Visual Studio'nun sürükle-bırak tasarımcısıyla değil **kodla** oluşturuldu. Bu yüzden projede `Form1.Designer.cs` gibi dosyalar yoktur. Sebepler:

1. **Tekrarı önlemek (kalıtım):** Dört liste ekranı ve üç düzenleme ekranı ortak temel formlardan (`ListeFormu<T>`, `DuzenlemeFormu<T>`) türetildi. Tasarımcıda her ekranı ayrı ayrı çizmek ve aynı ayarları her birinde tekrar yapmak gerekirdi.
2. **Tutarlılık:** Izgara ayarları, para biçimi ve düğmeler tek bir yerde (`GridYardimcisi`) tanımlandığı için bütün ekranlar aynı görünür ve davranır.
3. **Okunabilirlik ve Git geçmişi:** Tasarımcının ürettiği uzun ve otomatik kod yerine kısa, açıklamalı kod oluştu. Git'te bir ekranda neyin değiştiği kolayca görülür.

Aynı DevExpress bileşenleri tasarımcıyla da kullanılabilir. Tasarımcıda bir bileşeni forma sürüklemek, kodda `new GridControl()` yazıp `Controls.Add(...)` ile forma eklemekle aynı işi yapar.

---

## 16. Arayüzün test edilmesi

`tests/KuruTemizleme.UI.Tests` projesi formları gerçekten açarak arayüzü otomatik test eder (12 test):
- Ana pencere ve 8 menü ikonunun yüklenmesi
- Panodaki kartların, grafiklerin ve tablonun dolması
- Liste ve rapor ekranlarının kayıtları göstermesi
- Müşteri, sipariş ve ödeme formlarından kayıt yapılabilmesi
- Excel ve PDF dışa aktarma

Testler Visual Studio'da **Test → Test Gezgini → Tümünü Çalıştır** ile çalıştırılır.

---

## Kullanılan DevExpress bileşenleri (özet)

| Grup | Bileşenler |
|---|---|
| Pencere ve menü | `RibbonForm`, `RibbonControl`, `RibbonPage`, `RibbonPageGroup`, `BarButtonItem`, `BarStaticItem`, `RibbonStatusBar`, `SkinRibbonGalleryBarItem`, `XtraForm` |
| Sekmeli yapı | `DocumentManager`, `TabbedView` |
| Veri gösterimi | `GridControl`, `GridView` (arama, filtre, gruplama, toplamlar, ana–detay) |
| Grafik | `ChartControl`, `Series`, `SeriesPoint` (Bar, Doughnut) |
| Yerleşim | `LayoutControl`, `GroupControl`, `PanelControl`, `XtraTabControl`, `SplitContainerControl` |
| Editörler | `TextEdit`, `MemoEdit`, `SpinEdit`, `CalcEdit`, `DateEdit`, `LookUpEdit`, `SearchLookUpEdit`, `ImageComboBoxEdit`, `ComboBoxEdit`, `CheckEdit`, `RadioGroup`, `RepositoryItemLookUpEdit` |
| Diğer | `SimpleButton`, `LabelControl`, `MarqueeProgressBarControl`, `XtraMessageBox`, `UserLookAndFeel` (tema), `DevExpress.Images` (SVG ikonlar) |
