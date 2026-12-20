namespace MotoBike.Entities;

public class StokHareketi : BaseEntity
{
    private int _adet;

    public int UrunId { get; set; }
    public Urun Urun { get; set; } = null!;

    public DateTime Tarih { get; set; } = DateTime.Now;
    public StokHareketTipi Tip { get; set; }

    public int Adet
    {
        get => _adet;
        set => _adet = value > 0 ? value : throw new ArgumentException("Adet sıfırdan büyük olmalıdır.");
    }

    public string? Aciklama { get; set; }
}
