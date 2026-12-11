using DevExpress.XtraEditors;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Formlar.Temel;
using KuruTemizleme.UI.Uygulama;

namespace KuruTemizleme.UI.Formlar.Tanimlar;

public class PersonelDuzenleFormu : DuzenlemeFormu<Personel>
{
    private TextEdit _ad = null!, _soyad = null!, _telefon = null!;
    private ImageComboBoxEdit _gorev = null!;
    private CheckEdit _aktif = null!;

    public PersonelDuzenleFormu(Personel personel) : base(personel, "Personel", new Size(420, 260))
    {
    }

    protected override void AlanlariOlustur()
    {
        _ad = MetinAlani("Ad *", 50);
        _soyad = MetinAlani("Soyad *", 50);
        _telefon = MetinAlani("Telefon *", 20);
        _gorev = EnumAlani<PersonelGorevi>("Görev");
        _aktif = OnayAlani("Aktif (siparişlerde seçilebilir)");
    }

    protected override void FormaYaz()
    {
        _ad.Text = Kayit.Ad;
        _soyad.Text = Kayit.Soyad;
        _telefon.Text = Kayit.Telefon;
        _gorev.EditValue = Kayit.Gorev;
        _aktif.Checked = Kayit.Aktif;
    }

    protected override void FormdanOku()
    {
        Kayit.Ad = _ad.Text;
        Kayit.Soyad = _soyad.Text;
        Kayit.Telefon = _telefon.Text;
        if (_gorev.EditValue is PersonelGorevi gorev)
            Kayit.Gorev = gorev;
        Kayit.Aktif = _aktif.Checked;
    }

    protected override void Kaydet() => Servisler.Personel.Kaydet(Kayit);
}
