using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KuruTemizleme.Entities;
using KuruTemizleme.UI.Yardimcilar;

namespace KuruTemizleme.UI.Formlar.Temel;

/// <summary>
/// Tüm liste ekranlarının ortak atası (generic + abstract).
/// Izgara, araç çubuğu, yenileme, dışa aktarma ve yazdırma burada bir kez yazılır;
/// alt sınıflar yalnızca sütunları, veriyi ve yeni/düzenle/sil işlemlerini tanımlar.
/// </summary>
public abstract class ListeFormu<T> : XtraForm where T : BaseEntity
{
    protected GridControl Grid { get; }
    protected GridView Gorunum { get; }
    protected FlowLayoutPanel AracCubugu { get; }

    protected ListeFormu(string baslik)
    {
        Text = baslik;
        Size = new Size(1000, 600);

        Grid = new GridControl { Dock = DockStyle.Fill };
        Gorunum = new GridView(Grid);
        Grid.MainView = Gorunum;
        GridYardimcisi.ListeAyarla(Gorunum);
        GridYardimcisi.EnumAdlariniGoster(Gorunum);
        GridYardimcisi.CiftTiklama(Gorunum, SeciliyiDuzenle);

        AracCubugu = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(6, 6, 6, 2),
            WrapContents = true
        };

        Controls.Add(Grid);
        Controls.Add(AracCubugu);

        DugmeEkle("Yeni", "Add", YeniEkle);
        DugmeEkle("Düzenle", "Edit", SeciliyiDuzenle);
        DugmeEkle("Sil", "Delete", SeciliyiSil);
        DugmeEkle("Yenile", "Refresh", Yenile);
        DugmeEkle("Excel", "ExportToXLSX", () => GridYardimcisi.ExcelAktar(Grid, DosyaOneki, this));
        DugmeEkle("PDF", "ExportToPDF", () => GridYardimcisi.PdfAktar(Grid, DosyaOneki, this));
        DugmeEkle("Yazdır", "Print", () => Grid.ShowRibbonPrintPreview());
    }

    /// <summary>Dışa aktarılan dosyaların adı (ör. "Musteriler").</summary>
    protected virtual string DosyaOneki => GetType().Name.Replace("ListeFormu", "");

    protected abstract void SutunlariOlustur();
    protected abstract List<T> VerileriGetir();

    /// <summary>Yeni kayıt ekranını açar. Kayıt eklendiyse true.</summary>
    protected abstract bool YeniKayitAc();

    /// <summary>Düzenleme ekranını açar. Kayıt değiştiyse true.</summary>
    protected abstract bool DuzenlemeAc(T kayit);

    protected abstract void KayitSil(T kayit);

    protected virtual string SilmeOnayMetni(T kayit) => $"\"{kayit}\" kaydı silinsin mi?";

    protected T? Secili => GridYardimcisi.SeciliKayit<T>(Gorunum);

    protected SimpleButton DugmeEkle(string metin, string ikon, Action islem)
    {
        var dugme = new SimpleButton { Text = metin, AutoSize = true, Margin = new Padding(2) };
        dugme.ImageOptions.ImageUri.Uri = ikon + ";Size16x16";
        dugme.Click += (_, _) => islem();
        AracCubugu.Controls.Add(dugme);
        return dugme;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        SutunlariOlustur();
        Yenile();
        Gorunum.BestFitColumns();
    }

    /// <summary>Veriyi yeniden yükler; seçili satır korunur.</summary>
    public void Yenile()
    {
        int? seciliId = Secili?.Id;
        Mesaj.Dene(this, () => Grid.DataSource = VerileriGetir());

        if (seciliId.HasValue)
        {
            int satir = Gorunum.LocateByValue(nameof(BaseEntity.Id), seciliId.Value);
            if (satir >= 0)
                Gorunum.FocusedRowHandle = satir;
        }
    }

    private void YeniEkle()
    {
        if (YeniKayitAc())
            Yenile();
    }

    private void SeciliyiDuzenle()
    {
        T? kayit = Secili;
        if (kayit == null)
        {
            Mesaj.Bilgi(this, "Lütfen önce listeden bir kayıt seçin.");
            return;
        }
        if (DuzenlemeAc(kayit))
            Yenile();
    }

    private void SeciliyiSil()
    {
        T? kayit = Secili;
        if (kayit == null)
        {
            Mesaj.Bilgi(this, "Lütfen önce listeden bir kayıt seçin.");
            return;
        }
        if (!Mesaj.Onay(this, SilmeOnayMetni(kayit)))
            return;
        if (Mesaj.Dene(this, () => KayitSil(kayit)))
            Yenile();
    }
}
