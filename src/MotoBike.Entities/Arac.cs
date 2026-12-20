namespace MotoBike.Entities;

/// <summary>Bayideki fiziksel bir araç; şasi numarasıyla takip edilir.</summary>
public class Arac : BaseEntity
{
    private string _sasiNo = string.Empty;
    private string _renk = string.Empty;
    private int _modelYili = DateTime.Today.Year;
    private int _km;
    private decimal? _alisFiyati;
    private decimal _satisFiyati;

    public int ModelId { get; set; }
    public AracModeli Model { get; set; } = null!;

    public string SasiNo
    {
        get => _sasiNo;
        set => _sasiNo = Dogrula.Zorunlu(value, "Şasi no", 30).ToUpperInvariant();
    }

    public string? MotorNo { get; set; }

    public string Renk
    {
        get => _renk;
        set => _renk = Dogrula.Zorunlu(value, "Renk", 30);
    }

    public int ModelYili
    {
        get => _modelYili;
        set => _modelYili = value >= 1990 && value <= DateTime.Today.Year + 1
            ? value
            : throw new ArgumentException($"Model yılı 1990 ile {DateTime.Today.Year + 1} arasında olmalıdır.");
    }

    public int Km
    {
        get => _km;
        set => _km = Dogrula.NegatifOlamaz(value, "Kilometre");
    }

    public decimal? AlisFiyati
    {
        get => _alisFiyati;
        set => _alisFiyati = value is null ? null : Dogrula.Pozitif(value.Value, "Alış fiyatı");
    }

    public decimal SatisFiyati
    {
        get => _satisFiyati;
        set => _satisFiyati = Dogrula.Pozitif(value, "Satış fiyatı");
    }

    public AracDurumu Durum { get; set; } = AracDurumu.Stokta;
    public bool IkinciEl { get; set; }

    public ICollection<Satis> Satislar { get; set; } = new List<Satis>();
    public ICollection<Alis> Alislar { get; set; } = new List<Alis>();

    public bool SatisaUygun => Durum == AracDurumu.Stokta;

    public override string ToString() => $"{Model?.TamAd} - {Renk} ({SasiNo})";
}
