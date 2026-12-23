using MotoBike.DataAccess;
using MotoBike.DataAccess.Repositories;
using MotoBike.Entities;

namespace MotoBike.Business;

public class MusteriServisi(Func<MotoBikeContext> baglamOlustur) : CrudServisi<Musteri>(baglamOlustur)
{
    public override List<Musteri> Listele() => base.Listele().OrderBy(m => m.AdSoyad).ToList();

    protected override void KayitDogrula(Musteri musteri, IRepository<Musteri> repo)
    {
        if (musteri.TcKimlikNo is not null && repo.VarMi(m => m.TcKimlikNo == musteri.TcKimlikNo && m.Id != musteri.Id))
            throw new IsKuraliException("Bu TC kimlik numarasıyla kayıtlı bir müşteri zaten var.");
    }

    protected override void SilmeDogrula(Musteri musteri, IRepository<Musteri> repo) => Calistir(db =>
    {
        if (db.Satislar.Any(s => s.MusteriId == musteri.Id) || db.Alislar.Any(a => a.MusteriId == musteri.Id))
            throw new IsKuraliException("Satış veya alış kaydı olan müşteri silinemez.");
    });
}
