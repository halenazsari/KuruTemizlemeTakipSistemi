using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KuruTemizleme.DataAccess.Configurations;

public class SiparisConfiguration : IEntityTypeConfiguration<Siparis>
{
    public void Configure(EntityTypeBuilder<Siparis> builder)
    {
        builder.ToTable("Siparisler");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SiparisNo).IsRequired().HasMaxLength(20);
        builder.HasIndex(s => s.SiparisNo).IsUnique();
        builder.Property(s => s.IndirimAciklamasi).HasMaxLength(100);
        builder.Property(s => s.Aciklama).HasMaxLength(500);
        builder.HasIndex(s => s.Durum);

        // Müşteri 1 - N Sipariş. Siparişi olan müşteri silinemez.
        builder.HasOne(s => s.Musteri)
               .WithMany(m => m.Siparisler)
               .HasForeignKey(s => s.MusteriId)
               .OnDelete(DeleteBehavior.Restrict);

        // Personel 1 - N Sipariş. Personel silinirse sipariş kalır, alan boşalır.
        builder.HasOne(s => s.Personel)
               .WithMany(p => p.Siparisler)
               .HasForeignKey(s => s.PersonelId)
               .OnDelete(DeleteBehavior.SetNull);

        // Sipariş silinince kalemleri ve ödemeleri de silinir.
        builder.HasMany(s => s.Kalemler)
               .WithOne(k => k.Siparis)
               .HasForeignKey(k => k.SiparisId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Odemeler)
               .WithOne(o => o.Siparis)
               .HasForeignKey(o => o.SiparisId)
               .OnDelete(DeleteBehavior.Cascade);

        foreach (var hesaplanan in new[]
                 {
                     nameof(Siparis.ToplamAdet), nameof(Siparis.AraToplam), nameof(Siparis.ToplamTutar),
                     nameof(Siparis.OdenenTutar), nameof(Siparis.KalanTutar), nameof(Siparis.OdendiMi),
                     nameof(Siparis.AktifMi), nameof(Siparis.GecikmisMi), nameof(Siparis.MusteriAdi),
                     nameof(Siparis.YeniKayitMi)
                 })
        {
            builder.Ignore(hesaplanan);
        }
    }
}

public class SiparisKalemiConfiguration : IEntityTypeConfiguration<SiparisKalemi>
{
    public void Configure(EntityTypeBuilder<SiparisKalemi> builder)
    {
        builder.ToTable("SiparisKalemleri");
        builder.HasKey(k => k.Id);
        builder.Property(k => k.UrunAdi).IsRequired().HasMaxLength(60);
        builder.Property(k => k.Renk).HasMaxLength(30);
        builder.Property(k => k.LekeNotu).HasMaxLength(250);

        // Hizmet türü 1 - N Kalem. Kullanılmış hizmet türü silinemez (pasif yapılır).
        builder.HasOne(k => k.HizmetTuru)
               .WithMany(h => h.SiparisKalemleri)
               .HasForeignKey(k => k.HizmetTuruId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(k => k.Tutar);
        builder.Ignore(k => k.HizmetAdi);
        builder.Ignore(k => k.YeniKayitMi);
    }
}

public class OdemeConfiguration : IEntityTypeConfiguration<Odeme>
{
    public void Configure(EntityTypeBuilder<Odeme> builder)
    {
        builder.ToTable("Odemeler");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Aciklama).HasMaxLength(200);
        builder.Ignore(o => o.YeniKayitMi);
    }
}

public class HizmetTuruConfiguration : IEntityTypeConfiguration<HizmetTuru>
{
    public void Configure(EntityTypeBuilder<HizmetTuru> builder)
    {
        builder.ToTable("HizmetTurleri");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Ad).IsRequired().HasMaxLength(80);
        builder.HasIndex(h => h.Ad).IsUnique();
        builder.Ignore(h => h.YeniKayitMi);
    }
}
