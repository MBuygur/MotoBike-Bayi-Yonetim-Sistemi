using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess;

namespace MotoBike.Business;

/// <summary>
/// Servislerin ortak atası. Her işlem kendi kısa ömürlü DbContext'iyle çalışır;
/// veritabanı hataları kullanıcıya anlaşılır mesajlara çevrilir.
/// </summary>
public abstract class ServisBase(Func<MotoBikeContext> baglamOlustur)
{
    protected T Calistir<T>(Func<MotoBikeContext, T> islem)
    {
        using var db = baglamOlustur();
        try
        {
            return islem(db);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql)
        {
            throw sql.Number switch
            {
                2601 or 2627 => new IsKuraliException("Bu bilgilerle kayıtlı başka bir kayıt zaten var.", ex),
                547 => new IsKuraliException("Bu kayıt başka kayıtlarla ilişkili olduğu için işlem yapılamadı.", ex),
                _ => new IsKuraliException($"Veritabanı hatası: {sql.Message}", ex)
            };
        }
        catch (SqlException ex)
        {
            throw new IsKuraliException("Veritabanına bağlanılamadı. SQL Server'ın çalıştığından emin olun.", ex);
        }
    }

    protected void Calistir(Action<MotoBikeContext> islem) => Calistir(db => { islem(db); return 0; });
}
