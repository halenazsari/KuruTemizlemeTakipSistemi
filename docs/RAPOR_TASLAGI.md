# Dönem Projesi Raporu – Taslak

> Bu dosya, föydeki rapor başlıklarına göre hazırlanmış bir **taslaktır**. Teslimden önce:
> - Kapak bilgilerini doldurun.
> - Ekran görüntülerini ekleyin.
> - "Zorluklar" ve "Sonuç" bölümlerini **kendi deneyiminizle** yeniden yazın.
> - Word/PDF'e aktarın.

---

## 1. Kapak
- **Ders:** YMH219 Nesne Tabanlı Programlama
- **Proje adı:** Kuru Temizleme Takip Sistemi
- **Öğrenci:** Halenaz Sarı – **Numara:** ……………
- **Tarih:** ……………
- **GitHub:** https://github.com/halenazsari/KuruTemizlemeTakipSistemi

## 2. Proje Özeti
Küçük ve orta ölçekli kuru temizleme işletmeleri siparişleri çoğunlukla kâğıt fişle takip eder. Bu yüzden hangi ürünün hangi aşamada olduğu, kimin ne kadar borcu kaldığı ve hangi siparişin geciktiği kolayca kaybolur.

Bu proje, söz konusu işletmeler için bir masaüstü takip sistemidir. Uygulama şunları yönetir:
- Müşteriler, hizmet/fiyat listesi ve personel.
- Bir siparişin teslim alınmasından müşteriye teslimine kadarki aşamaları.
- Kısmi ödemeler (kapora) ve borç takibi.
- İndirim kuralları ve raporlar.

Uygulamada yerel çalışan bir yapay zekâ asistanı da bulunur. Asistan üç iş yapar:
- Temizlik personeline kumaş ve leke türüne göre işlem önerir.
- Müşteriye gönderilecek bilgilendirme mesajlarını hazırlar.
- İşletme sahibinin "bu hafta işler nasıl?" gibi sorularını güncel verilere dayanarak cevaplar.

## 3. Kullanılan Teknolojiler
| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10, Windows Forms | Uygulama dili ve platformu |
| DevExpress WinForms 26.1 | RibbonControl ve RibbonStatusBar, DocumentManager (sekmeli modüller), GridControl (ana-detay, gruplama, özet satırları, Excel/PDF aktarım, baskı önizleme), SearchLookUpEdit ve LookUpEdit, ChartControl (sütun, halka grafik), LayoutControl, XtraTabControl, SplitContainerControl, XtraMessageBox, tema galerisi |
| SQLite | Kurulum gerektirmeyen, dosya tabanlı ilişkisel veritabanı |
| Entity Framework Core 10 | ORM. Code First yaklaşımı, Fluent API ile tablo ve ilişki ayarları |
| Ollama + gemma3:4b | Yerel, ücretsiz büyük dil modeli (yapay zekâ özellikleri) |
| xUnit | Birim testleri (60 test) ve ekran testleri (12 test) |
| Git / GitHub | Sürüm kontrolü |

Arayüzün hangi DevExpress bileşenleriyle, nasıl kurulduğu adım adım [ARAYUZ_DEVEXPRESS.md](ARAYUZ_DEVEXPRESS.md) belgesinde anlatılmıştır.

## 4. Veritabanı Tasarımı

