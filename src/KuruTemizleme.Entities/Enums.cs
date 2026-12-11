using System.ComponentModel.DataAnnotations;

namespace KuruTemizleme.Entities;

/// <summary>Siparişin iş akışındaki durumu.</summary>
public enum SiparisDurumu
{
    [Display(Name = "Teslim Alındı")] TeslimAlindi = 0,
    [Display(Name = "Temizleniyor")] Temizleniyor = 1,
    [Display(Name = "Hazır")] Hazir = 2,
    [Display(Name = "Teslim Edildi")] TeslimEdildi = 3,
    [Display(Name = "İptal")] Iptal = 4
}

public enum OdemeTuru
{
    [Display(Name = "Nakit")] Nakit = 0,
    [Display(Name = "Kredi Kartı")] KrediKarti = 1,
    [Display(Name = "Havale / EFT")] Havale = 2
}

public enum HizmetKategorisi
{
    [Display(Name = "Kuru Temizleme")] KuruTemizleme = 0,
    [Display(Name = "Yıkama")] Yikama = 1,
    [Display(Name = "Ütü")] Utu = 2,
    [Display(Name = "Leke Çıkarma")] LekeCikarma = 3,
    [Display(Name = "Tamir / Terzi")] Tamir = 4,
    [Display(Name = "Ev Tekstili")] EvTekstili = 5
}

public enum PersonelGorevi
{
    [Display(Name = "Tezgahtar")] Tezgahtar = 0,
    [Display(Name = "Temizlik Uzmanı")] TemizlikUzmani = 1,
    [Display(Name = "Ütücü")] Utucu = 2,
    [Display(Name = "Kurye")] Kurye = 3,
    [Display(Name = "Yönetici")] Yonetici = 4
}
