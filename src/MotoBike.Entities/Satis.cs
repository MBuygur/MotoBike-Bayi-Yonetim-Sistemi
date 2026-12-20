namespace MotoBike.Entities;

public class Satis : BaseEntity
{
    private decimal _tutar;

    public int AracId { get; set; }
    public Arac Arac { get; set; } = null!;

    public int MusteriId { get; set; }
    public Musteri Musteri { get; set; } = null!;

    public DateTime Tarih { get; set; } = DateTime.Now;

    public decimal Tutar
    {
        get => _tutar;
        set => _tutar = Dogrula.Pozitif(value, "Satış tutarı");
    }

    public OdemeTipi OdemeTipi { get; set; }
    public string? Aciklama { get; set; }

    public ICollection<SatisEvrak> Evraklar { get; set; } = new List<SatisEvrak>();

    public bool EvraklarTamam => Evraklar.Count > 0 && Evraklar.All(e => e.TeslimAlindi);
}
