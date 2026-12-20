using Microsoft.EntityFrameworkCore;
using MotoBike.Entities;

namespace MotoBike.DataAccess.Seed;

/// <summary>
/// Veritabanı ilk oluşturulduğunda eklenen katalog ve örnek stok.
/// Model bilgileri ve fiyatlar tedarikçilerin (CSN Motor, Strada Mobility) Aralık 2026 itibarıyla
/// sitelerinde yayımladığı kampanyalı perakende değerlerdir; uygulama içinden güncellenebilir.
/// </summary>
internal static class BaslangicVerisi
{
    private const int CSN = 1, Strada = 2, Rubena = 3;

    public static void Uygula(ModelBuilder mb)
    {
        mb.Entity<Marka>().HasData(
            new Marka { Id = CSN, Ad = "CSN Motor" },
            new Marka { Id = Strada, Ad = "Strada" },
            new Marka { Id = Rubena, Ad = "Rubena" });

        mb.Entity<BenzinliMotosiklet>().HasData(
            Benzinli(1, "Wigo", 124, 6.8m, 98_500, 110_500),
            Benzinli(2, "Blaze", 124, 6.8m, 105_750, 117_500, guvence: true),
            Benzinli(3, "Arrebol 125", 124.5m, 6.9m, 90_000, 101_000, guvence: true),
            Benzinli(4, "Elegance", 124.6m, 6.8m, 98_000, 112_500),
            Benzinli(5, "Dakar 150", 149.6m, 9.5m, 127_000, 156_000),
            Benzinli(6, "Beauty 125", 124.6m, 6.5m, 94_250, 105_750, guvence: true),
            Benzinli(7, "Kano 50", 49.6m, 2.4m, 55_000, 65_000, guvence: true),
            Benzinli(8, "Smash", 49, 2.5m, 48_000, 58_250),
            Benzinli(9, "Pluton", 49.6m, 1.9m, 61_500, 70_000),
            Benzinli(10, "CSN Pro (Tel Jant)", 50, 2.2m, 70_500, 81_000),
            Benzinli(11, "CSN Pro (Çelik Jant)", 50, 2.2m, 67_900, 78_000),
            Benzinli(12, "Truck", 193.2m, 9.1m, 195_000, 230_000, teker: 3,
                aciklama: "Kabin, branda ve stepne dahil. 5 vites + geri vites."));

        mb.Entity<ElektrikliMotosiklet>().HasData(
            Elektrikli(13, "Confident Pro", 2500, 49, 135_000, 149_900),
            Elektrikli(14, "Confident Eco", 1500, 47, 115_000, 127_750),
            Elektrikli(15, "Portofino", 1200, 42, 85_000, 94_000),
            Elektrikli(16, "Smart", 1000, 45, 68_000, 78_750),
            Elektrikli(17, "Fayton", 1000, 55, 82_000, 91_000),
            Elektrikli(18, "Worker", 1200, 72, 106_000, 122_500, teker: 3, aciklama: "Kargo modeli. Kabin ve branda dahil."),
            Elektrikli(19, "T08", 1500, 70, 120_000, 136_500),
            Elektrikli(20, "Atlas", 1200, 50, 113_250, 130_000),
            Elektrikli(21, "Mini Carrier", 1000, 45, 73_550, 82_250),
            Elektrikli(22, "Tank", 2000, 70, 76_500, 85_000),
            Elektrikli(23, "Slender", 2000, 65, 53_500, 59_000),
            Elektrikli(24, "Leopar", 2000, 70, 61_000, 68_500),
            Elektrikli(25, "Tornado", 1500, 75, 50_000, 56_000),
            Elektrikli(26, "Danilo", 2000, 70, 54_000, 61_000),
            Elektrikli(27, "Cosy", 600, 40, 28_250, 33_250));

        // Strada sitesinde motor gücü yalnızca E-Lite ve E-Next için yazıyor; diğerleri 250 W varsayıldı.
        mb.Entity<ElektrikliBisiklet>().HasData(
            Bisiklet(28, "E-Lite", 28, 56_270, batarya: 13m, aciklama: "Şehir tipi, gizli batarya, hidrolik fren."),
            Bisiklet(29, "E-Next", 20, 56_770, batarya: 12.8m, katlanir: true),
            Bisiklet(30, "E-Rapido", 20, 35_600, katlanir: true),
            Bisiklet(31, "E-Monster", 20, 59_700, katlanir: true, aciklama: "Yüksek torklu performans modeli."),
            Bisiklet(32, "E-Bro", 20, 39_970, katlanir: true, aciklama: "Fat bike, hidrolik disk fren."),
            Bisiklet(33, "E-Sis", 20, 34_900, aciklama: "Fat bike."),
            Bisiklet(34, "E-Moto", 20, 51_890, aciklama: "Fat bike, çift amortisör."),
            Bisiklet(35, "E-Gecko", 29, 149_970, aciklama: "Performans, hidrolik disk fren."),
            Bisiklet(36, "E-Trio", 20, 127_000, teker: 3, aciklama: "Üç teker, hidrolik disk fren."),
            Bisiklet(37, "E-Vibe", 20, 69_700, teker: 3, aciklama: "Üç teker, hidrolik disk fren."),
            Bisiklet(38, "E-Vo", 24, 52_390, teker: 3, aciklama: "Üç teker, mekanik disk fren."));

        // Örnek stok: model bazlı stok sayısı ve kritik stok uyarısının görülebilmesi için.
        mb.Entity<Arac>().HasData(
            StoktakiArac(1, 2, "CSNBLZ26000101", "Kırmızı", 105_750),
            StoktakiArac(2, 2, "CSNBLZ26000102", "Siyah", 105_750),
            StoktakiArac(3, 2, "CSNBLZ26000103", "Siyah", 105_750),
            StoktakiArac(4, 5, "CSNDKR26000201", "Beyaz", 127_000),
            StoktakiArac(5, 7, "CSNKNO26000301", "Mavi", 55_000),
            StoktakiArac(6, 13, "CSNCFP26000401", "Gri", 135_000),
            StoktakiArac(7, 18, "CSNWRK26000501", "Beyaz", 106_000),
            StoktakiArac(8, 28, "STRLIT26000601", "Siyah", 56_270),
            StoktakiArac(9, 28, "STRLIT26000602", "Beyaz", 56_270),
            StoktakiArac(10, 32, "STRBRO26000701", "Turuncu", 39_970));

        mb.Entity<EvrakTipi>().HasData(
            new EvrakTipi { Id = 1, Ad = Evraklar.Kimlik },
            new EvrakTipi { Id = 2, Ad = Evraklar.Fatura },
            new EvrakTipi { Id = 3, Ad = Evraklar.GarantiBelgesi },
            new EvrakTipi { Id = 4, Ad = Evraklar.TeslimTutanagi },
            new EvrakTipi { Id = 5, Ad = Evraklar.TrafikSigortasi },
            new EvrakTipi { Id = 6, Ad = Evraklar.Tescil });

        mb.Entity<Kategori>().HasData(
            new Kategori { Id = 1, Ad = "Dönüşüm Kiti" },
            new Kategori { Id = 2, Ad = "Aydınlatma" },
            new Kategori { Id = 3, Ad = "Lastik" },
            new Kategori { Id = 4, Ad = "Pedal ve Sele" },
            new Kategori { Id = 5, Ad = "Yedek Parça" },
            new Kategori { Id = 6, Ad = "Kask ve Ekipman" });

        mb.Entity<Urun>().HasData(
            new Urun { Id = 1, KategoriId = 1, MarkaId = Strada, StokKodu = "STR-KIT350", Ad = "350W Elektrikli Bisiklet Dönüşüm Kiti", SatisFiyati = 29_900, StokAdedi = 2, KritikStok = 1 },
            new Urun { Id = 2, KategoriId = 2, MarkaId = Strada, StokKodu = "STR-ST600", Ad = "ST-600 Çift Yönlü Şarjlı Far", SatisFiyati = 649, StokAdedi = 8, KritikStok = 3 },
            new Urun { Id = 3, KategoriId = 2, MarkaId = Strada, StokKodu = "STR-ST700", Ad = "ST-700 Şarjlı Ön Far", SatisFiyati = 649, StokAdedi = 5, KritikStok = 3 },
            new Urun { Id = 4, KategoriId = 2, MarkaId = Strada, StokKodu = "STR-R30", Ad = "R-30 Şarjlı Arka Lamba", SatisFiyati = 359, StokAdedi = 2, KritikStok = 3 },
            new Urun { Id = 5, KategoriId = 3, MarkaId = Rubena, StokKodu = "RUB-2040-RD", Ad = "Rubena 20x4.00 Road Lastik", SatisFiyati = 1_099, StokAdedi = 6, KritikStok = 4 },
            new Urun { Id = 6, KategoriId = 3, MarkaId = Rubena, StokKodu = "RUB-2040-OF", Ad = "Rubena 20x4.00 Off Road Lastik", SatisFiyati = 1_099, StokAdedi = 1, KritikStok = 4 });
    }