### ER Diyagramı
```mermaid
erDiagram
    Musteriler ||--o{ Siparisler : "verir"
    Personeller |o--o{ Siparisler : "teslim alır"
    Siparisler ||--|{ SiparisKalemleri : "içerir"
    HizmetTurleri ||--o{ SiparisKalemleri : "uygulanır"
    Siparisler ||--o{ Odemeler : "ödenir"

    Musteriler {
        int Id PK
        string Ad
        string Soyad
        string Telefon UK
        string Eposta
        string Adres
        string Notlar
        datetime OlusturmaTarihi
    }
    Personeller {
        int Id PK
        string Ad
        string Soyad
        string Telefon
        int Gorev
        bool Aktif
    }
    HizmetTurleri {
        int Id PK
        string Ad UK
        int Kategori
        decimal BirimFiyat
        int TahminiSureGun
        bool Aktif
    }
    Siparisler {
        int Id PK
        string SiparisNo UK
        int MusteriId FK
        int PersonelId FK "boş olabilir"
        datetime TeslimAlmaTarihi
        datetime TahminiTeslimTarihi
        datetime TeslimTarihi "boş olabilir"
        int Durum
        decimal IndirimTutari
        string IndirimAciklamasi
        string Aciklama
    }
    SiparisKalemleri {
        int Id PK
        int SiparisId FK
        int HizmetTuruId FK
        string UrunAdi
        string Renk
        string LekeNotu
        int Adet
        decimal BirimFiyat
    }
    Odemeler {
        int Id PK
        int SiparisId FK
        decimal Tutar
        datetime OdemeTarihi
        int OdemeTuru
        string Aciklama
    }
```

### Tablolar ve ilişkiler
- **Musteriler – Siparisler (1-N):** Bir müşterinin birçok siparişi olabilir. Silme davranışı `Restrict`: siparişi olan müşteri silinemez.
- **Personeller – Siparisler (1-N, isteğe bağlı):** Siparişi teslim alan personel. Silme davranışı `SetNull`.
- **Siparisler – SiparisKalemleri (1-N):** Bir siparişte birden fazla ürün olabilir. Silme davranışı `Cascade`.
- **HizmetTurleri – SiparisKalemleri (1-N):** Silme davranışı `Restrict`: kullanılmış hizmet silinemez.
- **Siparisler – Odemeler (1-N):** Kısmi ödeme (kapora) desteği. Silme davranışı `Cascade`.
- **Benzersiz indeksler:** `Musteriler.Telefon`, `Siparisler.SiparisNo`, `HizmetTurleri.Ad`. Sorgu hızı için `Siparisler.Durum` üzerinde de indeks var.
- **Fiyat geçmişi:** Kalemdeki `BirimFiyat`, sipariş anındaki fiyatın kopyasıdır. Hizmetin fiyatı sonradan değişse bile eski siparişlerin tutarı değişmez.
- **Hesaplanan alanlar veritabanında tutulmaz:** Toplam tutar, kalan borç, gecikme gibi değerler sınıf içinde hesaplanır ve Fluent API ile `Ignore` edilir. Böylece veri tekrarı ve tutarsızlık oluşmaz.
- **Enum'lar:** Durum, ödeme türü, kategori ve görev, tamsayı olarak saklanır.

## 5. Sınıf Yapısı ve OOP Kullanımı

### Katmanlı mimari
```
UI (DevExpress formları)
   │  yalnızca servisleri çağırır
Business (servisler, kurallar, indirim, rapor, yapay zekâ)
   │  IUnitOfWork / IRepository<T> arayüzleri üzerinden
DataAccess (EF Core DbContext, Repository<T>, UnitOfWork)
   │
Entities (varlık sınıfları)
```

### OOP kavramlarının projedeki karşılıkları

