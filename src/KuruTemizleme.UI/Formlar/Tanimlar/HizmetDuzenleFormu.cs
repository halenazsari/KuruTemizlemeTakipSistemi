using DevExpress.XtraEditors;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Temel;
using KuruTemizleme.UI.Uygulama;

namespace KuruTemizleme.UI.Formlar.Tanimlar;

public class HizmetDuzenleFormu : DuzenlemeFormu<HizmetTuru>
{
    private TextEdit _ad = null!;
    private ImageComboBoxEdit _kategori = null!;
    private SpinEdit _fiyat = null!, _sure = null!;
    private CheckEdit _aktif = null!;

    public HizmetDuzenleFormu(HizmetTuru hizmet) : base(hizmet, "Hizmet", new Size(440, 270))
    {
    }

    protected override void AlanlariOlustur()
    {
        _ad = MetinAlani("Hizmet adı *", 100);
        _kategori = EnumAlani<HizmetKategorisi>("Kategori");
        _fiyat = SayiAlani("Birim fiyat (₺) *", 0, 100_000, ondalikli: true);
        _sure = SayiAlani("Tahmini süre (gün)", 0, 30, ondalikli: false);
        _aktif = OnayAlani("Aktif (yeni siparişlerde seçilebilir)");
    }

    protected override void FormaYaz()
    {
        _ad.Text = Kayit.Ad;
        _kategori.EditValue = Kayit.Kategori;
        _fiyat.Value = Kayit.BirimFiyat;
        _sure.Value = Kayit.TahminiSureGun;
        _aktif.Checked = Kayit.Aktif;
    }

    protected override void FormdanOku()
    {
        Kayit.Ad = _ad.Text.Trim();
        if (_kategori.EditValue is HizmetKategorisi kategori)
            Kayit.Kategori = kategori;
        Kayit.BirimFiyat = _fiyat.Value;
        Kayit.TahminiSureGun = (int)_sure.Value;
        Kayit.Aktif = _aktif.Checked;
    }

    protected override void Kaydet() => Servisler.HizmetTuru.Kaydet(Kayit);
}
