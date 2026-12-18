# Kuru Temizleme Takip Sistemi

Bir kuru temizleme işletmesinin günlük işlerini takip eden masaüstü uygulaması.
Müşterileri, hizmet/fiyat listesini ve personeli tutar. Siparişleri teslim alınmasından müşteriye teslimine kadar izler, ödemeleri kaydeder ve raporlar üretir.
Yerel çalışan bir **yapay zekâ asistanı** da vardır: leke çıkarma tavsiyesi verir, müşteriye mesaj hazırlar ve işletme verileri hakkındaki soruları cevaplar.

> YMH219 Nesne Tabanlı Programlama – Dönem Projesi
> **Öğrenci:** Halenaz Sarı – **Numara:** _(buraya öğrenci numaranızı yazın)_

## Özellikler

| Modül | Açıklama |
|---|---|
| **Pano** | Özet kartları (aktif, hazır, geciken sipariş, günlük/aylık tahsilat, alacak), son 30 günün tahsilat grafiği, sipariş durum dağılımı, dikkat gerektiren siparişler |
| **Siparişler** | Tarih ve durum filtresi. Ana-detay tablo: siparişin altında ürünler ve ödemeler görünür. Gecikenler kırmızı, hazır olanlar yeşil gösterilir. Durum ilerletme, ödeme alma, iptal |
| **Sipariş formu** | Müşteri arama ve hızlı müşteri ekleme. Düzenlenebilir ürün tablosu: hizmet seçilince fiyat ve tahmini teslim tarihi otomatik dolar. Canlı toplamlar ve indirim önerisi |
| **Müşteriler / Hizmetler / Personel** | Ekleme, düzenleme, silme ve arama. Hizmetler kategoriye göre gruplu fiyat listesi olarak görünür |
| **Raporlar** | Hizmet performansı (tablo + grafik), müşteri raporu, durumlara göre gruplu sipariş raporu |
| **Dışa aktarma** | Tüm listeler Excel (.xlsx) ve PDF'e aktarılabilir, yazdırılabilir |
| **Akıllı Asistan (YZ)** | İşletme asistanı (sohbet), leke tavsiyesi, müşteri mesajı (SMS/WhatsApp metni) |

### İş kuralları (Business katmanında)
- Sipariş durumları sırayla ilerler: Teslim Alındı → Temizleniyor → Hazır → Teslim Edildi. Aktif bir sipariş iptal edilebilir.
- **Ödemesi tamamlanmamış sipariş teslim edilemez.** Kalan borçtan fazla ödeme alınamaz.
- Ödeme alınmış sipariş iptal edilemez ve silinemez. Teslim edilmiş sipariş düzenlenemez.
- Siparişi olan müşteri silinemez. Siparişlerde kullanılmış hizmet silinemez (pasif yapılabilir).
- Telefon 0 ile başlayan 11 hane olmalıdır ve müşteriler arasında benzersizdir. E-posta biçimi kontrol edilir.
- İndirimler: **sadakat** (5+ sipariş → %10) ve **toptan** (10+ parça → %5). İkisi birden uygulanmaz, en avantajlısı seçilir.
- Sipariş numarası günlük artan biçimdedir: `KT-20261211-001`.

## Kullanılan teknolojiler

- **C# / .NET 10**, Windows Forms
- **DevExpress WinForms 26.1** (Ribbon, DocumentManager, GridControl, LookUpEdit, SearchLookUpEdit, ChartControl, LayoutControl, XtraTabControl, Excel/PDF aktarım)
- **SQLite** + **Entity Framework Core 10** (Code First, Fluent API)
- **Ollama** (yerel yapay zekâ; varsayılan model `gemma3:4b`)
- **xUnit** (birim testleri)

## Mimari

```
KuruTemizleme.sln
├── src/
│   ├── KuruTemizleme.Entities     → Varlık sınıfları (BaseEntity, Kisi, Musteri, Siparis…), enum'lar
│   ├── KuruTemizleme.DataAccess   → DbContext, Fluent API ayarları, generic Repository, UnitOfWork, örnek veri
│   ├── KuruTemizleme.Business     → Servisler, doğrulama, iş kuralları, indirimler, raporlar, yapay zekâ
│   └── KuruTemizleme.UI           → DevExpress arayüzü (WinExe)
└── tests/
    ├── KuruTemizleme.Tests        → iş kuralı ve veri testleri (60 test)
    └── KuruTemizleme.UI.Tests     → ekran testleri (12 test, yalnızca Windows)
```

Her katman yalnızca bir alttakini tanır: UI → Business → DataAccess → Entities.
**Proje raporu** (UML diyagramları, ER diyagramı, ekranlar, kurulum): [docs/PROJE_RAPORU.md](docs/PROJE_RAPORU.md).
Arayüzün DevExpress bileşenleriyle adım adım nasıl yapıldığı: [docs/ARAYUZ_DEVEXPRESS.md](docs/ARAYUZ_DEVEXPRESS.md).

## Kurulum ve çalıştırma

