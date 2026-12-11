using System.Net;
using System.Text;
using System.Text.Json;
using KuruTemizleme.Business.Raporlar;
using KuruTemizleme.Business.YapayZeka;
using KuruTemizleme.Business.YapayZeka.Gorevler;
using KuruTemizleme.Entities;

namespace KuruTemizleme.Tests;

public class YapayZekaTestleri
{
    /// <summary>Gerçek Ollama yerine kullanılan sahte asistan: gelen mesajları kaydeder.</summary>
    private sealed class SahteAsistan : IYapayZekaAsistani
    {
        public List<IReadOnlyList<SohbetMesaji>> Istekler { get; } = new();
        public string Ad => "Sahte";
        public Task<bool> HazirMiAsync(CancellationToken iptal = default) => Task.FromResult(true);

        public Task<string> SorAsync(IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default)
        {
            Istekler.Add(mesajlar);
            return Task.FromResult($"cevap {Istekler.Count}");
        }
    }

    /// <summary>HTTP isteğini yakalayıp hazır cevap döndüren sahte işleyici.</summary>
    private sealed class SahteHttp : HttpMessageHandler
    {
        private readonly HttpStatusCode _kod;
        private readonly string _cevap;
        public SahteHttp(HttpStatusCode kod, string cevap) { _kod = kod; _cevap = cevap; }
        public string? GonderilenGovde { get; private set; }
        public Uri? GonderilenAdres { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            GonderilenAdres = istek.RequestUri;
            if (istek.Content != null)
                GonderilenGovde = await istek.Content.ReadAsStringAsync(iptal);
            return new HttpResponseMessage(_kod) { Content = new StringContent(_cevap, Encoding.UTF8, "application/json") };
        }
    }

    [Fact]
    public void Leke_gorevi_sistem_ve_kullanici_mesaji_uretir()
    {
        var gorev = new LekeTavsiyesiGorevi("Gömlek", "İpek", "Beyaz", "Kırmızı şarap");
        var mesajlar = gorev.MesajlariOlustur();

        Assert.Equal(2, mesajlar.Count);
        Assert.Equal(MesajRolu.Sistem, mesajlar[0].Rol);
        Assert.Contains("Türkçe", mesajlar[0].Icerik);
        Assert.Contains("Kumaş: İpek", mesajlar[1].Icerik);
        Assert.Contains("Leke: Kırmızı şarap", mesajlar[1].Icerik);
    }

    [Fact]
    public async Task Bos_girdi_asistana_gonderilmez()
    {
        var asistan = new SahteAsistan();
        using var db = new TestVeritabani();
        var servis = new YapayZekaServisi(asistan, new RaporServisi(db.Fabrika));

        await Assert.ThrowsAsync<YapayZekaException>(() => servis.LekeTavsiyesiAlAsync("Gömlek", null, null, "  "));
        Assert.Empty(asistan.Istekler);
    }

    [Fact]
    public void Musteri_mesajina_telefon_gonderilmez()
    {
        var s = new Siparis
        {
            SiparisNo = "KT-1",
            Musteri = new Musteri { Ad = "Ayşe", Soyad = "Kaya", Telefon = "05321234567", Adres = "Gizli Sok." }
        };
        s.Kalemler.Add(new SiparisKalemi { UrunAdi = "Mont", Adet = 1, BirimFiyat = 500 });

        string metin = string.Concat(new MusteriMesajiGorevi(s, MusteriMesajTuru.SiparisHazir, "Test").MesajlariOlustur().Select(m => m.Icerik));
        Assert.Contains("Ayşe", metin);
        Assert.DoesNotContain("05321234567", metin);
        Assert.DoesNotContain("Gizli", metin);
        Assert.DoesNotContain("Kaya", metin);
    }

