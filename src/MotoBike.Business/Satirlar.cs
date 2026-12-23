namespace MotoBike.Business;

// Ekranlardaki listelerde gösterilen satır modelleri.

public record ModelStokSatiri(int Id, string Marka, string Model, string Tip, string Ozellik, decimal NakitFiyat,
    decimal? TaksitliFiyat, int Stok, int KritikStok, string Garanti)
{
    /// <summary>Stokta var ama kritik seviyede veya altında.</summary>
    public bool Kritik => Stok > 0 && Stok <= KritikStok;

    public string Durum => Stok == 0 ? "Stokta yok" : Kritik ? "Kritik" : "Yeterli";
}

public record AracSatiri(int Id, string Marka, string Model, string Tip, string SasiNo, string Renk, int ModelYili,
    int Km, decimal SatisFiyati, string Durum, bool IkinciEl)
{
    public string Gorunen => $"{Marka} {Model} - {Renk} ({SasiNo})";
}

public record SatisSatiri(int Id, DateTime Tarih, string Musteri, string Arac, string SasiNo, decimal Tutar,
    string OdemeTipi, int EksikEvrak, string Aciklama);

public record EvrakSatiri(int SatisId, int EvrakTipiId, string Evrak, bool TeslimAlindi);

public record AlisSatiri(int Id, DateTime Tarih, string Musteri, string Arac, string SasiNo, decimal Tutar, string Aciklama);

public record UrunSatiri(int Id, string StokKodu, string Ad, string Kategori, string Marka, int StokAdedi,
    int KritikStok, decimal SatisFiyati)
{
    public bool Kritik => StokAdedi <= KritikStok;
}

public record HareketSatiri(int Id, DateTime Tarih, string StokKodu, string Urun, string Tip, int Adet, string Aciklama);

public record OzetBilgisi(int StoktakiArac, int KritikModel, int KritikUrun, int ModelSayisi, int BuAySatisAdedi,
    decimal BuAySatisTutari, int EksikEvrakliSatis);
