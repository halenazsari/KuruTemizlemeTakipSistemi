<div align="center">

**FIRAT ÜNİVERSİTESİ**

TEKNOLOJİ FAKÜLTESİ<br>
Yazılım Mühendisliği Bölümü

<br>

**YMH219 – NESNE TABANLI PROGRAMLAMA**<br>
Dersi Proje Uygulaması ve Dokümantasyonu

<br>

## Kuru Temizleme Takip Sistemi

<br>

**Geliştiren**<br>
_(öğrenci numarası)_ Halenaz SARI

<br>

**Proje Yürütücüleri**<br>
Dr. Öğr. Üyesi V. Cem BAYDOĞAN<br>
Arş. Gör. Beyzanur DURMUŞ

<br>

**ARALIK – 2026**

GitHub: https://github.com/halenazsari/KuruTemizlemeTakipSistemi

</div>

---

## ÖNSÖZ VE TEŞEKKÜR

Hayatım boyunca ve bu çalışma süresince desteklerini esirgemeyen ailem ve arkadaşlarıma teşekkürü bir borç bilirim. Bu projeyi gerçekleştirme aşamasında yararlandığım her kaynağı kaynaklar kısmında bildirdiğimi taahhüt ederim.

**Halenaz SARI**

---

## İÇİNDEKİLER

1. GİRİŞ
2. PROJE PLANI
3. PROJE GERÇEKLEŞTİRİLMESİ
4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER
5. PROJE TESLİM
6. SONUÇ
7. KAYNAKLAR

---

## 1. GİRİŞ

### 1.1. Projenin Tanıtılması

Kuru Temizleme Takip Sistemi, küçük ve orta ölçekli kuru temizleme işletmeleri için geliştirilmiş bir masaüstü uygulamasıdır. Müşteriden teslim alınan ürünlerin hangi aşamada olduğunu, kimin ne kadar borcu kaldığını ve hangi siparişin geciktiğini tek ekrandan takip etmeyi sağlar.

Uygulama C# ile Windows Forms üzerinde, DevExpress bileşenleri kullanılarak geliştirildi. Veriler SQLite veritabanında saklanır. Bilgisayarda yerel olarak çalışan bir yapay zekâ modeli (Ollama) ile leke tavsiyesi, müşteri mesajı hazırlama ve işletme verileri hakkında soru-cevap özellikleri sunar.

### 1.2. Projenin Amacı

Birçok kuru temizleme işletmesi siparişleri hâlâ kâğıt fişle takip eder. Bu yöntemde:
- Fişler kaybolabilir, hangi ürünün hazır olduğu raftan tek tek bakılarak anlaşılır.
- Kapora ve kalan borç ayrı bir deftere yazılır, kolayca karışır.
- Geciken siparişler müşteri gelip sorana kadar fark edilmez.
- Günlük ve aylık kazanç, hangi hizmetin daha çok tercih edildiği bilinmez.

Projenin amacı bu sorunları çözen; sipariş, ödeme ve raporlamayı tek yerde toplayan, kullanımı kolay bir sistem geliştirmektir. Ders kapsamında ise nesne tabanlı programlamanın temel kavramlarını (kapsülleme, kalıtım, çok biçimlilik, arayüzler, generic yapılar) katmanlı bir mimaride gerçek bir problem üzerinde uygulamak amaçlanmıştır.

### 1.3. Projenin Kapsamı

Proje şu modülleri kapsar:

| Modül | İçerik |
|---|---|
| **Pano** | Günün özet kartları, son 30 günün tahsilat grafiği, sipariş durum dağılımı, geciken ve teslime hazır siparişler |
| **Sipariş yönetimi** | Sipariş oluşturma, ürün ekleme, indirim, durum takibi (Teslim Alındı → Temizleniyor → Hazır → Teslim Edildi / İptal) |
| **Ödeme** | Kapora ve kısmi ödeme, kalan borç takibi, ödeme türleri (nakit, kredi kartı, havale) |
| **Tanımlar** | Müşteri, personel ve hizmet/fiyat listesi yönetimi |
| **Raporlar** | Hizmet performansı, müşteri raporu, sipariş raporu; Excel ve PDF çıktısı |
| **Yapay zekâ asistanı** | Leke tavsiyesi, müşteri mesajı hazırlama, işletme verileri hakkında soru-cevap |

Kapsam dışı bırakılanlar: kullanıcı girişi ve yetkilendirme, çoklu şube, SMS ile otomatik mesaj gönderimi (bkz. Bölüm 4).

### 1.4. Kullanılacak Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| **C# / .NET 10, Windows Forms** | Uygulama dili ve platformu |
| **Visual Studio 2026** | Geliştirme ortamı |
| **DevExpress WinForms 26.1** | Arayüz: Ribbon menü, sekmeli belge yapısı, GridControl (arama, filtre, gruplama, ana–detay, Excel/PDF), ChartControl (grafikler), LayoutControl, gelişmiş editörler, temalar. Ayrıntılar: [ARAYUZ_DEVEXPRESS.md](ARAYUZ_DEVEXPRESS.md) |
| **SQLite** | Kurulum gerektirmeyen, dosya tabanlı ilişkisel veritabanı |
| **Entity Framework Core 10** | ORM. Code First yaklaşımı, Fluent API ile tablo ve ilişki ayarları |
| **Ollama + gemma3:4b** | Bilgisayarda yerel çalışan, ücretsiz büyük dil modeli |
| **xUnit** | 60 birim/senaryo testi ve 12 ekran testi |
| **Inno Setup 6** | Kurulum dosyası (setup .exe) |
| **Git / GitHub** | Sürüm kontrolü |

