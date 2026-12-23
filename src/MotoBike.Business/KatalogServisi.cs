using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess;
using MotoBike.DataAccess.Repositories;
using MotoBike.Entities;

namespace MotoBike.Business;

/// <summary>Model kataloğu ve model bazlı stok sayıları.</summary>
public class KatalogServisi(Func<MotoBikeContext> baglamOlustur) : CrudServisi<AracModeli>(baglamOlustur)
{
    public override List<AracModeli> Listele() => Calistir(db =>
        db.Modeller.Include(m => m.Marka).AsNoTracking().OrderBy(m => m.Marka.Ad).ThenBy(m => m.Ad).ToList());

    public override AracModeli? Getir(int id) => Calistir(db =>
        db.Modeller.Include(m => m.Marka).AsNoTracking().FirstOrDefault(m => m.Id == id));

    public List<Marka> Markalar() => Calistir(db => db.Markalar.AsNoTracking().OrderBy(m => m.Ad).ToList());

    /// <summary>Her modelin stoktaki araç sayısını (Dictionary ile) hesaplayıp listeler.</summary>
    public List<ModelStokSatiri> StokListesi() => Calistir(db =>
    {
        Dictionary<int, int> stoklar = db.Araclar
            .Where(a => a.Durum == AracDurumu.Stokta)
            .GroupBy(a => a.ModelId)
            .ToDictionary(g => g.Key, g => g.Count());

        return db.Modeller.Include(m => m.Marka).AsNoTracking().AsEnumerable()
            .Select(m => new ModelStokSatiri(m.Id, m.Marka.Ad, m.Ad, m.TipAdi, m.OzellikOzeti(), m.NakitFiyat,
                m.TaksitliFiyat, stoklar.GetValueOrDefault(m.Id), m.KritikStok, m.GarantiBilgisi()))
            .OrderBy(s => s.Marka).ThenBy(s => s.Model)
            .ToList();
    });

    protected override void KayitDogrula(AracModeli model, IRepository<AracModeli> repo)
    {
        if (repo.VarMi(m => m.MarkaId == model.MarkaId && m.Ad == model.Ad && m.Id != model.Id))
            throw new IsKuraliException($"Bu markada '{model.Ad}' adında bir model zaten var.");
        model.Marka = null!; // yalnızca MarkaId kaydedilsin
    }

    protected override void SilmeDogrula(AracModeli model, IRepository<AracModeli> repo) => Calistir(db =>
    {
        if (db.Araclar.Any(a => a.ModelId == model.Id))
            throw new IsKuraliException("Bu modele ait araç kayıtları olduğu için model silinemez.");
    });
}