| Kavram | Projede nerede? |
|---|---|
| **Sınıf / nesne** | `Musteri`, `Siparis`, `SiparisKalemi`, `Odeme`, `HizmetTuru`, `Personel` (Entities) |
| **Kapsülleme** | `Kisi` sınıfında `Ad`, `Soyad` ve `Telefon` özel alanlarla (backing field) tutulur. Setter'lar boşlukları kırpar, telefondaki rakam dışı karakterleri temizler. `Siparis.ToplamTutar`, `KalanTutar`, `GecikmisMi` dışarıdan değiştirilemez, hesaplanan salt okunur özelliklerdir |
| **Kalıtım** | `BaseEntity` → `Kisi` (abstract) → `Musteri` / `Personel`. Servis tarafında `ServisBase<T>` → `KisiServisi<T>` → `MusteriServisi` / `PersonelServisi`. Arayüzde `ListeFormu<T>` → `MusteriListeFormu`, `SiparisListeFormu`… |
| **Soyut sınıf** | `BaseEntity`, `Kisi`, `ServisBase<T>`, `YuzdeIndirimKurali`, `AsistanGorevi`, `ListeFormu<T>`, `DuzenlemeFormu<T>` |
| **Arayüz (interface)** | `IRepository<T>`, `ISiparisRepository`, `IUnitOfWork`, `IUnitOfWorkFactory`, `IIndirimKurali`, `IYapayZekaAsistani` |
| **Çok biçimlilik** | `Kisi.GorunenAd` sanal özelliği alt sınıflarda farklı biçimde ezilir. `ServisBase<T>.Dogrula` ve `SilmeOncesiKontrol` her serviste farklı kural uygular. `AsistanGorevi` alt sınıfları farklı talimat üretir; `YapayZekaServisi.CalistirAsync(AsistanGorevi)` hangi görev olduğunu bilmeden hepsini çalıştırır. `FiyatHesaplamaServisi`, `IIndirimKurali` listesindeki tüm kuralları aynı şekilde dener |
| **Generic yapılar** | `IRepository<T>` / `Repository<T>`, `ServisBase<T>`, `KisiConfiguration<T>`, `ListeFormu<T>`, `DuzenlemeFormu<T>`, `EnumExtensions.TumDegerler<T>()`, `GridYardimcisi.SeciliKayit<T>()` |
| **Koleksiyonlar / LINQ** | `ICollection<SiparisKalemi>`, `BindingList<T>` (düzenlenebilir ürün tablosu), `Dictionary<Type, object>` (UnitOfWork repository önbelleği), durum geçiş tablosu `IReadOnlyDictionary<SiparisDurumu, SiparisDurumu[]>`, raporlarda `GroupBy`/`Sum`/`OrderBy` |
| **Hata yönetimi** | Özel istisnalar: `DogrulamaException` (birden çok hatayı taşır), `IsKuraliException`, `VeriErisimException` (SQLite hata kodunu Türkçe mesaja çevirir), `YapayZekaException`. `Mesaj.Hata` hata türüne göre uyarı ya da hata kutusu gösterir. Global `Application.ThreadException` yakalayıcısı vardır |
| **Tasarım desenleri** | Repository, Unit of Work, Template Method (`ServisBase<T>.Kaydet`), Strategy (`IIndirimKurali`), Factory (`IUnitOfWorkFactory`), Composition Root (`Servisler`) |

### Önemli sınıflar
- **`SiparisServisi`:** Siparişin yaşam döngüsünü yönetir.
  - Durum geçiş tablosuna göre durum değiştirir.
  - Teslim ve ödeme kurallarını uygular.
  - Sipariş numarası üretir.
  - Güncellemede ürün kalemlerini eşitler: silinenleri kaldırır, değişenleri günceller, yenileri ekler.
- **`FiyatHesaplamaServisi`:** Kayıtlı tüm indirim kurallarını dener ve en avantajlısını seçer. Yeni kampanya eklemek için yalnızca `IIndirimKurali` uygulayan yeni bir sınıf yazmak yeterlidir.
- **`RaporServisi`:** Pano özeti, günlük tahsilat, hizmet performansı, müşteri raporu ve yapay zekâ için işletme özeti metnini üretir.
- **`OllamaAsistani`:** Ollama'nın `/api/chat` uç noktasına HTTP isteği gönderir. Bağlantı yok, model yüklü değil ya da zaman aşımı gibi durumları anlaşılır Türkçe hatalara çevirir.

## 6. Yapay Zekâ Özelliği
| Özellik | Nasıl çalışır? |
|---|---|
| **İşletme Asistanı** | Her soruda `RaporServisi` güncel verilerin kısa bir özetini çıkarır: aktif/geciken siparişler, tahsilat, en çok gelir getiren hizmetler. Model soruyu bu verilere dayanarak cevaplar. Önceki soru-cevaplar da gönderildiği için devam soruları sorulabilir |
| **Leke Tavsiyesi** | Ürün, kumaş, renk ve leke bilgisiyle "deneyimli kuru temizleme ustası" rolündeki modelden adım adım işlem, kullanılacak malzeme ve riskler istenir. Sipariş formundaki seçili üründen de açılabilir |
| **Müşteri Mesajı** | Seçili siparişe göre "hazır", "gecikme özrü", "ödeme hatırlatma" veya "teşekkür" mesajı üretilir. Türü sipariş durumuna göre otomatik önerilir |

