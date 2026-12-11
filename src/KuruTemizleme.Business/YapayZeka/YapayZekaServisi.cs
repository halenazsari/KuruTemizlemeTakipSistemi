using KuruTemizleme.Business.Raporlar;
using KuruTemizleme.Business.YapayZeka.Gorevler;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.YapayZeka;

/// <summary>
/// Arayüzün kullandığı yapay zekâ özellikleri. Görevi hazırlar, asistana gönderir,
/// serbest sohbet geçmişini tutar. Asistan arayüz (IYapayZekaAsistani) üzerinden
/// alındığı için testlerde sahte bir asistanla çalıştırılabilir.
/// </summary>
public class YapayZekaServisi
{
    /// <summary>Sohbette modele gönderilecek en fazla geçmiş mesaj (bağlam şişmesin).</summary>
    public const int EnFazlaGecmisMesaj = 12;

    private readonly IYapayZekaAsistani _asistan;
    private readonly RaporServisi _raporServisi;
    private readonly List<SohbetMesaji> _sohbetGecmisi = new();

    public YapayZekaServisi(IYapayZekaAsistani asistan, RaporServisi raporServisi, string isletmeAdi = "Kuru Temizleme")
    {
        _asistan = asistan ?? throw new ArgumentNullException(nameof(asistan));
        _raporServisi = raporServisi ?? throw new ArgumentNullException(nameof(raporServisi));
        IsletmeAdi = isletmeAdi;
    }

    public string IsletmeAdi { get; }
    public string AsistanAdi => _asistan.Ad;
    public IReadOnlyList<SohbetMesaji> SohbetGecmisi => _sohbetGecmisi;

    public Task<bool> HazirMiAsync(CancellationToken iptal = default) => _asistan.HazirMiAsync(iptal);

    /// <summary>Herhangi bir görevi çalıştırır (polimorfik: görevin türü önemli değildir).</summary>
    public async Task<string> CalistirAsync(AsistanGorevi gorev, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(gorev);
        string? hata = gorev.GirdiHatasi();
        if (hata != null)
            throw new YapayZekaException(hata);

        return await _asistan.SorAsync(gorev.MesajlariOlustur(), iptal).ConfigureAwait(false);
    }

    public Task<string> LekeTavsiyesiAlAsync(string urun, string? kumas, string? renk, string leke, CancellationToken iptal = default) =>
        CalistirAsync(new LekeTavsiyesiGorevi(urun, kumas, renk, leke), iptal);

    public Task<string> MusteriMesajiOlusturAsync(Siparis siparis, MusteriMesajTuru tur, CancellationToken iptal = default) =>
        CalistirAsync(new MusteriMesajiGorevi(siparis, tur, IsletmeAdi), iptal);

    /// <summary>
    /// İşletme verileriyle sohbet. Her soruda güncel veri özeti yeniden hazırlanır;
    /// önceki soru-cevaplar da gönderildiği için "peki geçen haftaya göre?" gibi devam soruları sorulabilir.
    /// </summary>
    public async Task<string> IsletmeyeSorAsync(string soru, CancellationToken iptal = default)
    {
        var gorev = new IsletmeSorusuGorevi(soru, _raporServisi.IsletmeOzetiMetni());
        string? hata = gorev.GirdiHatasi();
        if (hata != null)
            throw new YapayZekaException(hata);

        IReadOnlyList<SohbetMesaji> gorevMesajlari = gorev.MesajlariOlustur();
        var gonderilecek = new List<SohbetMesaji> { gorevMesajlari[0] };          // sistem talimatı
        gonderilecek.AddRange(_sohbetGecmisi.TakeLast(EnFazlaGecmisMesaj));       // önceki konuşma
        gonderilecek.Add(gorevMesajlari[^1]);                                       // veri + yeni soru

        string cevap = await _asistan.SorAsync(gonderilecek, iptal).ConfigureAwait(false);

        // Geçmişe veri özeti olmadan, yalnızca soru kaydedilir
        _sohbetGecmisi.Add(SohbetMesaji.Kullanici(gorev.Soru));
        _sohbetGecmisi.Add(SohbetMesaji.Asistan(cevap));
        return cevap;
    }

    public void SohbetiTemizle() => _sohbetGecmisi.Clear();
}