    [Fact]
    public async Task Isletme_sohbeti_gecmisi_ve_guncel_veriyi_gonderir()
    {
        var asistan = new SahteAsistan();
        using var db = new TestVeritabani();
        var servis = new YapayZekaServisi(asistan, new RaporServisi(db.Fabrika));

        await servis.IsletmeyeSorAsync("Bugün nasıl?");
        await servis.IsletmeyeSorAsync("Peki ya yarın?");

        var ikinci = asistan.Istekler[1];
        Assert.Equal(MesajRolu.Sistem, ikinci[0].Rol);
        Assert.Equal("Bugün nasıl?", ikinci[1].Icerik);      // önceki soru (veri özeti olmadan)
        Assert.Equal("cevap 1", ikinci[2].Icerik);           // önceki cevap
        Assert.Contains("Aktif sipariş", ikinci[3].Icerik);  // güncel veri
        Assert.Contains("Peki ya yarın?", ikinci[3].Icerik);
        Assert.Equal(4, servis.SohbetGecmisi.Count);
    }

    [Fact]
    public async Task Ollama_istegi_dogru_bicimde_gider_cevap_okunur()
    {
        var http = new SahteHttp(HttpStatusCode.OK, """{"message":{"role":"assistant","content":"  Merhaba!  "},"done":true}""");
        using var asistan = new OllamaAsistani(new YapayZekaAyarlari { Model = "gemma3:4b" }, new HttpClient(http));

        string cevap = await asistan.SorAsync(new[] { SohbetMesaji.Sistem("s"), SohbetMesaji.Kullanici("selam") });

        Assert.Equal("Merhaba!", cevap);
        Assert.Equal("http://localhost:11434/api/chat", http.GonderilenAdres!.ToString());
        using var json = JsonDocument.Parse(http.GonderilenGovde!);
        Assert.Equal("gemma3:4b", json.RootElement.GetProperty("model").GetString());
        Assert.False(json.RootElement.GetProperty("stream").GetBoolean());
        Assert.Equal("system", json.RootElement.GetProperty("messages")[0].GetProperty("role").GetString());
        Assert.Equal("selam", json.RootElement.GetProperty("messages")[1].GetProperty("content").GetString());
    }

    [Fact]
    public async Task Model_yuklu_degilse_anlasilir_hata_verir()
    {
        var http = new SahteHttp(HttpStatusCode.NotFound, """{"error":"model 'gemma3:4b' not found"}""");
        using var asistan = new OllamaAsistani(new YapayZekaAyarlari(), new HttpClient(http));

        var ex = await Assert.ThrowsAsync<YapayZekaException>(() => asistan.SorAsync(new[] { SohbetMesaji.Kullanici("x") }));
        Assert.Contains("ollama pull", ex.Message);
    }

    [Fact]
    public async Task Ollama_kapaliysa_anlasilir_hata_verir_ve_hazir_degil_doner()
    {
        // Hiçbir şeyin dinlemediği bir port
        using var asistan = new OllamaAsistani(new YapayZekaAyarlari { OllamaAdresi = "http://127.0.0.1:1" });

        Assert.False(await asistan.HazirMiAsync());
        var ex = await Assert.ThrowsAsync<YapayZekaException>(() => asistan.SorAsync(new[] { SohbetMesaji.Kullanici("x") }));
        Assert.Contains("ulaşılamadı", ex.Message);
    }

    [Fact]
    public async Task HazirMi_model_listesini_kontrol_eder()
    {
        var http = new SahteHttp(HttpStatusCode.OK, """{"models":[{"name":"gemma3:4b"},{"name":"llama3.2:latest"}]}""");
        using var a1 = new OllamaAsistani(new YapayZekaAyarlari { Model = "gemma3:4b" }, new HttpClient(http));
        Assert.True(await a1.HazirMiAsync());

        using var a2 = new OllamaAsistani(new YapayZekaAyarlari { Model = "llama3.2" }, new HttpClient(http));
        Assert.True(await a2.HazirMiAsync());

        using var a3 = new OllamaAsistani(new YapayZekaAyarlari { Model = "qwen3" }, new HttpClient(http));
        Assert.False(await a3.HazirMiAsync());
    }
}
