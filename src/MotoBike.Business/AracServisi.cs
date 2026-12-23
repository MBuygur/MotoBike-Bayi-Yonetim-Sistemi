using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess;
using MotoBike.DataAccess.Repositories;
using MotoBike.Entities;

namespace MotoBike.Business;

/// <summary>Bayideki fiziksel araçlar (şasi no ile).</summary>
public class AracServisi(Func<MotoBikeContext> baglamOlustur) : CrudServisi<Arac>(baglamOlustur)
{
    public override Arac? Getir(int id) => Calistir(db =>
        db.Araclar.Include(a => a.Model).ThenInclude(m => m.Marka).AsNoTracking().FirstOrDefault(a => a.Id == id));

    public List<AracSatiri> Satirlar(bool sadeceStoktakiler = false) => Calistir(db =>
    {
        var sorgu = db.Araclar.Include(a => a.Model).ThenInclude(m => m.Marka).AsNoTracking();
        if (sadeceStoktakiler) sorgu = sorgu.Where(a => a.Durum == AracDurumu.Stokta);

        return sorgu.OrderBy(a => a.Model.Marka.Ad).ThenBy(a => a.Model.Ad).AsEnumerable()
            .Select(a => new AracSatiri(a.Id, a.Model.Marka.Ad, a.Model.Ad, a.Model.TipAdi, a.SasiNo, a.Renk,
                a.ModelYili, a.Km, a.SatisFiyati, a.Durum.ToString(), a.IkinciEl))
            .ToList();
    });

    protected override void KayitDogrula(Arac arac, IRepository<Arac> repo)
    {
        if (repo.VarMi(a => a.SasiNo == arac.SasiNo && a.Id != arac.Id))
            throw new IsKuraliException($"{arac.SasiNo} şasi numaralı bir araç zaten kayıtlı.");
        arac.Model = null!; // yalnızca ModelId kaydedilsin
    }

    protected override void SilmeDogrula(Arac arac, IRepository<Arac> repo) => Calistir(db =>
    {
        if (db.Satislar.Any(s => s.AracId == arac.Id) || db.Alislar.Any(a => a.AracId == arac.Id))
            throw new IsKuraliException("Satış veya alış kaydı olan araç silinemez.");
    });
}
