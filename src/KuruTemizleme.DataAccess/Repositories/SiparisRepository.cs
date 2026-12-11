using KuruTemizleme.Entities;
using Microsoft.EntityFrameworkCore;

namespace KuruTemizleme.DataAccess.Repositories;

/// <summary>Siparişlere özel sorgular (ilişkili tabloları da yükleyen).</summary>
public interface ISiparisRepository : IRepository<Siparis>
{
    /// <summary>Siparişleri müşteri, personel, kalemler ve ödemelerle birlikte getirir.</summary>
    List<Siparis> GetirDetayli(DateTime? baslangic = null, DateTime? bitis = null, SiparisDurumu? durum = null);

    /// <summary>Tek siparişi tüm ilişkileriyle getirir. takip=true ise değişiklikler izlenir.</summary>
    Siparis? GetirDetayli(int id, bool takip = false);

    /// <summary>Müşterinin teslim edilmiş/aktif (iptal olmayan) sipariş sayısı.</summary>
    int MusteriSiparisSayisi(int musteriId);

    /// <summary>Verilen önekle başlayan en büyük sipariş numarası (ör. KT-20261211-).</summary>
    string? SonSiparisNo(string onek);
}

public class SiparisRepository : Repository<Siparis>, ISiparisRepository
{
    public SiparisRepository(KuruTemizlemeDbContext context) : base(context)
    {
    }

    private IQueryable<Siparis> DetayliSorgu() =>
        Set.Include(s => s.Musteri)
           .Include(s => s.Personel)
           .Include(s => s.Kalemler).ThenInclude(k => k.HizmetTuru)
           .Include(s => s.Odemeler)
           .AsSplitQuery();

    public List<Siparis> GetirDetayli(DateTime? baslangic = null, DateTime? bitis = null, SiparisDurumu? durum = null)
    {
        IQueryable<Siparis> sorgu = DetayliSorgu().AsNoTracking();

        if (baslangic.HasValue)
            sorgu = sorgu.Where(s => s.TeslimAlmaTarihi >= baslangic.Value.Date);
        if (bitis.HasValue)
            sorgu = sorgu.Where(s => s.TeslimAlmaTarihi < bitis.Value.Date.AddDays(1));
        if (durum.HasValue)
            sorgu = sorgu.Where(s => s.Durum == durum.Value);

        return sorgu.OrderByDescending(s => s.TeslimAlmaTarihi).ToList();
    }

    public Siparis? GetirDetayli(int id, bool takip = false)
    {
        IQueryable<Siparis> sorgu = DetayliSorgu();
        if (!takip)
            sorgu = sorgu.AsNoTracking();
        return sorgu.FirstOrDefault(s => s.Id == id);
    }

    public override List<Siparis> GetirTumu() => GetirDetayli();

    public int MusteriSiparisSayisi(int musteriId) =>
        Set.Count(s => s.MusteriId == musteriId && s.Durum != SiparisDurumu.Iptal);

    public string? SonSiparisNo(string onek) =>
        Set.Where(s => s.SiparisNo.StartsWith(onek))
           .OrderByDescending(s => s.SiparisNo)
           .Select(s => s.SiparisNo)
           .FirstOrDefault();
}