---

## 2. PROJE PLANI

### 2.1. Sistemin Kullanıcıları

| Kullanıcı | Sistemde yaptıkları |
|---|---|
| **Tezgâhtar** | Müşteriyi kaydeder, siparişi ve kaporayı alır, hazır siparişi teslim eder, kalan ödemeyi alır, müşteriye mesaj hazırlar |
| **Temizlik uzmanı** | Siparişin durumunu "Temizleniyor" ve "Hazır" olarak günceller, lekeli ürünler için yapay zekâdan işlem tavsiyesi alır |
| **İşletme sahibi / yönetici** | Hizmet ve fiyat listesini, personeli yönetir; panoyu ve raporları inceler, Excel/PDF çıktısı alır, yapay zekâ asistanına işletme hakkında soru sorar |

Sistemde kullanıcı girişi yoktur; tek bilgisayarda çalışan bir tezgâh uygulaması olarak tasarlanmıştır. Personel kaydı, siparişi kimin teslim aldığını tutmak için kullanılır.

### 2.2. GANT İş Akış Diyagramı

Tarihler, GitHub'daki commit geçmişine göre çıkarılmıştır.

```mermaid
gantt
    title Kuru Temizleme Takip Sistemi – Geliştirme Planı
    dateFormat YYYY-MM-DD
    axisFormat %d.%m

    section Analiz
    İhtiyaç analizi ve veritabanı tasarımı   :done, a1, 2026-12-11, 1d

    section Altyapı
    Varlık sınıfları (Entities)              :done, b1, 2026-12-11, 1d
    Veri erişim katmanı (EF Core + SQLite)   :done, b2, 2026-12-11, 1d
    İş katmanı (kurallar, indirim, rapor)    :done, b3, 2026-12-11, 1d
    Yapay zekâ modülü (Ollama)               :done, b4, 2026-12-11, 1d
    Birim testleri                           :done, b5, 2026-12-11, 1d

    section Arayüz
    DevExpress ana form ve tanım ekranları   :done, c1, 2026-12-11, 1d
    Sipariş, ödeme ve yapay zekâ ekranları   :done, c2, 2026-12-11, 1d
    Pano, raporlar, Excel/PDF                :done, c3, 2026-12-11, 1d

    section Test ve düzeltme
    Windows'ta çalıştırma, ikon ve pano düzeltmeleri :done, d1, 2026-12-16, 1d
    Senaryo ve ekran testleri                :done, d2, 2026-12-16, 1d

    section Teslim
    Kurulum dosyası ve proje raporu          :active, e1, 2026-12-18, 1d
    Sunum hazırlığı                          :e2, after e1, 2d
```

### 2.3. İşlevsel İhtiyaçlar (Olmazsa Olmazlar)

1. Müşteri ekleme, düzenleme, silme ve ad/soyad/telefon ile arama. Aynı telefonla ikinci müşteri eklenemez.
2. Hizmet türü ve birim fiyat listesinin yönetimi (kategori, tahmini süre, aktif/pasif).
3. Personel kaydı (görev, aktif/pasif).
4. Birden fazla ürün içeren sipariş oluşturma; her ürün için hizmet, adet, fiyat, renk ve leke notu.
5. Siparişe otomatik numara verilmesi (`KT-yyyyMMdd-NNN`) ve tahmini teslim tarihinin hizmet süresine göre hesaplanması.
6. Sipariş durumunun sırayla ilerletilmesi; atlanamaz, teslim edilmiş veya iptal edilmiş sipariş değiştirilemez.
7. Kapora ve kısmi ödeme alma; kalan borçtan fazla ödeme alınamaz.
8. Ödemesi tamamlanmamış siparişin teslim edilememesi; ödemesi alınmış siparişin iptal edilememesi.
9. Siparişi olan müşterinin, kullanılmış hizmetin ve siparişi olan personelin silinememesi.
10. Tüm girişlerin doğrulanması (zorunlu alanlar, uzunluklar, telefon ve e-posta biçimi) ve hataların anlaşılır Türkçe mesajlarla gösterilmesi.
11. Pano: aktif, hazır ve geciken sipariş sayıları, günlük/aylık tahsilat, toplam alacak.
12. Raporlar ve listelerin **Excel ve PDF** olarak dışa aktarılması, yazdırılması.

### 2.4. İşlevsel Olmayan İhtiyaçlar (İlave Özellikler)

- **Yapay zekâ asistanı (yerel):** Leke tavsiyesi, müşteri mesajı ve işletme soruları. Model bilgisayarda çalışır, veriler internete gönderilmez; müşterinin telefon ve adresi modele hiç gönderilmez.
- **Otomatik indirim önerisi:** 5 ve üzeri siparişi olan müşteriye %10 sadakat indirimi, 10 ve üzeri parçalık siparişe %5 toptan indirim. İki kural da uyarsa en avantajlısı seçilir.
- **Kullanılabilirlik:** Ribbon menü, sekmeli ekranlar, her listede anlık arama, renkli satırlar (geciken kırmızı, hazır yeşil), tema seçimi.
- **Güvenilirlik:** Beklenmeyen hatalar programı kapatmaz, kullanıcıya mesaj olarak gösterilir. Yapay zekâ kapalıyken programın geri kalanı normal çalışır.
- **Taşınabilirlik:** SQLite sayesinde ayrı bir veritabanı sunucusu kurmak gerekmez. Kurulum dosyası .NET kurulu olmayan bilgisayarda da çalışır.
- **Güvenlik:** Bağlantı dizesi ve ayarlar kodda veya repoda tutulmaz (`appsettings.json` `.gitignore` ile hariç tutulur).
- **Test edilebilirlik:** 72 otomatik test (iş kuralları, uçtan uca senaryolar ve ekranlar).
- **Ekran ölçeği desteği:** Yüksek çözünürlüklü ve küçük ekranlarda düzgün görünüm.

