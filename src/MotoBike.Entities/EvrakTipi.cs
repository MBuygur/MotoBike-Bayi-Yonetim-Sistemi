namespace MotoBike.Entities;

public class EvrakTipi : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.Zorunlu(value, "Evrak adı", 60);
    }

    public ICollection<SatisEvrak> SatisEvraklari { get; set; } = new List<SatisEvrak>();

    public override string ToString() => Ad;
}
