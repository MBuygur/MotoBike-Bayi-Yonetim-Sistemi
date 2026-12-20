namespace MotoBike.Entities;

public class Marka : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.Zorunlu(value, "Marka adı", 50);
    }

    public ICollection<AracModeli> Modeller { get; set; } = new List<AracModeli>();
    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

    public override string ToString() => Ad;
}
