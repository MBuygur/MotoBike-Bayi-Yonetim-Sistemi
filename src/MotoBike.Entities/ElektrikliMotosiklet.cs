namespace MotoBike.Entities;

public class ElektrikliMotosiklet : AracModeli
{
    private int _motorGucuW;
    private int _menzilKm;

    public int MotorGucuW
    {
        get => _motorGucuW;
        set => _motorGucuW = value > 0 ? value : throw new ArgumentException("Motor gücü sıfırdan büyük olmalıdır.");
    }

    public int MenzilKm
    {
        get => _menzilKm;
        set => _menzilKm = value > 0 ? value : throw new ArgumentException("Menzil sıfırdan büyük olmalıdır.");
    }

    public override string TipAdi => "Elektrikli Motosiklet";

    public override string OzellikOzeti() => $"{MotorGucuW} W · {MenzilKm} km menzil";

    public override string GarantiBilgisi() =>
        "2 yıl garanti. Batarya garanti kapsamı dışındadır.";

    public override IReadOnlyList<string> GerekliEvraklar() =>
        [.. base.GerekliEvraklar(), Evraklar.TrafikSigortasi, Evraklar.Tescil];
}
