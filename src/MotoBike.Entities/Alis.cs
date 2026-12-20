namespace MotoBike.Entities;

/// <summary>Müşteriden 2. el veya takas olarak araç alımı.</summary>
public class Alis : BaseEntity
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
        set => _tutar = Dogrula.Pozitif(value, "Alış tutarı");
    }

    public string? Aciklama { get; set; }
}
