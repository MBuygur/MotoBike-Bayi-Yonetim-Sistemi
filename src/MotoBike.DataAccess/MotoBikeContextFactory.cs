using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MotoBike.DataAccess;

/// <summary>
/// "dotnet ef" komutları (migration) için bağlamı oluşturur. Uygulama çalışırken bağlantı dizesi
/// UI projesindeki appsettings.json dosyasından okunur; burada MOTOBIKE_DB ortam değişkeni
/// verilmezse yerel SQL Server varsayılır.
/// </summary>
public class MotoBikeContextFactory : IDesignTimeDbContextFactory<MotoBikeContext>
{
    private const string VarsayilanBaglanti =
        "Server=localhost;Database=MotoBikeDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public MotoBikeContext CreateDbContext(string[] args)
    {
        var baglanti = Environment.GetEnvironmentVariable("MOTOBIKE_DB") ?? VarsayilanBaglanti;
        var options = new DbContextOptionsBuilder<MotoBikeContext>()
            .UseSqlServer(baglanti)
            .Options;
        return new MotoBikeContext(options);
    }
}
