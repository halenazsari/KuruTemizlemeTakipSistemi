using KuruTemizleme.Business.Hatalar;
using KuruTemizleme.Business.Indirim;
using KuruTemizleme.DataAccess;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Servisler;

/// <summary>
/// Siparişin yaşam döngüsünü yönetir: oluşturma, düzenleme, durum değişikliği,
/// ödeme alma ve iptal. Tüm iş kuralları bu sınıftadır; arayüz yalnızca çağırır.
/// </summary>
public class SiparisServisi : ServisBase<Siparis>
{
    public const string SiparisNoOneki = "KT-";

    /// <summary>Her durumdan geçilebilecek sonraki durumlar.</summary>
    private static readonly IReadOnlyDictionary<SiparisDurumu, SiparisDurumu[]> DurumGecisleri =
        new Dictionary<SiparisDurumu, SiparisDurumu[]>
        {
            [SiparisDurumu.TeslimAlindi] = new[] { SiparisDurumu.Temizleniyor, SiparisDurumu.Iptal },
            [SiparisDurumu.Temizleniyor] = new[] { SiparisDurumu.Hazir, SiparisDurumu.Iptal },
            [SiparisDurumu.Hazir] = new[] { SiparisDurumu.TeslimEdildi, SiparisDurumu.Temizleniyor, SiparisDurumu.Iptal },
            [SiparisDurumu.TeslimEdildi] = Array.Empty<SiparisDurumu>(),
            [SiparisDurumu.Iptal] = Array.Empty<SiparisDurumu>()
        };

    private readonly FiyatHesaplamaServisi _fiyatHesaplama;

    public SiparisServisi(IUnitOfWorkFactory fabrika, FiyatHesaplamaServisi? fiyatHesaplama = null)
        : base(fabrika)
    {
        _fiyatHesaplama = fiyatHesaplama ?? FiyatHesaplamaServisi.Varsayilan();
    }

    // ---------------------------------------------------------------- Sorgular

