using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess;
using MotoBike.Entities;

namespace MotoBike.Business;

public class SatisServisi(Func<MotoBikeContext> baglamOlustur) : ServisBase(baglamOlustur)
{
    public List<SatisSatiri> Satirlar() => Calistir(db =>
        TamSorgu(db).OrderByDescending(s => s.Tarih).AsEnumerable()
            .Select(s => new SatisSatiri(s.Id, s.Tarih, s.Musteri.AdSoyad, s.Arac.Model.TamAd, s.Arac.SasiNo, s.Tutar,
                OdemeAdi(s.OdemeTipi), s.Evraklar.Count(e => !e.TeslimAlindi), s.Aciklama ?? ""))
            .ToList());

    /// <summary>Belgeler için satışı tüm ilişkileriyle getirir.</summary>
    public Satis Getir(int id) => Calistir(db =>
        TamSorgu(db).FirstOrDefault(s => s.Id == id) ?? throw new IsKuraliException("Satış bulunamadı."));

    public List<EvrakSatiri> Evraklar(int satisId) => Calistir(db =>
        db.SatisEvraklari.Include(e => e.EvrakTipi).AsNoTracking()
            .Where(e => e.SatisId == satisId).OrderBy(e => e.EvrakTipiId).AsEnumerable()
            .Select(e => new EvrakSatiri(e.SatisId, e.EvrakTipiId, e.EvrakTipi.Ad, e.TeslimAlindi))
            .ToList());

    /// <summary>
    /// Satışı kaydeder, aracı "Satıldı" yapar ve aracın tipine göre gerekli evrak listesini oluşturur.
    /// Evrak listesi modelin GerekliEvraklar() metodundan gelir (çok biçimlilik).
    /// </summary>
    public Satis SatisYap(int aracId, int musteriId, decimal tutar, OdemeTipi odemeTipi, string? aciklama) => Calistir(db =>
    {
        var arac = db.Araclar.Include(a => a.Model).FirstOrDefault(a => a.Id == aracId)
                   ?? throw new IsKuraliException("Araç bulunamadı.");
        if (!arac.SatisaUygun)
            throw new IsKuraliException($"Bu araç satışa uygun değil (durumu: {arac.Durum}).");
        if (!db.Musteriler.Any(m => m.Id == musteriId))
            throw new IsKuraliException("Müşteri bulunamadı.");

        var satis = new Satis { AracId = aracId, MusteriId = musteriId, Tutar = tutar, OdemeTipi = odemeTipi, Aciklama = aciklama };

        var evrakTipleri = db.EvrakTipleri.ToDictionary(t => t.Ad);
        foreach (var evrakAdi in arac.Model.GerekliEvraklar())
        {
            if (!evrakTipleri.TryGetValue(evrakAdi, out var tip))
            {
                tip = new EvrakTipi { Ad = evrakAdi };
                evrakTipleri[evrakAdi] = tip;
            }
            satis.Evraklar.Add(new SatisEvrak { EvrakTipi = tip });
        }

        arac.Durum = AracDurumu.Satildi;
        db.Satislar.Add(satis);
        db.SaveChanges();
        return satis;
    });

    public void EvrakDurumuDegistir(int satisId, int evrakTipiId, bool teslimAlindi) => Calistir(db =>
    {
        var evrak = db.SatisEvraklari.Find(satisId, evrakTipiId) ?? throw new IsKuraliException("Evrak bulunamadı.");
        evrak.TeslimAlindi = teslimAlindi;
        db.SaveChanges();
    });

    /// <summary>Satışı iptal eder; araç tekrar stoğa döner.</summary>
    public void Iptal(int satisId) => Calistir(db =>
    {
        var satis = db.Satislar.Include(s => s.Arac).FirstOrDefault(s => s.Id == satisId)
                    ?? throw new IsKuraliException("Satış bulunamadı.");
        satis.Arac.Durum = AracDurumu.Stokta;
        db.Satislar.Remove(satis);
        db.SaveChanges();
    });

    public static string OdemeAdi(OdemeTipi tip) => tip switch
    {
        OdemeTipi.KrediKarti => "Kredi kartı",
        _ => tip.ToString()
    };

    private static IQueryable<Satis> TamSorgu(MotoBikeContext db) => db.Satislar.AsNoTracking()
        .Include(s => s.Musteri)
        .Include(s => s.Arac).ThenInclude(a => a.Model).ThenInclude(m => m.Marka)
        .Include(s => s.Evraklar).ThenInclude(e => e.EvrakTipi);
}
