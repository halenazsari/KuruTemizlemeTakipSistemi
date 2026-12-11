using KuruTemizleme.Entities;

namespace KuruTemizleme.Business.Indirim;

/// <summary>İndirim hesaplamak için gereken bilgiler.</summary>
/// <param name="Siparis">Hesaplanacak sipariş (kalemleri dolu olmalı).</param>
/// <param name="MusteriOncekiSiparisSayisi">Müşterinin iptal edilmemiş önceki sipariş sayısı.</param>
public record IndirimBaglami(Siparis Siparis, int MusteriOncekiSiparisSayisi);

/// <summary>Uygulanabilecek bir indirimin sonucu.</summary>
public record IndirimSonucu(string KuralAdi, decimal Tutar, string Aciklama)
{
    public static IndirimSonucu Yok { get; } = new("Yok", 0m, "");
}

/// <summary>
/// Her indirim kuralı bu arayüzü uygular (Strategy deseni).
/// Yeni bir kampanya eklemek için yalnızca yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface IIndirimKurali
{
    string Ad { get; }

    /// <returns>Kural uygulanamıyorsa null.</returns>
    IndirimSonucu? Hesapla(IndirimBaglami baglam);
}