- **Gizlilik:** Model bilgisayarda çalışır, veriler internete çıkmaz. Ayrıca müşteri telefonu ve adresi modele hiç gönderilmez (bu durum bir birim testiyle doğrulanır).
- **Test edilebilirlik:** Servis `IYapayZekaAsistani` arayüzüne bağlıdır. Testlerde gerçek model yerine sahte bir asistan kullanılır.

## 7. Ekran Görüntüleri
_(Her görüntünün altına bir cümlelik açıklama yazın.)_
1. Pano
2. Sipariş listesi (ana-detay açık hâli, renkli durumlar)
3. Yeni sipariş formu (ürün tablosu, indirim önerisi)
4. Ödeme alma
5. Raporlar (hizmet performansı grafiği) ve Excel çıktısı
6. Akıllı Asistan – işletme sorusu
7. Leke tavsiyesi
8. Müşteri mesajı

## 8. Karşılaşılan Zorluklar ve Çözümler
_(Bu bölümü kendi deneyiminize göre düzenleyin. Aşağıdakiler projede gerçekten karşılaşılan teknik konulardır.)_
- **SQLite'ta ondalık sayılar:** SQLite `decimal` türünü metin olarak saklar. Bu yüzden veritabanında `SUM`/`ORDER BY` doğru çalışmaz. Çözüm: Tutar toplama ve sıralama işlemleri veriler belleğe alındıktan sonra LINQ ile yapıldı.
- **Sipariş güncellerken ilişkili kayıtlar:** Arayüzden gelen sipariş nesnesi doğrudan kaydedilince EF Core, bağlı müşteri ve hizmet nesnelerini yeni kayıt sanıp tekrar eklemeye çalışıyordu. Çözüm: Siparişin "temiz" bir kopyası kaydedildi. Güncellemede mevcut kayıt veritabanından okunup kalemler tek tek eşitlendi.
- **Tutarlı iş kuralları:** Kurallar formlara dağıtılsaydı bir ekranda unutulabilirdi. Çözüm: Tüm kurallar Business katmanında toplandı ve birim testleriyle doğrulandı.
- **Yapay zekânın kapalı olması:** Ollama çalışmıyorsa program donmamalı. Çözüm: İstekler `async` yapıldı. Bağlantı kontrolü eklendi ve hatalar kullanıcıya ne yapacağını anlatan mesajlara çevrildi.

## 9. Sonuç
_(Kendi cümlelerinizle: ne öğrendiniz, proje hangi ihtiyacı karşılıyor, neler geliştirilebilir?)_

Geliştirme önerileri:
- SMS/WhatsApp API'si ile mesajların doğrudan gönderilmesi.
- Barkodlu sipariş fişi basımı.
- Kullanıcı girişi ve yetkilendirme.
- Çoklu şube desteği.

**GitHub:** https://github.com/halenazsari/KuruTemizlemeTakipSistemi

## 10. Kaynaklar
- Microsoft, *Entity Framework Core Documentation* – https://learn.microsoft.com/ef/core/
- Microsoft, *Windows Forms Documentation* – https://learn.microsoft.com/dotnet/desktop/winforms/
- DevExpress, *WinForms Controls Documentation* – https://docs.devexpress.com/WindowsForms/
- Ollama, *API Documentation* – https://github.com/ollama/ollama/blob/main/docs/api.md
- SQLite – https://www.sqlite.org/docs.html
- xUnit – https://xunit.net/

## 11. Yapay Zekâ Kullanımı Beyanı
Föyün 8. maddesi gereği:
- **Kod yardımı:** Proje geliştirilirken yapay zekâ destekli kodlama aracından (Claude) yararlanılmıştır. Mimari, kod ve testlerin hazırlanmasında bu araçtan yardım alınmış; üretilen kod incelenmiş, derlenmiş ve testlerle doğrulanmıştır.
- **Uygulama özelliği:** Uygulamadaki yapay zekâ özellikleri yerel Ollama modeliyle (gemma3:4b) çalışır.
