using MotoBike.DataAccess;
using MotoBike.DataAccess.Repositories;
using MotoBike.Entities;

namespace MotoBike.Business;

/// <summary>
/// Generic CRUD servisi. Alt sınıflar KayitDogrula / SilmeDogrula metotlarını ezerek (override)
/// kendi iş kurallarını ekler.
/// </summary>
public abstract class CrudServisi<T>(Func<MotoBikeContext> baglamOlustur) : ServisBase(baglamOlustur)
    where T : BaseEntity
{
    public virtual List<T> Listele() => Calistir(db => new EfRepository<T>(db).Listele());

    public virtual T? Getir(int id) => Calistir(db => new EfRepository<T>(db).Getir(id));

    public void Kaydet(T varlik) => Calistir(db =>
    {
        var repo = new EfRepository<T>(db);
        KayitDogrula(varlik, repo);

        if (varlik.Id == 0) repo.Ekle(varlik);
        else repo.Guncelle(varlik);

        repo.Kaydet();
    });

    public void Sil(int id) => Calistir(db =>
    {
        var repo = new EfRepository<T>(db);
        var varlik = repo.Getir(id) ?? throw new IsKuraliException("Silinecek kayıt bulunamadı.");
        SilmeDogrula(varlik, repo);
        repo.Sil(varlik);
        repo.Kaydet();
    });

    protected virtual void KayitDogrula(T varlik, IRepository<T> repo) { }

    protected virtual void SilmeDogrula(T varlik, IRepository<T> repo) { }
}