### 2.5. UML Diyagramları

#### 2.5.1. Use-Case (Kullanım Senaryosu) Diyagramı

```mermaid
flowchart LR
    T(["👤 Tezgâhtar"])
    U(["👤 Temizlik Uzmanı"])
    Y(["👤 İşletme Sahibi"])
    AI[["🤖 Yapay Zekâ (Ollama)"]]

    subgraph Sistem["Kuru Temizleme Takip Sistemi"]
        UC1([Müşteri kaydet / ara])
        UC2([Sipariş oluştur])
        UC3([Ödeme / kapora al])
        UC4([Siparişi teslim et])
        UC5([Müşteri mesajı hazırla])
        UC6([Sipariş durumunu güncelle])
        UC7([Leke tavsiyesi al])
        UC8([Hizmet ve fiyatları yönet])
        UC9([Personeli yönet])
        UC10([Pano ve raporları incele])
        UC11([Excel / PDF çıktısı al])
        UC12([Asistana işletme sorusu sor])
        UC13([İndirim öner])
    end

    T --- UC1 & UC2 & UC3 & UC4 & UC5
    U --- UC6 & UC7
    Y --- UC8 & UC9 & UC10 & UC11 & UC12
    UC2 -. include .-> UC13
    UC4 -. include .-> UC3
    UC5 --- AI
    UC7 --- AI
    UC12 --- AI
```

#### 2.5.2. Class (Sınıf) Diyagramı

Sadeleştirilmiş hâli; yalnızca önemli sınıflar ve ilişkiler gösterilmiştir.

```mermaid
classDiagram
    direction TB

    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime OlusturmaTarihi
        +bool YeniKayitMi
    }
    class Kisi {
        <<abstract>>
        -string _ad
        -string _telefon
        +string Ad
        +string Soyad
        +string Telefon
        +string AdSoyad
        +GorunenAd()* string
    }
    class Musteri {
        +string Eposta
        +string Adres
        +string Notlar
    }
    class Personel {
        +PersonelGorevi Gorev
        +bool Aktif
    }
    class HizmetTuru {
        +string Ad
        +HizmetKategorisi Kategori
        +decimal BirimFiyat
        +int TahminiSureGun
    }
    class Siparis {
        +string SiparisNo
        +SiparisDurumu Durum
        +decimal IndirimTutari
        +decimal ToplamTutar
        +decimal KalanTutar
        +bool GecikmisMi
    }
    class SiparisKalemi {
        +string UrunAdi
        +int Adet
        +decimal BirimFiyat
        +decimal Tutar
    }
    class Odeme {
        +decimal Tutar
        +OdemeTuru OdemeTuru
        +DateTime OdemeTarihi
    }

    BaseEntity <|-- Kisi
    Kisi <|-- Musteri
    Kisi <|-- Personel
    BaseEntity <|-- HizmetTuru
    BaseEntity <|-- Siparis
    BaseEntity <|-- SiparisKalemi
    BaseEntity <|-- Odeme
    Musteri "1" --> "*" Siparis
    Personel "0..1" --> "*" Siparis
    Siparis "1" *-- "1..*" SiparisKalemi
    Siparis "1" *-- "*" Odeme
    HizmetTuru "1" --> "*" SiparisKalemi

    class IRepository~T~ {
        <<interface>>
        +GetirTumu() List~T~
        +GetirId(int id) T
        +Bul(kosul) List~T~
        +Ekle(T kayit)
        +Guncelle(T kayit)
        +Sil(T kayit)
    }
    class IUnitOfWork {
        <<interface>>
        +Musteriler
        +Siparisler
        +Kaydet() int
    }
    class ServisBase~T~ {
        <<abstract>>
        +Kaydet(T kayit) T
        +Sil(int id)
        #Dogrula(T, DogrulamaSonucu, IUnitOfWork)*
        #SilmeOncesiKontrol(T, IUnitOfWork)
    }
    class KisiServisi~T~ {
        <<abstract>>
        +Ara(string metin) List~T~
    }
    class MusteriServisi
    class SiparisServisi {
        +DurumDegistir(int id, SiparisDurumu yeni)
        +OdemeAl(int id, decimal tutar, OdemeTuru tur)
        +IndirimOner(Siparis s) IndirimSonucu
    }
    class IIndirimKurali {
        <<interface>>
        +Hesapla(IndirimBaglami b) IndirimSonucu
    }
    class YuzdeIndirimKurali {
        <<abstract>>
    }
    class SadakatIndirimi
    class ToptanIndirim
    class IYapayZekaAsistani {
        <<interface>>
        +HazirMiAsync() Task~bool~
        +SorAsync(mesajlar) Task~string~
    }
    class OllamaAsistani
    class AsistanGorevi {
        <<abstract>>
        +string Baslik*
        #string SistemTalimati*
        #KullaniciMesajiOlustur()* string
        +MesajlariOlustur() List~SohbetMesaji~
    }
    class LekeTavsiyesiGorevi
    class MusteriMesajiGorevi
    class IsletmeSorusuGorevi

    ServisBase~T~ <|-- KisiServisi~T~
    KisiServisi~T~ <|-- MusteriServisi
    ServisBase~T~ <|-- SiparisServisi
    ServisBase~T~ ..> IUnitOfWork : kullanır
    IUnitOfWork ..> IRepository~T~
    IIndirimKurali <|.. YuzdeIndirimKurali
    YuzdeIndirimKurali <|-- SadakatIndirimi
    YuzdeIndirimKurali <|-- ToptanIndirim
    SiparisServisi ..> IIndirimKurali : FiyatHesaplamaServisi ile
    IYapayZekaAsistani <|.. OllamaAsistani
    AsistanGorevi <|-- LekeTavsiyesiGorevi
    AsistanGorevi <|-- MusteriMesajiGorevi
    AsistanGorevi <|-- IsletmeSorusuGorevi
```

