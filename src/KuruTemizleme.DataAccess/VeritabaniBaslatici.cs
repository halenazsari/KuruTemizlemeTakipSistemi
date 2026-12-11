using KuruTemizleme.Entities;

namespace KuruTemizleme.DataAccess;

/// <summary>
/// Veritabanı yoksa oluşturur; tablolar boşsa demo için örnek veri ekler.
/// </summary>
public static class VeritabaniBaslatici
{
    /// <returns>Veritabanı yeni oluşturulduysa true.</returns>
    public static bool Baslat(KuruTemizlemeDbContext context, bool ornekVeriEkle)
    {
        bool yeniOlusturuldu = context.Database.EnsureCreated();

        if (ornekVeriEkle && !context.HizmetTurleri.Any())
            OrnekVeriEkle(context);

        return yeniOlusturuldu;
    }

    private static void OrnekVeriEkle(KuruTemizlemeDbContext context)
    {
        var hizmetler = new List<HizmetTuru>
        {
            new() { Ad = "Takım Elbise Kuru Temizleme", Kategori = HizmetKategorisi.KuruTemizleme, BirimFiyat = 450, TahminiSureGun = 3 },
            new() { Ad = "Ceket Kuru Temizleme", Kategori = HizmetKategorisi.KuruTemizleme, BirimFiyat = 280, TahminiSureGun = 2 },
            new() { Ad = "Pantolon Kuru Temizleme", Kategori = HizmetKategorisi.KuruTemizleme, BirimFiyat = 180, TahminiSureGun = 2 },
            new() { Ad = "Mont / Kaban Kuru Temizleme", Kategori = HizmetKategorisi.KuruTemizleme, BirimFiyat = 520, TahminiSureGun = 3 },
            new() { Ad = "Abiye / Gelinlik Temizleme", Kategori = HizmetKategorisi.KuruTemizleme, BirimFiyat = 1250, TahminiSureGun = 5 },
            new() { Ad = "Gömlek Yıkama + Ütü", Kategori = HizmetKategorisi.Yikama, BirimFiyat = 120, TahminiSureGun = 1 },
            new() { Ad = "Gömlek Ütü", Kategori = HizmetKategorisi.Utu, BirimFiyat = 70, TahminiSureGun = 1 },
            new() { Ad = "Pantolon Ütü", Kategori = HizmetKategorisi.Utu, BirimFiyat = 80, TahminiSureGun = 1 },
            new() { Ad = "Özel Leke Çıkarma", Kategori = HizmetKategorisi.LekeCikarma, BirimFiyat = 200, TahminiSureGun = 2 },
            new() { Ad = "Paça / Etek Boyu Kısaltma", Kategori = HizmetKategorisi.Tamir, BirimFiyat = 220, TahminiSureGun = 2 },
            new() { Ad = "Fermuar Değişimi", Kategori = HizmetKategorisi.Tamir, BirimFiyat = 250, TahminiSureGun = 2 },
            new() { Ad = "Yorgan / Battaniye Yıkama", Kategori = HizmetKategorisi.EvTekstili, BirimFiyat = 600, TahminiSureGun = 4 },
            new() { Ad = "Perde Yıkama (m²)", Kategori = HizmetKategorisi.EvTekstili, BirimFiyat = 90, TahminiSureGun = 3 }
        };
        context.HizmetTurleri.AddRange(hizmetler);

        var personeller = new List<Personel>
        {
            new() { Ad = "Ayşe", Soyad = "Kaya", Telefon = "05321110011", Gorev = PersonelGorevi.Yonetici },
            new() { Ad = "Mehmet", Soyad = "Demir", Telefon = "05321110022", Gorev = PersonelGorevi.Tezgahtar },
            new() { Ad = "Zeynep", Soyad = "Arslan", Telefon = "05321110033", Gorev = PersonelGorevi.TemizlikUzmani },
            new() { Ad = "Emre", Soyad = "Çelik", Telefon = "05321110044", Gorev = PersonelGorevi.Kurye }
        };
        context.Personeller.AddRange(personeller);

        var musteriler = new List<Musteri>
        {
            new() { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "05551234501", Eposta = "ahmet.yilmaz@example.com", Adres = "Merkez Mah. No:12" },
            new() { Ad = "Elif", Soyad = "Şahin", Telefon = "05551234502", Notlar = "Gömlekleri askıda istiyor." },
            new() { Ad = "Can", Soyad = "Öztürk", Telefon = "05551234503", Eposta = "can.ozturk@example.com" },
            new() { Ad = "Merve", Soyad = "Aydın", Telefon = "05551234504", Adres = "Cumhuriyet Cad. No:5 D:3" },
            new() { Ad = "Burak", Soyad = "Koç", Telefon = "05551234505" },
            new() { Ad = "Selin", Soyad = "Kurt", Telefon = "05551234506", Notlar = "Hassas kumaşlar için önceden aranmalı." },
            new() { Ad = "Oğuz", Soyad = "Polat", Telefon = "05551234507" },
            new() { Ad = "Deniz", Soyad = "Erdoğan", Telefon = "05551234508", Eposta = "deniz@example.com" }
        };
        context.Musteriler.AddRange(musteriler);
        context.SaveChanges();

        // Son 30 güne yayılmış, farklı durumlarda örnek siparişler
        var rastgele = new Random(219);
        string[] urunler = { "Gömlek", "Takım elbise", "Pantolon", "Ceket", "Mont", "Elbise", "Kaban", "Yorgan", "Perde" };
        string[] renkler = { "Beyaz", "Lacivert", "Siyah", "Gri", "Bej", "Mavi" };
        string?[] lekeler = { null, null, null, "Yakada sararma", "Kahve lekesi", "Yağ lekesi", "Mürekkep lekesi", "Şarap lekesi" };

        for (int i = 0; i < 28; i++)
        {
            DateTime alinma = DateTime.Today.AddDays(-rastgele.Next(0, 30)).AddHours(9 + rastgele.Next(0, 9));
            var siparis = new Siparis
            {
                SiparisNo = $"KT-{alinma:yyyyMMdd}-{i + 1:000}",
                MusteriId = musteriler[rastgele.Next(musteriler.Count)].Id,
                PersonelId = personeller[rastgele.Next(2)].Id,
                TeslimAlmaTarihi = alinma,
                OlusturmaTarihi = alinma
            };

            int kalemSayisi = rastgele.Next(1, 4);
            int enUzunSure = 1;
            for (int k = 0; k < kalemSayisi; k++)
            {
                var hizmet = hizmetler[rastgele.Next(hizmetler.Count)];
                enUzunSure = Math.Max(enUzunSure, hizmet.TahminiSureGun);
                siparis.Kalemler.Add(new SiparisKalemi
                {
                    HizmetTuruId = hizmet.Id,
                    UrunAdi = urunler[rastgele.Next(urunler.Length)],
                    Renk = renkler[rastgele.Next(renkler.Length)],
                    LekeNotu = lekeler[rastgele.Next(lekeler.Length)],
                    Adet = rastgele.Next(1, 4),
                    BirimFiyat = hizmet.BirimFiyat,
                    OlusturmaTarihi = alinma
                });
            }
            siparis.TahminiTeslimTarihi = alinma.Date.AddDays(enUzunSure);

            // Eski siparişler çoğunlukla teslim edilmiş, yeniler hâlâ işlemde
            int gunOnce = (DateTime.Today - alinma.Date).Days;
            siparis.Durum = gunOnce switch
            {
                > 6 => rastgele.Next(10) == 0 ? SiparisDurumu.Iptal : SiparisDurumu.TeslimEdildi,
                > 3 => (SiparisDurumu)rastgele.Next(2, 4),
                _ => (SiparisDurumu)rastgele.Next(0, 3)
            };

            decimal toplam = siparis.Kalemler.Sum(k => k.Tutar);
            if (siparis.Durum == SiparisDurumu.TeslimEdildi)
            {
                siparis.TeslimTarihi = siparis.TahminiTeslimTarihi.AddHours(rastgele.Next(10, 19));
                siparis.Odemeler.Add(new Odeme
                {
                    Tutar = toplam,
                    OdemeTarihi = siparis.TeslimTarihi.Value,
                    OdemeTuru = (OdemeTuru)rastgele.Next(0, 3),
                    OlusturmaTarihi = siparis.TeslimTarihi.Value
                });
            }
            else if (siparis.Durum != SiparisDurumu.Iptal && rastgele.Next(3) == 0)
            {
                siparis.Odemeler.Add(new Odeme
                {
                    Tutar = Math.Round(toplam / 2, 0),
                    OdemeTarihi = alinma,
                    OdemeTuru = OdemeTuru.Nakit,
                    Aciklama = "Kapora",
                    OlusturmaTarihi = alinma
                });
            }

            context.Siparisler.Add(siparis);
        }

        context.SaveChanges();
    }
}