    public List<Siparis> Listele(DateTime? baslangic = null, DateTime? bitis = null, SiparisDurumu? durum = null)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        return uow.Siparisler.GetirDetayli(baslangic, bitis, durum);
    }

    public List<Siparis> AktifSiparisler() => Listele().Where(s => s.AktifMi).ToList();

    public List<Siparis> MusteriSiparisleri(int musteriId) =>
        Listele().Where(s => s.MusteriId == musteriId).ToList();

    public Siparis? GetirDetayli(int id)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        return uow.Siparisler.GetirDetayli(id);
    }

    public override Siparis? GetirId(int id) => GetirDetayli(id);

    public static IReadOnlyList<SiparisDurumu> IzinVerilenDurumlar(SiparisDurumu mevcut) => DurumGecisleri[mevcut];

    public static bool GecisGecerliMi(SiparisDurumu mevcut, SiparisDurumu yeni) => DurumGecisleri[mevcut].Contains(yeni);

    /// <summary>Kalemlerdeki en uzun hizmet süresine göre tahmini teslim tarihi.</summary>
    public static DateTime TahminiTeslimHesapla(DateTime teslimAlma, IEnumerable<HizmetTuru> hizmetler)
    {
        int gun = hizmetler.Select(h => h.TahminiSureGun).DefaultIfEmpty(1).Max();
        return teslimAlma.Date.AddDays(Math.Max(gun, 0));
    }

    /// <summary>Müşteriye uygulanabilecek en avantajlı indirimi hesaplar (kaydetmez).</summary>
    public IndirimSonucu IndirimOner(Siparis siparis)
    {
        ArgumentNullException.ThrowIfNull(siparis);
        if (siparis.MusteriId == 0 || siparis.Kalemler.Count == 0)
            return IndirimSonucu.Yok;

        using IUnitOfWork uow = Fabrika.Olustur();
        int oncekiSiparis = uow.Siparisler.Say(s =>
            s.MusteriId == siparis.MusteriId && s.Id != siparis.Id && s.Durum != SiparisDurumu.Iptal);
        return _fiyatHesaplama.EnIyiIndirim(new IndirimBaglami(siparis, oncekiSiparis));
    }

    // ---------------------------------------------------------------- Kaydetme

    protected override void Dogrula(Siparis kayit, DogrulamaSonucu sonuc, IUnitOfWork uow)
    {
        sonuc.Kontrol(kayit.MusteriId > 0, "Müşteri seçilmelidir.")
             .Kontrol(kayit.Kalemler.Count > 0, "Siparişte en az bir ürün olmalıdır.")
             .Kontrol(kayit.TahminiTeslimTarihi.Date >= kayit.TeslimAlmaTarihi.Date,
                      "Tahmini teslim tarihi, teslim alma tarihinden önce olamaz.")
             .Kontrol(kayit.IndirimTutari >= 0, "İndirim tutarı negatif olamaz.")
             .Kontrol(kayit.IndirimTutari <= kayit.AraToplam, "İndirim, ara toplamdan büyük olamaz.")
             .Uzunluk(kayit.Aciklama, "Açıklama", 500)
             .Uzunluk(kayit.IndirimAciklamasi, "İndirim açıklaması", 200);

        int sira = 1;
        foreach (SiparisKalemi kalem in kayit.Kalemler)
        {
            string ad = $"{sira}. ürün";
            sonuc.Kontrol(kalem.HizmetTuruId > 0, $"{ad}: hizmet seçilmelidir.")
                 .Zorunlu(kalem.UrunAdi, $"{ad}: ürün adı", 100)
                 .Kontrol(kalem.Adet is >= 1 and <= 999, $"{ad}: adet 1-999 arasında olmalıdır.")
                 .Kontrol(kalem.BirimFiyat >= 0, $"{ad}: birim fiyat negatif olamaz.")
                 .Uzunluk(kalem.Renk, $"{ad}: renk", 30)
                 .Uzunluk(kalem.LekeNotu, $"{ad}: leke notu", 250);
            sira++;
        }

        if (kayit.MusteriId > 0 && !uow.Musteriler.VarMi(m => m.Id == kayit.MusteriId))
            sonuc.Ekle("Seçilen müşteri bulunamadı.");
        if (kayit.PersonelId is > 0 && !uow.Personeller.VarMi(p => p.Id == kayit.PersonelId))
            sonuc.Ekle("Seçilen personel bulunamadı.");
    }

    /// <summary>
    /// Yeni siparişi ekler ya da mevcut siparişi kalemleriyle birlikte günceller.
    /// Gelen nesne arayüzden geldiği için doğrudan eklenmez; temiz bir kopyası kaydedilir
    /// (aksi halde EF, bağlı Musteri/HizmetTuru nesnelerini de yeniden eklemeye çalışır).
    /// </summary>
    public override Siparis Kaydet(Siparis kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        using IUnitOfWork uow = Fabrika.Olustur();

        var sonuc = new DogrulamaSonucu();
        Dogrula(kayit, sonuc, uow);
        sonuc.HataVarsaFirlat();

        Siparis hedef;
        if (kayit.YeniKayitMi)
        {
            hedef = new Siparis
            {
                SiparisNo = YeniSiparisNo(uow, kayit.TeslimAlmaTarihi),
                Durum = SiparisDurumu.TeslimAlindi
            };
            AlanlariKopyala(kayit, hedef);
            foreach (SiparisKalemi kalem in kayit.Kalemler)
                hedef.Kalemler.Add(KalemKopyala(kalem, new SiparisKalemi()));
            uow.Siparisler.Ekle(hedef);
        }
        else
        {
            hedef = uow.Siparisler.GetirDetayli(kayit.Id, takip: true)
                    ?? throw new IsKuraliException("Güncellenmek istenen sipariş bulunamadı.");
            if (!hedef.AktifMi)
                throw new IsKuraliException(
                    $"{hedef.Durum.GorunenAd()} durumundaki sipariş düzenlenemez.");

            AlanlariKopyala(kayit, hedef);
            KalemleriEsitle(kayit, hedef, uow);

            if (hedef.ToplamTutar < hedef.OdenenTutar)
                throw new IsKuraliException(
                    $"Yeni toplam ({hedef.ToplamTutar:N2} ₺), alınan ödemeden ({hedef.OdenenTutar:N2} ₺) az olamaz.");
        }

        uow.Kaydet();

        // Arayüzdeki nesne yeni Id ve numarayı görsün
        kayit.Id = hedef.Id;
        kayit.SiparisNo = hedef.SiparisNo;
        kayit.Durum = hedef.Durum;
        return kayit;
    }

    private static void AlanlariKopyala(Siparis kaynak, Siparis hedef)
    {
        hedef.MusteriId = kaynak.MusteriId;
        hedef.PersonelId = kaynak.PersonelId is > 0 ? kaynak.PersonelId : null;
        hedef.TeslimAlmaTarihi = kaynak.TeslimAlmaTarihi;
        hedef.TahminiTeslimTarihi = kaynak.TahminiTeslimTarihi;
        hedef.IndirimTutari = kaynak.IndirimTutari;
        hedef.IndirimAciklamasi = kaynak.IndirimTutari > 0 ? kaynak.IndirimAciklamasi : null;
        hedef.Aciklama = kaynak.Aciklama;
    }

    private static SiparisKalemi KalemKopyala(SiparisKalemi kaynak, SiparisKalemi hedef)
    {
        hedef.HizmetTuruId = kaynak.HizmetTuruId;
        hedef.UrunAdi = kaynak.UrunAdi.Trim();
        hedef.Renk = kaynak.Renk;
        hedef.LekeNotu = kaynak.LekeNotu;
        hedef.Adet = kaynak.Adet;
        hedef.BirimFiyat = kaynak.BirimFiyat;
        return hedef;
    }

    /// <summary>Silinen kalemleri kaldırır, değişenleri günceller, yenileri ekler.</summary>
    private static void KalemleriEsitle(Siparis kaynak, Siparis hedef, IUnitOfWork uow)
    {
        var gelenIdler = kaynak.Kalemler.Where(k => !k.YeniKayitMi).Select(k => k.Id).ToHashSet();

        foreach (SiparisKalemi silinecek in hedef.Kalemler.Where(k => !gelenIdler.Contains(k.Id)).ToList())
        {
            hedef.Kalemler.Remove(silinecek);
            uow.SiparisKalemleri.Sil(silinecek);
        }

        foreach (SiparisKalemi gelen in kaynak.Kalemler)
        {
            SiparisKalemi? mevcut = gelen.YeniKayitMi ? null : hedef.Kalemler.FirstOrDefault(k => k.Id == gelen.Id);
            if (mevcut != null)
            {
                KalemKopyala(gelen, mevcut);
                // Hizmet değiştiyse eski navigasyon nesnesi yanıltmasın
                if (mevcut.HizmetTuru?.Id != mevcut.HizmetTuruId)
                    mevcut.HizmetTuru = null;
            }
            else
            {
                hedef.Kalemler.Add(KalemKopyala(gelen, new SiparisKalemi()));
            }
        }
    }

    /// <summary>KT-yyyyMMdd-NNN biçiminde, gün içinde artan sipariş numarası.</summary>
    private static string YeniSiparisNo(IUnitOfWork uow, DateTime tarih)
    {
        string gunOneki = $"{SiparisNoOneki}{tarih:yyyyMMdd}-";
        string? son = uow.Siparisler.SonSiparisNo(gunOneki);

        int sira = 1;
        if (son != null && int.TryParse(son[gunOneki.Length..], out int sonSira))
            sira = sonSira + 1;

        return $"{gunOneki}{sira:000}";
    }

    // ---------------------------------------------------------------- Durum / ödeme

    public void DurumDegistir(int siparisId, SiparisDurumu yeniDurum)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        Siparis siparis = uow.Siparisler.GetirDetayli(siparisId, takip: true)
                          ?? throw new IsKuraliException("Sipariş bulunamadı.");

        if (siparis.Durum == yeniDurum)
            return;

        if (!GecisGecerliMi(siparis.Durum, yeniDurum))
            throw new IsKuraliException(
                $"Sipariş '{siparis.Durum.GorunenAd()}' durumundan '{yeniDurum.GorunenAd()}' durumuna geçirilemez.");

        switch (yeniDurum)
        {
            case SiparisDurumu.TeslimEdildi when !siparis.OdendiMi:
                throw new IsKuraliException(
                    $"Siparişin {siparis.KalanTutar:N2} ₺ ödemesi kaldı. Teslim etmeden önce ödemeyi alın.");
            case SiparisDurumu.TeslimEdildi:
                siparis.TeslimTarihi = DateTime.Now;
                break;
            case SiparisDurumu.Iptal when siparis.OdenenTutar > 0:
                throw new IsKuraliException(
                    $"Bu siparişe {siparis.OdenenTutar:N2} ₺ ödeme alınmış. İptal etmeden önce ödemeyi iade edip kaydını silin.");
        }

        siparis.Durum = yeniDurum;
        uow.Kaydet();
    }

    public Odeme OdemeAl(int siparisId, decimal tutar, OdemeTuru odemeTuru, string? aciklama = null)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        Siparis siparis = uow.Siparisler.GetirDetayli(siparisId, takip: true)
                          ?? throw new IsKuraliException("Sipariş bulunamadı.");

        new DogrulamaSonucu()
            .Kontrol(tutar > 0, "Ödeme tutarı sıfırdan büyük olmalıdır.")
            .Kontrol(Enum.IsDefined(odemeTuru), "Geçerli bir ödeme türü seçin.")
            .Uzunluk(aciklama, "Açıklama", 200)
            .HataVarsaFirlat();

        if (siparis.Durum == SiparisDurumu.Iptal)
            throw new IsKuraliException("İptal edilmiş siparişe ödeme alınamaz.");
        if (siparis.OdendiMi)
            throw new IsKuraliException("Bu siparişin ödemesi zaten tamamlanmış.");
        if (tutar > siparis.KalanTutar)
            throw new IsKuraliException(
                $"Ödeme tutarı kalan borçtan ({siparis.KalanTutar:N2} ₺) fazla olamaz.");

        var odeme = new Odeme
        {
            Tutar = tutar,
            OdemeTuru = odemeTuru,
            OdemeTarihi = DateTime.Now,
            Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim()
        };
        siparis.Odemeler.Add(odeme);
        uow.Kaydet();
        return odeme;
    }

    public void OdemeSil(int odemeId)
    {
        using IUnitOfWork uow = Fabrika.Olustur();
        Odeme odeme = uow.Odemeler.GetirId(odemeId) ?? throw new IsKuraliException("Ödeme bulunamadı.");
        Siparis? siparis = uow.Siparisler.GetirId(odeme.SiparisId);
        if (siparis?.Durum == SiparisDurumu.TeslimEdildi)
            throw new IsKuraliException("Teslim edilmiş siparişin ödemesi silinemez.");

        uow.Odemeler.Sil(odeme);
        uow.Kaydet();
    }

    protected override void SilmeOncesiKontrol(Siparis kayit, IUnitOfWork uow)
    {
        if (uow.Odemeler.VarMi(o => o.SiparisId == kayit.Id))
            throw new IsKuraliException("Ödemesi alınmış sipariş silinemez; bunun yerine iptal edin.");
        if (kayit.Durum == SiparisDurumu.TeslimEdildi)
            throw new IsKuraliException("Teslim edilmiş sipariş silinemez.");
    }
}