**OOP kavramlarının projedeki karşılıkları:**

| Kavram | Projede nerede? |
|---|---|
| **Sınıf / nesne** | `Musteri`, `Siparis`, `SiparisKalemi`, `Odeme`, `HizmetTuru`, `Personel` |
| **Kapsülleme** | `Kisi` sınıfında ad, soyad ve telefon özel alanlarda tutulur; setter'lar boşlukları kırpar, telefondaki rakam dışı karakterleri temizler. `Siparis.ToplamTutar`, `KalanTutar`, `GecikmisMi` dışarıdan değiştirilemeyen hesaplanmış özelliklerdir |
| **Kalıtım** | `BaseEntity` → `Kisi` → `Musteri` / `Personel`; `ServisBase<T>` → `KisiServisi<T>` → `MusteriServisi`; arayüzde `ListeFormu<T>` → `MusteriListeFormu`, `SiparisListeFormu`… |
| **Soyut sınıf** | `BaseEntity`, `Kisi`, `ServisBase<T>`, `YuzdeIndirimKurali`, `AsistanGorevi`, `ListeFormu<T>`, `DuzenlemeFormu<T>` |
| **Arayüz (interface)** | `IRepository<T>`, `ISiparisRepository`, `IUnitOfWork`, `IUnitOfWorkFactory`, `IIndirimKurali`, `IYapayZekaAsistani` |
| **Çok biçimlilik** | `ServisBase<T>.Dogrula` her serviste farklı kural uygular. `YapayZekaServisi.CalistirAsync(AsistanGorevi)` hangi görev olduğunu bilmeden hepsini çalıştırır. `FiyatHesaplamaServisi` listedeki her `IIndirimKurali`'nı aynı şekilde dener |
| **Generic yapılar** | `IRepository<T>`, `Repository<T>`, `ServisBase<T>`, `ListeFormu<T>`, `DuzenlemeFormu<T>`, `EnumExtensions.TumDegerler<T>()` |
| **Koleksiyonlar / LINQ** | `ICollection<SiparisKalemi>`, `BindingList<T>`, `Dictionary<Type, object>`, durum geçiş tablosu `IReadOnlyDictionary<SiparisDurumu, SiparisDurumu[]>`, raporlarda `GroupBy` / `Sum` / `OrderBy` |
| **Hata yönetimi** | Özel istisnalar: `DogrulamaException`, `IsKuraliException`, `VeriErisimException`, `YapayZekaException`; `try/catch` ile anlaşılır mesajlar; global hata yakalayıcı |
| **Tasarım desenleri** | Repository, Unit of Work, Template Method (`ServisBase<T>.Kaydet`), Strategy (`IIndirimKurali`), Factory (`IUnitOfWorkFactory`) |

**Katmanlı mimari:**

```mermaid
flowchart TB
    UI["<b>KuruTemizleme.UI</b><br>DevExpress formları"]
    BL["<b>KuruTemizleme.Business</b><br>servisler, kurallar, indirim, rapor, yapay zekâ"]
    DA["<b>KuruTemizleme.DataAccess</b><br>EF Core DbContext, Repository&lt;T&gt;, UnitOfWork"]
    EN["<b>KuruTemizleme.Entities</b><br>varlık sınıfları"]
    DB[("SQLite<br>kurutemizleme.db")]
    OL[["Ollama<br>gemma3:4b"]]
    UI --> BL --> DA --> DB
    BL --> OL
    UI -.-> EN
    BL -.-> EN
    DA -.-> EN
```

#### 2.5.3. Activity (Etkinlik) Diyagramı – Siparişin Yaşam Döngüsü

```mermaid
flowchart TD
    A([Başla]) --> B[Müşteri gelir]
    B --> C{Kayıtlı mı?}
    C -- Hayır --> D[Müşteriyi kaydet]
    C -- Evet --> E[Müşteriyi seç]
    D --> E
    E --> F[Ürünleri, hizmetleri ve leke notlarını gir]
    F --> G[Sistem tahmini teslim tarihini hesaplar<br>ve indirim önerir]
    G --> H[Siparişi kaydet<br>numara verilir]
    H --> I{Kapora alınacak mı?}
    I -- Evet --> J[Ödeme al]
    I -- Hayır --> K
    J --> K[Durum: Temizleniyor]
    K --> L{Leke var mı?}
    L -- Evet --> M[Yapay zekâdan leke tavsiyesi al]
    L -- Hayır --> N
    M --> N[Temizlik tamamlanır<br>Durum: Hazır]
    N --> O[Müşteriye 'siparişiniz hazır' mesajı hazırla]
    O --> P[Müşteri gelir]
    P --> Q{Kalan borç var mı?}
    Q -- Evet --> R[Kalan ödemeyi al]
    Q -- Hayır --> S
    R --> S[Durum: Teslim Edildi]
    S --> T([Bitir])
```

