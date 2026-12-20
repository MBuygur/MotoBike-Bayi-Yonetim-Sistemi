namespace MotoBike.Entities;

/// <summary>Aksesuar ve yedek parça kategorisi (Lastik, Aydınlatma, Dönüşüm Kiti...).</summary>
public class Kategori : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.Zorunlu(value, "Kategori adı", 50);
    }

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

    public override string ToString() => Ad;
}