    private static BenzinliMotosiklet Benzinli(int id, string ad, decimal cc, decimal kw, decimal nakit, decimal taksitli,
        bool guvence = false, int teker = 2, string? aciklama = null) => new()
    {
        Id = id, MarkaId = CSN, Ad = ad, MotorHacmiCc = cc, GucKw = kw, NakitFiyat = nakit, TaksitliFiyat = taksitli,
        UretimGuvencesi = guvence, TekerSayisi = teker, Aciklama = aciklama
    };

    private static ElektrikliMotosiklet Elektrikli(int id, string ad, int watt, int menzil, decimal nakit, decimal taksitli,
        int teker = 2, string? aciklama = null) => new()
    {
        Id = id, MarkaId = CSN, Ad = ad, MotorGucuW = watt, MenzilKm = menzil, NakitFiyat = nakit, TaksitliFiyat = taksitli,
        TekerSayisi = teker, Aciklama = aciklama
    };

    private static ElektrikliBisiklet Bisiklet(int id, string ad, int jant, decimal fiyat, decimal? batarya = null,
        bool katlanir = false, int teker = 2, string? aciklama = null) => new()
    {
        Id = id, MarkaId = Strada, Ad = ad, JantBoyu = jant, MotorGucuW = 250, BataryaAh = batarya, Katlanir = katlanir,
        NakitFiyat = fiyat, TekerSayisi = teker, KritikStok = 1, Aciklama = aciklama
    };

    private static Arac StoktakiArac(int id, int modelId, string sasiNo, string renk, decimal fiyat) => new()
    {
        Id = id, ModelId = modelId, SasiNo = sasiNo, Renk = renk, ModelYili = 2026, SatisFiyati = fiyat
    };
}