#### 2.5.4. Sequence (Sıralama) Diyagramı – Ödeme Alma

```mermaid
sequenceDiagram
    actor T as Tezgâhtar
    participant L as SiparisListeFormu
    participant O as OdemeFormu
    participant S as SiparisServisi
    participant U as UnitOfWork
    participant DB as SQLite

    T->>L: Siparişi seç, "Ödeme Al"
    L->>O: new OdemeFormu(siparis)
    O-->>T: Kalan tutarı göster
    T->>O: Tutarı gir, "Ödemeyi Kaydet"
    O->>S: OdemeAl(siparisId, tutar, tür)
    S->>U: Siparisler.GetirDetayli(id)
    U->>DB: SELECT sipariş + kalemler + ödemeler
    DB-->>U: kayıt
    U-->>S: Siparis
    alt Tutar ≤ 0, sipariş iptal veya tutar > kalan borç
        S-->>O: IsKuraliException / DogrulamaException
        O-->>T: Uyarı mesajı
    else Geçerli
        S->>U: Odemeler'e ekle, Kaydet()
        U->>DB: INSERT INTO Odemeler
        S-->>O: Odeme
        O-->>L: DialogResult.OK
        L->>L: Listeyi ve panoyu yenile
    end
```

#### 2.5.5. Interaction (Etkileşim / İletişim) Diyagramı – Leke Tavsiyesi

Nesneler arasındaki mesajlar sıra numaralarıyla gösterilmiştir.

```mermaid
flowchart LR
    U(["👤 Temizlik Uzmanı"])
    F["LekeTavsiyesiPaneli"]
    Y["YapayZekaServisi"]
    G["LekeTavsiyesiGorevi"]
    O["OllamaAsistani"]
    M[["Ollama<br>gemma3:4b"]]

    U -- "1: ürün, kumaş, renk, leke girer<br>'Tavsiye Al'" --> F
    F -- "2: LekeTavsiyesiAlAsync(...)" --> Y
    Y -- "3: new LekeTavsiyesiGorevi(...)" --> G
    G -- "4: MesajlariOlustur()<br>sistem + kullanıcı mesajı" --> Y
    Y -- "5: SorAsync(mesajlar)" --> O
    O -- "6: POST /api/chat" --> M
    M -- "7: cevap metni" --> O
    O -- "8: string" --> Y
    Y -- "9: tavsiye" --> F
    F -- "10: tavsiyeyi gösterir" --> U
```

---

## 3. PROJE GERÇEKLEŞTİRİLMESİ

### 3.1. Modüllerin ve Tüm Formların Tasarımı

Arayüzün DevExpress bileşenleriyle nasıl kurulduğu adım adım [ARAYUZ_DEVEXPRESS.md](ARAYUZ_DEVEXPRESS.md) belgesinde anlatılmıştır.

#### 3.1.1. Ana Pencere ve Pano

![Ana pencere ve pano](ekran-goruntuleri/01-pano.png)

Program açıldığında ana pencere ve Pano sekmesi gelir. Üstteki Ribbon menüde **İşlemler** (Pano, Yeni Sipariş, Siparişler), **Tanımlar** (Müşteriler, Hizmetler/Fiyatlar, Personel), **Raporlar** ve **Yapay Zekâ** grupları bulunur. Her modül ana pencerede ayrı bir sekmede açılır.

Panoda sekiz özet kartı (aktif sipariş, teslime hazır, geciken, bugün gelen, bugünkü tahsilat, bu ay tahsilat, toplam alacak, müşteri sayısı), son 30 günün tahsilat grafiği, sipariş durumu halka grafiği ve dikkat gerektiren siparişlerin listesi vardır. Listedeki bir siparişe çift tıklanınca sipariş formu açılır. Alttaki durum çubuğu veritabanı yolunu ve yapay zekâ bağlantısını gösterir.

#### 3.1.2. Sipariş Listesi

![Sipariş listesi](ekran-goruntuleri/02-siparis-listesi.png)

Siparişler tarih aralığı ve duruma göre süzülebilir. Geciken siparişler kırmızı, teslime hazır olanlar yeşil görünür. Satırın solundaki **+** işaretiyle siparişin ürünleri ve ödemeleri alt tablo olarak açılır. Araç çubuğundaki düğmeler: Yeni, Düzenle, Sil, Yenile, Excel, PDF, Yazdır, **Durumu İlerlet**, **Ödeme Al**, **İptal Et**, **Müşteri Mesajı (YZ)**.

#### 3.1.3. Sipariş Formu

![Sipariş formu](ekran-goruntuleri/03-siparis-formu.png)

Üst bölümde müşteri (aramalı açılır liste, **+** ile hızlı müşteri ekleme), teslim alan personel, teslim alma ve tahmini teslim tarihleri, açıklama bulunur. Müşterinin notu varsa turuncu renkte gösterilir. Ürünler tablosunda her satır için hizmet, ürün adı, renk, leke notu, adet ve fiyat girilir. Alt bölümde ara toplam, indirim (önerilen indirimle birlikte), toplam, ödenen ve kalan tutar anında hesaplanır. **Leke Tavsiyesi (Yapay Zekâ)** düğmesi seçili ürün için tavsiye penceresini açar.

#### 3.1.4. Ödeme Formu

![Ödeme formu](ekran-goruntuleri/04-odeme-formu.png)

Siparişin toplamını, önceden ödenen ve kalan tutarı gösterir. Alınan tutar, ödeme türü (nakit, kredi kartı, havale/EFT) ve açıklama girilir. Kalan borçtan fazla ödeme kabul edilmez.

