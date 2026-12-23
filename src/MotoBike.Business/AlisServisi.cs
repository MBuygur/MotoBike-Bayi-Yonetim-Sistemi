using Microsoft.EntityFrameworkCore;
using MotoBike.DataAccess;
using MotoBike.Entities;

namespace MotoBike.Business;

/// <summary>Müşteriden 2. el / takas araç alımı.</summary>
public class AlisServisi(Func<MotoBikeContext> baglamOlustur) : ServisBase(baglamOlustur)
{
    public List<AlisSatiri> Satirlar() => Calistir(db =>
        db.Alislar.AsNoTracking()
            .Include(a => a.Musteri)
            .Include(a => a.Arac).ThenInclude(a => a.Model).ThenInclude(m => m.Marka)
            .OrderByDescending(a => a.Tarih).AsEnumerable()
            .Select(a => new AlisSatiri(a.Id, a.Tarih, a.Musteri.AdSoyad, a.Arac.Model.TamAd, a.Arac.SasiNo, a.Tutar,
                a.Aciklama ?? ""))
            .ToList());

    /// <summary>Alınan aracı 2. el olarak stoğa ekler ve alış kaydını oluşturur.</summary>
    public void AlisYap(int musteriId, Arac arac, decimal tutar, string? aciklama) => Calistir(db =>
    {
        if (!db.Musteriler.Any(m => m.Id == musteriId))
            throw new IsKuraliException("Müşteri bulunamadı.");
        if (db.Araclar.Any(a => a.SasiNo == arac.SasiNo))
            throw new IsKuraliException($"{arac.SasiNo} şasi numaralı araç zaten kayıtlı.");

        arac.IkinciEl = true;
        arac.Durum = AracDurumu.Stokta;
        arac.AlisFiyati = tutar;

        db.Alislar.Add(new Alis { Arac = arac, MusteriId = musteriId, Tutar = tutar, Aciklama = aciklama });
        db.SaveChanges();
    });
}
