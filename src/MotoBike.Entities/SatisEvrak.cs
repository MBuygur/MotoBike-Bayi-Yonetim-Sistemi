namespace MotoBike.Entities;

/// <summary>Bir satışta istenen evrak ve teslim alınıp alınmadığı (Satis ile EvrakTipi arasında çoka-çok).</summary>
public class SatisEvrak
{
    public int SatisId { get; set; }
    public Satis Satis { get; set; } = null!;

    public int EvrakTipiId { get; set; }
    public EvrakTipi EvrakTipi { get; set; } = null!;

    public bool TeslimAlindi { get; set; }
}