#### 3.1.5. Müşteri Listesi ve Müşteri Formu

![Müşteri listesi](ekran-goruntuleri/05-musteriler.png)

![Müşteri formu](ekran-goruntuleri/06-musteri-formu.png)

Müşteri listesinde arama kutusu, sütuna göre sıralama, filtreleme ve gruplama vardır. Müşteri formunda ad, soyad ve telefon zorunludur; e-posta, adres ve notlar isteğe bağlıdır. Eksik veya hatalı bilgide hatalar liste hâlinde gösterilir ve form kapanmaz.

#### 3.1.6. Hizmetler / Fiyatlar

![Hizmet listesi](ekran-goruntuleri/07-hizmetler.png)

Hizmet adı, kategorisi (kuru temizleme, yıkama, ütü, leke çıkarma, tamir, ev tekstili), birim fiyatı, tahmini süresi ve aktiflik durumu yönetilir. Pasif hizmetler yeni siparişlerde seçilemez.

#### 3.1.7. Personel

![Personel listesi](ekran-goruntuleri/08-personel.png)

Personelin adı, telefonu, görevi ve aktiflik durumu yönetilir. Siparişi olan personel silinemez; işten ayrılan personel pasif yapılır.

#### 3.1.8. Raporlar

![Raporlar](ekran-goruntuleri/09-raporlar.png)

Seçilen tarih aralığı için üç sekme: **Hizmet Performansı** (tablo ve çubuk grafik), **Müşteri Raporu** (sipariş sayısı, toplam harcama, borç) ve **Sipariş Raporu**. Her sekme Excel, PDF olarak kaydedilebilir veya yazdırılabilir.

#### 3.1.9. Akıllı Asistan

![Akıllı asistan](ekran-goruntuleri/10-akilli-asistan.png)

İki sekmeden oluşur:
- **İşletme Asistanı:** "Bu hafta en çok hangi hizmet satıldı?" gibi sorular sorulur. Her soruda güncel işletme özeti modele gönderilir, önceki soru-cevaplar hatırlanır.
- **Leke Tavsiyesi:** Ürün, kumaş, renk ve leke bilgisine göre adım adım işlem, malzeme ve riskler önerilir.
Pencerenin üstünde Ollama bağlantı durumu ve **Bağlantıyı Test Et** düğmesi bulunur. Ollama kapalıysa ne yapılması gerektiği yazılır, program çökmez.

#### 3.1.10. Müşteri Mesajı (Yapay Zekâ)

![Müşteri mesajı](ekran-goruntuleri/11-musteri-mesaji.png)

Seçili sipariş için "siparişiniz hazır", "gecikme özrü", "ödeme hatırlatma" veya "teşekkür" mesajı hazırlanır. Mesaj türü siparişin durumuna göre otomatik önerilir. Mesaj düzenlenip **Panoya Kopyala** düğmesiyle kopyalanabilir. Gizlilik için yapay zekâya müşterinin yalnızca adı gönderilir.

#### 3.1.11. Görünüm (Tema)

![Tema seçimi](ekran-goruntuleri/12-tema.png)

Görünüm sekmesindeki galeriden DevExpress temaları seçilebilir; seçim tüm pencerelere hemen uygulanır.

### 3.2. Veritabanı Tasarımı (ER Diyagramı)

Veritabanı, Entity Framework Core'un **Code First** yaklaşımıyla sınıflardan oluşturulur. İlk çalıştırmada veritabanı dosyası yoksa oluşturulur ve örnek veri (13 hizmet, 4 personel, 8 müşteri, son 30 güne yayılmış 28 sipariş) eklenir.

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

**Tablolar ve ilişkiler:**
- **Musteriler – Siparisler (1-N):** Silme davranışı `Restrict`: siparişi olan müşteri silinemez.
- **Personeller – Siparisler (1-N, isteğe bağlı):** Siparişi teslim alan personel. Silme davranışı `SetNull`.
- **Siparisler – SiparisKalemleri (1-N):** Bir siparişte birden fazla ürün olabilir. Silme davranışı `Cascade`.
- **HizmetTurleri – SiparisKalemleri (1-N):** Silme davranışı `Restrict`: kullanılmış hizmet silinemez.
- **Siparisler – Odemeler (1-N):** Kısmi ödeme (kapora) desteği. Silme davranışı `Cascade`.
- **Benzersiz indeksler:** `Musteriler.Telefon`, `Siparisler.SiparisNo`, `HizmetTurleri.Ad`. Sorgu hızı için `Siparisler.Durum` üzerinde de indeks var.
- **Fiyat geçmişi:** Kalemdeki `BirimFiyat`, sipariş anındaki fiyatın kopyasıdır. Hizmetin fiyatı sonradan değişse bile eski siparişlerin tutarı değişmez.
- **Hesaplanan alanlar saklanmaz:** Toplam tutar, kalan borç ve gecikme sınıf içinde hesaplanır; veri tekrarı ve tutarsızlık oluşmaz.
- **Enum'lar** (durum, ödeme türü, kategori, görev) tamsayı olarak saklanır.

### 3.3. Çıktılar & Raporlar

Tüm liste ekranlarında (Siparişler, Müşteriler, Hizmetler, Personel) ve Raporlar ekranının üç sekmesinde şu çıktılar alınabilir:

