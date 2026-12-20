namespace MotoBike.Entities;

/// <summary>
/// Katalogdaki bir model (ör. CSN Blaze, Strada E-Lite). Bayideki her fiziksel araç bir <see cref="Arac"/> kaydıdır.
/// Araç tipine göre değişen kurallar (evrak, garanti, özellik) alt sınıflarda tanımlanır.
/// </summary>
public abstract class AracModeli : BaseEntity
{
    private string _ad = string.Empty;
    private int _tekerSayisi = 2;
    private decimal _nakitFiyat;
    private decimal? _taksitliFiyat;
    private int _kritikStok = 2;

    public int MarkaId { get; set; }
    public Marka Marka { get; set; } = null!;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.Zorunlu(value, "Model adı", 80);
    }

    public int TekerSayisi
    {
        get => _tekerSayisi;
        set => _tekerSayisi = value is 2 or 3
            ? value
            : throw new ArgumentException("Teker sayısı 2 veya 3 olmalıdır.");
    }

    public decimal NakitFiyat
    {
        get => _nakitFiyat;
        set => _nakitFiyat = Dogrula.Pozitif(value, "Nakit fiyat");
    }

    public decimal? TaksitliFiyat
    {
        get => _taksitliFiyat;
        set => _taksitliFiyat = value is null ? null : Dogrula.Pozitif(value.Value, "Taksitli fiyat");
    }

    /// <summary>Stoktaki araç sayısı bu değere inince model kritik stokta sayılır.</summary>
    public int KritikStok
    {
        get => _kritikStok;
        set => _kritikStok = Dogrula.NegatifOlamaz(value, "Kritik stok");
    }

    public string? Aciklama { get; set; }

    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();

    public abstract string TipAdi { get; }

    /// <summary>Listelerde gösterilen kısa teknik özet (ör. "124 cc · 6,8 kW").</summary>
    public abstract string OzellikOzeti();

    public abstract string GarantiBilgisi();

    /// <summary>Satışta teslim alınması gereken evraklar. Alt sınıflar kendi tipine göre genişletir.</summary>
    public virtual IReadOnlyList<string> GerekliEvraklar() =>
        [Evraklar.Kimlik, Evraklar.Fatura, Evraklar.GarantiBelgesi, Evraklar.TeslimTutanagi];

    public string TamAd => Marka is null ? Ad : $"{Marka.Ad} {Ad}";

    public override string ToString() => TamAd;
}