**Hazır kurulum dosyası:** [Releases](https://github.com/halenazsari/KuruTemizlemeTakipSistemi/releases) bölümündeki `KuruTemizleme_Kurulum_x.y.z.exe` dosyası indirilip çalıştırılır; .NET veya DevExpress kurulumu gerekmez. Kurulum dosyasını kaynak koddan oluşturmak için `kurulum\kurulum-olustur.bat` çalıştırılır (Inno Setup 6 gerekir).

Kaynak koddan çalıştırmak için:

### 1. Gereksinimler
- Windows 10/11
- **Visual Studio 2026** (".NET masaüstü geliştirme" iş yükü) veya .NET 10 SDK
- **DevExpress WinForms** deneme veya lisanslı sürümü: <https://www.devexpress.com/products/try/>.
  Kurulum lisans anahtarını (`%AppData%\DevExpress\DevExpress_License.txt`) otomatik oluşturur. Paketler NuGet'ten (`nuget.org`) otomatik indirilir.

### 2. Projeyi açma
```bash
git clone https://github.com/halenazsari/KuruTemizlemeTakipSistemi.git
```
`KuruTemizleme.sln` dosyasını Visual Studio ile açın. **KuruTemizleme.UI** projesini başlangıç projesi yapın ve **F5** ile çalıştırın.

İlk çalıştırmada veritabanı (`bin\...\Veri\kurutemizleme.db`) otomatik oluşturulur ve örnek verilerle doldurulur: 13 hizmet, 4 personel, 8 müşteri ve son 30 güne yayılmış 28 sipariş.

### 3. Ayarlar (isteğe bağlı)
Ayarlar `src/KuruTemizleme.UI/appsettings.example.json` dosyasındadır. Değiştirmek için bu dosyayı aynı klasöre **`appsettings.json`** adıyla kopyalayıp düzenleyin.
`appsettings.json` `.gitignore` ile hariç tutulur, yani kişisel ayarlar repoya yüklenmez.

| Ayar | Açıklama |
|---|---|
| `IsletmeAdi` | Başlıkta ve müşteri mesajlarında kullanılan işletme adı |
| `Veritabani.DosyaYolu` | SQLite dosyasının yolu (göreli yol programın klasörüne göredir) |
| `Veritabani.OrnekVeriYukle` | Veritabanı boşsa örnek veri eklensin mi |
| `YapayZeka.OllamaAdresi`, `Model` | Ollama sunucu adresi ve kullanılacak model |
| `Tema` | DevExpress tema adı (ör. `WXI`, `Office 2019 Colorful`) |

### 4. Yapay zekâ (Ollama) kurulumu
Yapay zekâ özellikleri bilgisayarda çalışan ücretsiz **Ollama** ile çalışır. API anahtarı gerekmez ve veriler internete gönderilmez.

1. <https://ollama.com/download> adresinden Ollama'yı kurun.
2. Komut satırında modeli indirin (yaklaşık 3 GB):
   ```bash
   ollama pull gemma3:4b
   ```
3. Ollama açıkken programda **Akıllı Asistan**'a girin. Durum satırında "✔ Hazır" görünmelidir.

Ollama kurulu değilse programın geri kalanı normal çalışır. Yalnızca yapay zekâ düğmeleri, ne yapılması gerektiğini anlatan bir uyarı gösterir.
Daha güçlü bir bilgisayarda `appsettings.json` içindeki `Model` değeri örneğin `gemma3:12b` veya `qwen3:8b` yapılabilir.

### 5. Testleri çalıştırma
```bash
dotnet test tests/KuruTemizleme.Tests
```
Bu testler geçici bir SQLite dosyası ve sahte bir yapay zekâ asistanı kullanır. Ollama veya DevExpress kurulu olmadan da çalışır.
İş kurallarını, tanım ekranlarının kurallarını ve bir siparişin alınmasından teslimine kadar uçtan uca senaryoları kapsar.

Ekran testleri (`KuruTemizleme.UI.Tests`) formları gerçekten açar, bu yüzden yalnızca Windows'ta çalışır.
Visual Studio'da **Test → Test Gezgini → Tümünü Çalıştır** ile çalıştırılır. DevExpress deneme sürümü kullanılıyorsa ilk çalıştırmada bir bilgi penceresi açılır; sağ üstteki × ile kapatılınca testler devam eder. Bu testler:
- Ana pencerenin ve tüm menü ikonlarının yüklendiğini,
- Panodaki kartların, grafiklerin ve tablonun dolduğunu,
- Liste ve rapor ekranlarının veritabanındaki kayıtları gösterdiğini,
- Müşteri ve sipariş formlarının doldurulup kaydedilebildiğini, eksik bilgide uyarı verdiğini,
- Ödeme formundan ödeme alınabildiğini,
- Yapay zekâ ekranlarının Ollama kapalıyken de hatasız açıldığını,
- Tabloların Excel ve PDF olarak dışa aktarılabildiğini doğrular.

## Ekran görüntüleri

Ekran görüntüleri `docs/ekran-goruntuleri/` klasörüne eklenecek: pano, sipariş listesi, sipariş formu, raporlar, akıllı asistan.

## Güvenlik notları
- Repoda parola, API anahtarı veya bağlantı dizesi yoktur. Bağlantı dizesi çalışma anında ayardaki dosya yolundan üretilir.
- `appsettings.json`, `*.db` dosyaları ve dışa aktarılan raporlar `.gitignore` ile hariç tutulur.
- Yapay zekâya müşterinin telefon ve adresi gönderilmez. Müşteri mesajında yalnızca ad kullanılır.

## Yapay zekâ kullanımı beyanı
Proje geliştirilirken kod yazımında yapay zekâ araçlarından (Claude) yardım alınmıştır. Uygulama özelliği olarak ise yerel Ollama modeli kullanılmaktadır. Ayrıntılar rapordadır.
