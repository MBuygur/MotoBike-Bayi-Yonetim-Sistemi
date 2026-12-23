using System.Net.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MotoBike.AI;
using MotoBike.Business;
using MotoBike.DataAccess;

namespace MotoBike.UI;

/// <summary>Servislerin tek noktada oluşturulduğu yer (composition root).</summary>
internal static class Uygulama
{
    private static Func<MotoBikeContext> _baglam = null!;

    public static KatalogServisi Katalog { get; private set; } = null!;
    public static AracServisi Araclar { get; private set; } = null!;
    public static MusteriServisi Musteriler { get; private set; } = null!;
    public static UrunServisi Urunler { get; private set; } = null!;
    public static SatisServisi Satislar { get; private set; } = null!;
    public static AlisServisi Alislar { get; private set; } = null!;
    public static OzetServisi Ozet { get; private set; } = null!;
    public static AsistanServisi Asistan { get; private set; } = null!;

    public static void Baslat(IConfiguration ayarlar)
    {
        var baglanti = ayarlar.GetConnectionString("MotoBikeDb");
        if (string.IsNullOrWhiteSpace(baglanti))
            throw new InvalidOperationException("appsettings.json içinde 'MotoBikeDb' bağlantı dizesi bulunamadı.");

        var secenekler = new DbContextOptionsBuilder<MotoBikeContext>().UseSqlServer(baglanti).Options;
        _baglam = () => new MotoBikeContext(secenekler);

        Katalog = new KatalogServisi(_baglam);
        Araclar = new AracServisi(_baglam);
        Musteriler = new MusteriServisi(_baglam);
        Urunler = new UrunServisi(_baglam);
        Satislar = new SatisServisi(_baglam);
        Alislar = new AlisServisi(_baglam);
        Ozet = new OzetServisi(_baglam, Katalog, Urunler);
        Asistan = new AsistanServisi(YapayZekaOlustur(ayarlar.GetSection("AI")), Katalog, Araclar, Urunler);
    }

    /// <summary>Veritabanı yoksa oluşturur, bekleyen migration'ları uygular.</summary>
    public static void VeritabaniHazirla()
    {
        using var db = _baglam();
        db.Database.Migrate();
    }

    /// <summary>Ayarlardaki sağlayıcıya göre IAIService nesnesi üretir; ayar yoksa null (çevrimdışı mod).</summary>
    private static IAIService? YapayZekaOlustur(IConfigurationSection ai)
    {
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        var model = ai["Model"];
        var anahtar = ai["ApiKey"];

        return ai["Provider"]?.Trim().ToLowerInvariant() switch
        {
            "gemini" when !string.IsNullOrWhiteSpace(anahtar) =>
                new GeminiService(http, anahtar, string.IsNullOrWhiteSpace(model) ? "gemini-2.5-flash" : model),
            "ollama" => new OllamaService(http, string.IsNullOrWhiteSpace(model) ? "llama3.2" : model),
            _ => null
        };
    }
}
