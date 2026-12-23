using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess;
using MotoBike.Entities;

namespace MotoBike.Business;

/// <summary>Ana sayfadaki özet kartları ve grafik verisi.</summary>
public class OzetServisi(Func<MotoBikeContext> baglamOlustur, KatalogServisi katalog, UrunServisi urunler)
    : ServisBase(baglamOlustur)
{
    public OzetBilgisi Ozet()
    {
        var modeller = katalog.StokListesi();
        var ayBasi = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        return Calistir(db =>
        {
            var buAy = db.Satislar.Where(s => s.Tarih >= ayBasi).Select(s => s.Tutar).ToList();
            return new OzetBilgisi(
                StoktakiArac: modeller.Sum(m => m.Stok),
                KritikModel: modeller.Count(m => m.Stok > 0 && m.Kritik),
                KritikUrun: urunler.Satirlar().Count(u => u.Kritik),
                ModelSayisi: modeller.Count,
                BuAySatisAdedi: buAy.Count,
                BuAySatisTutari: buAy.Sum(),
                EksikEvrakliSatis: db.Satislar.Count(s => s.Evraklar.Any(e => !e.TeslimAlindi)));
        });
    }

    /// <summary>Araç tipine göre stoktaki araç sayısı (grafik için).</summary>
    public Dictionary<string, int> TipeGoreStok() => Calistir(db =>
        db.Araclar.Include(a => a.Model).AsNoTracking().Where(a => a.Durum == AracDurumu.Stokta).AsEnumerable()
            .GroupBy(a => a.Model.TipAdi)
            .ToDictionary(g => g.Key, g => g.Count()));
}
