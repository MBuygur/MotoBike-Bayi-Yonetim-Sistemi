using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess;
using MotoBike.DataAccess.Repositories;
using MotoBike.Entities;

namespace MotoBike.Business;

/// <summary>Aksesuar ve yedek parça stoğu.</summary>
public class UrunServisi(Func<MotoBikeContext> baglamOlustur) : CrudServisi<Urun>(baglamOlustur)
{
    public List<Kategori> Kategoriler() => Calistir(db => db.Kategoriler.AsNoTracking().OrderBy(k => k.Ad).ToList());

    public List<UrunSatiri> Satirlar() => Calistir(db =>
        db.Urunler.Include(u => u.Kategori).Include(u => u.Marka).AsNoTracking()
            .OrderBy(u => u.Kategori.Ad).ThenBy(u => u.Ad).AsEnumerable()
            .Select(u => new UrunSatiri(u.Id, u.StokKodu, u.Ad, u.Kategori.Ad, u.Marka?.Ad ?? "-", u.StokAdedi,
                u.KritikStok, u.SatisFiyati))
            .ToList());

    public List<HareketSatiri> Hareketler() => Calistir(db =>
        db.StokHareketleri.Include(h => h.Urun).AsNoTracking().OrderByDescending(h => h.Tarih).AsEnumerable()
            .Select(h => new HareketSatiri(h.Id, h.Tarih, h.Urun.StokKodu, h.Urun.Ad,
                h.Tip == StokHareketTipi.Giris ? "Giriş" : "Çıkış", h.Adet, h.Aciklama ?? ""))
            .ToList());

    /// <summary>Stok girişi/çıkışı yapar; stok adedi ve hareket kaydı tek işlemde kaydedilir.</summary>
    public void StokHareketiYap(int urunId, StokHareketTipi tip, int adet, string? aciklama) => Calistir(db =>
    {
        var urun = db.Urunler.Find(urunId) ?? throw new IsKuraliException("Ürün bulunamadı.");
        try
        {
            urun.HareketUygula(tip, adet, aciklama);
        }
        catch (InvalidOperationException ex)
        {
            throw new IsKuraliException(ex.Message, ex);
        }
        db.SaveChanges();
    });

    protected override void KayitDogrula(Urun urun, IRepository<Urun> repo)
    {
        if (repo.VarMi(u => u.StokKodu == urun.StokKodu && u.Id != urun.Id))
            throw new IsKuraliException($"{urun.StokKodu} stok kodu başka bir üründe kullanılıyor.");
    }
}
