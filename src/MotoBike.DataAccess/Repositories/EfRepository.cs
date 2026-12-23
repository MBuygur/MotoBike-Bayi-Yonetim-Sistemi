using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MotoBike.Entities;

namespace MotoBike.DataAccess.Repositories;

/// <summary>IRepository&lt;T&gt; arayüzünün Entity Framework Core ile gerçekleştirimi.</summary>
public class EfRepository<T>(MotoBikeContext db) : IRepository<T> where T : BaseEntity
{
    protected readonly MotoBikeContext Db = db;
    protected DbSet<T> Set => Db.Set<T>();

    public virtual T? Getir(int id) => Set.Find(id);

    public virtual List<T> Listele(Expression<Func<T, bool>>? filtre = null) =>
        (filtre is null ? Set : Set.Where(filtre)).AsNoTracking().ToList();

    public bool VarMi(Expression<Func<T, bool>> filtre) => Set.Any(filtre);

    public void Ekle(T varlik) => Set.Add(varlik);

    public void Guncelle(T varlik) => Set.Update(varlik);

    public void Sil(T varlik) => Set.Remove(varlik);

    public int Kaydet() => Db.SaveChanges();
}
