using System.Linq.Expressions;
using MotoBike.Entities;

namespace MotoBike.DataAccess.Repositories;

/// <summary>Tüm varlıklar için ortak CRUD işlemleri (generic arayüz).</summary>
public interface IRepository<T> where T : BaseEntity
{
    T? Getir(int id);
    List<T> Listele(Expression<Func<T, bool>>? filtre = null);
    bool VarMi(Expression<Func<T, bool>> filtre);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);
    int Kaydet();
}
