using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KuruTemizleme.DataAccess.Configurations;

/// <summary>
/// Kisi'den türeyen tüm tablolar için ortak ayarlar (generic soyut sınıf).
/// Alt sınıflar Configure metodunu genişletir.
/// </summary>
public abstract class KisiConfiguration<T> : IEntityTypeConfiguration<T> where T : Kisi
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(k => k.Id);
        builder.Property(k => k.Ad).IsRequired().HasMaxLength(50);
        builder.Property(k => k.Soyad).IsRequired().HasMaxLength(50);
        builder.Property(k => k.Telefon).IsRequired().HasMaxLength(15);

        // Hesaplanan özellikler tabloya yazılmaz
        builder.Ignore(k => k.AdSoyad);
        builder.Ignore(k => k.GorunenAd);
        builder.Ignore(k => k.YeniKayitMi);
    }
}

public class MusteriConfiguration : KisiConfiguration<Musteri>
{
    public override void Configure(EntityTypeBuilder<Musteri> builder)
    {
        base.Configure(builder);
        builder.ToTable("Musteriler");
        builder.HasIndex(m => m.Telefon).IsUnique(); // Aynı telefonla iki müşteri olamaz
        builder.Property(m => m.Eposta).HasMaxLength(100);
        builder.Property(m => m.Adres).HasMaxLength(250);
        builder.Property(m => m.Notlar).HasMaxLength(500);
    }
}

public class PersonelConfiguration : KisiConfiguration<Personel>
{
    public override void Configure(EntityTypeBuilder<Personel> builder)
    {
        base.Configure(builder);
        builder.ToTable("Personeller");
    }
}