| Çıktı | Nasıl alınır? |
|---|---|
| **PDF** | "PDF" düğmesi → dosya yeri seçilir → kaydedildikten sonra açılsın mı diye sorulur |
| **Excel (.xlsx)** | "Excel" düğmesi |
| **Yazdırma** | "Yazdır" düğmesi → baskı önizleme penceresi (sayfa ayarı, yazıcı seçimi, oradan da PDF'e aktarma) |

Tabloda uygulanan arama, filtre, sıralama, gruplama ve toplamlar çıktıya da aynen yansır.

![PDF çıktısı](ekran-goruntuleri/13-pdf-cikti.png)

---

## 4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER

### 4.1. Proje Planında Yapılması Planlanmış Ancak Eksik Kalan Modüllerin Listesi

- **Kullanıcı girişi ve yetkilendirme:** Tezgâhtarın raporları, fiyatları ve personeli görememesi gibi rol bazlı kısıtlar planlandı ancak eklenmedi. Şu an programı açan herkes tüm ekranlara erişebilir.
- **Sipariş fişi yazdırma:** Müşteriye verilecek, sipariş numarası ve ürünleri içeren küçük fiş çıktısı yapılmadı. Liste çıktıları alınabiliyor ancak tek siparişe özel fiş tasarımı yok.

### 4.2. Projeye Eklenmesi İçeriği Zenginleştirecek Modüllerin Listesi

- **SMS / WhatsApp entegrasyonu:** Yapay zekânın hazırladığı mesajın müşteriye doğrudan gönderilmesi (şu an kopyalanıp elle gönderiliyor).
- **Barkod / QR kod:** Fişe ve ürün etiketine barkod basılıp okuyucuyla siparişin bulunması.
- **Çoklu şube ve sunucu veritabanı:** SQLite yerine SQL Server/PostgreSQL ile birden fazla şubenin aynı veriyi kullanması.
- **Gider takibi ve kâr raporu:** Malzeme ve personel giderlerinin girilip net kârın hesaplanması.
- **Randevulu teslim alma / kurye modülü:** Evden ürün alma randevularının ve kurye rotasının planlanması.
- **Otomatik yedekleme:** Veritabanı dosyasının belirli aralıklarla yedeklenmesi.

---

## 5. PROJE TESLİM

Kaynak kodlar GitHub deposundadır: https://github.com/halenazsari/KuruTemizlemeTakipSistemi

Kurulum dosyası (setup .exe), deponun **Releases** bölümünde yer alır.

### 5.1. Kurulum Dosyasının Oluşturulması (geliştirici için)

Kurulum dosyası **Inno Setup 6** ile oluşturulur. Gerekli dosyalar depodaki `kurulum/` klasöründedir.

1. **Inno Setup 6**'yı https://jrsoftware.org/isdl.php adresinden indirip kurun.
2. Depodaki `kurulum\kurulum-olustur.bat` dosyasına çift tıklayın. Betik iki iş yapar:
   - `dotnet publish` ile programı, **.NET kurulu olmayan bilgisayarlarda da çalışacak** şekilde (self-contained, win-x64) `publish` klasörüne hazırlar.
   - `kurulum\KuruTemizleme.iss` betiğini derleyerek `cikti\KuruTemizleme_Kurulum_1.0.0.exe` dosyasını oluşturur.
3. Oluşan `.exe` dosyası GitHub'da **Releases → Create a new release** ile yüklenir.

![Kurulum dosyası oluşturma](ekran-goruntuleri/20-kurulum-olusturma.png)

### 5.2. Programın Kurulması (kullanıcı için)

1. **Releases** bölümünden `KuruTemizleme_Kurulum_1.0.0.exe` dosyasını indirin.

2. Dosyayı çalıştırın. Windows "Bilinmeyen yayımcı" uyarısı verirse **Ek bilgi → Yine de çalıştır**'a tıklayın (kurulum dosyası dijital olarak imzalanmamıştır).

   ![Windows uyarısı](ekran-goruntuleri/21-kurulum-uyari.png)

3. Kurulum klasörünü onaylayın. Program, kullanıcı klasörüne (`%LocalAppData%\Programs\KuruTemizleme`) kurulur; **yönetici izni gerekmez**.

   ![Kurulum klasörü](ekran-goruntuleri/22-kurulum-klasor.png)

4. İsterseniz **Masaüstü kısayolu oluştur** seçeneğini işaretleyin, **İleri** ve **Kur**'a tıklayın.

   ![Ek görevler](ekran-goruntuleri/23-kurulum-gorevler.png)

5. Kurulum bitince **Kuru Temizleme Takip Sistemi'ni çalıştır** seçiliyken **Son**'a tıklayın.

   ![Kurulum tamamlandı](ekran-goruntuleri/24-kurulum-son.png)

6. İlk açılışta veritabanı (`Veri\kurutemizleme.db`) örnek verilerle otomatik oluşturulur. Başka bir kurulum gerekmez.

**Kaldırma:** Windows **Ayarlar → Uygulamalar → Yüklü uygulamalar** listesinden *Kuru Temizleme Takip Sistemi* kaldırılabilir.

### 5.3. Yapay Zekâ Özelliği İçin (isteğe bağlı)

Yapay zekâ olmadan programın geri kalanı tam çalışır. Yapay zekâ özelliklerini kullanmak için:

1. https://ollama.com/download adresinden Ollama'yı kurun.
2. Komut isteminde modeli indirin:
   ```
   ollama pull gemma3:4b
   ```
3. Programı yeniden açın. Durum çubuğunda **"Yapay zekâ: hazır"** yazar.

Ollama başka bir bilgisayardaysa, programın kurulduğu klasördeki `appsettings.example.json` dosyası `appsettings.json` adıyla kopyalanıp içindeki `OllamaAdresi` değeri değiştirilir.

### 5.4. Kaynak Koddan Çalıştırma

1. Visual Studio 2026'da **.NET masaüstü geliştirme** iş yükünü ve DevExpress WinForms'u (deneme sürümü yeterlidir) kurun.
2. Depoyu klonlayın ve `KuruTemizleme.sln` dosyasını açın.
3. Başlangıç projesi olarak `KuruTemizleme.UI`'yı seçip **F5** ile çalıştırın.
4. Testler: **Test → Test Gezgini → Tümünü Çalıştır** (72 test).

---

## 6. SONUÇ

> _Bu bölüm geliştirici tarafından kendi değerlendirmesiyle yazılacaktır. Aşağıdaki maddeler yazarken yararlanılabilecek gerçek bilgilerdir._

### 6.1. Projenin Genel Değerlendirmesi

**Artıları**
- Bir kuru temizleme işletmesinin günlük işleyişini (sipariş, ödeme, teslim, rapor) baştan sona kapsıyor.
- İş kuralları (teslim–ödeme ilişkisi, silme kısıtları, durum geçişleri) tek bir katmanda toplandığı için hiçbir ekranda atlanmıyor.
- Katmanlı mimari ve arayüzler sayesinde veritabanı veya yapay zekâ sağlayıcısı değiştirilmek istenirse yalnızca ilgili katman değişir.
- 72 otomatik test ile kuralların ve ekranların doğru çalıştığı her değişiklikten sonra kontrol edilebiliyor.
- Yapay zekâ yerel çalıştığı için ücretsiz ve müşteri verisi internete çıkmıyor.

**Eksileri**
- Kullanıcı girişi ve yetkilendirme yok.
- SQLite tek bilgisayar için uygun; aynı anda birden fazla bilgisayardan kullanım için sunucu veritabanı gerekir.
- Yapay zekâ özellikleri için Ollama'nın ayrıca kurulması ve yeterli belleğe (en az 8 GB RAM) sahip bir bilgisayar gerekir.
- DevExpress ücretli bir kütüphanedir; ticari kullanımda lisans gerekir.

**Tercih edilme sebebi**
- Kâğıt fiş yerine sipariş ve borç takibini dijitalleştirir, geciken siparişleri otomatik gösterir.
- Kurulumu kolaydır: ayrı bir veritabanı sunucusu gerekmez, tek kurulum dosyasıyla çalışır.
- Leke tavsiyesi ve müşteri mesajı gibi yapay zekâ özellikleri benzer basit programlarda bulunmaz.

### 6.2. Projenin Geliştirme Süresi Boyunca Katkısı

_(Kendi cümlelerinizle yazın. Örneğin: katmanlı mimariyi, generic repository ve Unit of Work desenini, EF Core ile ilişkili tabloları, DevExpress bileşenlerini, otomatik test yazmayı, Git ile sürüm kontrolünü ve yerel bir yapay zekâ modelini bir uygulamaya bağlamayı öğrenmek; karşılaşılan sorunlar ve nasıl çözüldükleri.)_

**Karşılaşılan bazı teknik sorunlar ve çözümleri:**
- **SQLite'ta ondalık sayılar:** SQLite `decimal` türünü metin olarak sakladığı için veritabanında `SUM` ve `ORDER BY` yanlış sonuç verir. Tutar toplama ve sıralama, veriler belleğe alındıktan sonra LINQ ile yapıldı.
- **Sipariş güncellerken ilişkili kayıtlar:** Arayüzden gelen nesne doğrudan kaydedilince EF Core bağlı müşteri ve hizmetleri yeni kayıt sanıyordu. Siparişin temiz bir kopyası kaydedildi; güncellemede mevcut kayıt okunup kalemler tek tek eşitlendi.
- **Ekran ölçeği:** Yüksek ölçekli ekranlarda pano kartları kesiliyor, küçük pencerede grafikler eziliyordu. Boyutlar ekran ölçeğine göre büyütüldü, pano kaydırılabilir yapıldı.
- **Yapay zekânın kapalı olması:** Ollama çalışmıyorsa program donmamalı. İstekler `async` yapıldı, bağlantı kontrolü eklendi, hatalar ne yapılacağını anlatan mesajlara çevrildi.

---

## 7. KAYNAKLAR

- Microsoft, *Entity Framework Core Documentation* – https://learn.microsoft.com/ef/core/
- Microsoft, *Windows Forms Documentation* – https://learn.microsoft.com/dotnet/desktop/winforms/
- Microsoft, *.NET Application Publishing* – https://learn.microsoft.com/dotnet/core/deploying/
- DevExpress, *WinForms Controls Documentation* – https://docs.devexpress.com/WindowsForms/
- Ollama, *API Documentation* – https://github.com/ollama/ollama/blob/main/docs/api.md
- SQLite – https://www.sqlite.org/docs.html
- xUnit – https://xunit.net/
- Inno Setup – https://jrsoftware.org/ishelp/
- Mermaid (rapordaki diyagramlar) – https://mermaid.js.org/
- Proje deposu – https://github.com/halenazsari/KuruTemizlemeTakipSistemi

### Yapay Zekâ Kullanımı Beyanı

- **Kod yardımı:** Proje geliştirilirken yapay zekâ destekli kodlama aracından (Claude) yararlanılmıştır. Mimari, kod, testler ve bu raporun taslağının hazırlanmasında bu araçtan yardım alınmış; üretilen kod incelenmiş, derlenmiş ve testlerle doğrulanmıştır.
- **Uygulama özelliği:** Uygulamadaki yapay zekâ özellikleri bilgisayarda yerel çalışan Ollama modeliyle (gemma3:4b) çalışır.
