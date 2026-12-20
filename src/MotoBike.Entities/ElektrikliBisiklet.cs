namespace MotoBike.Entities;

public class ElektrikliBisiklet : AracModeli
{
    /// <summary>Bu güce kadar olan e-bisikletler ehliyet, plaka ve sigorta gerektirmez.</summary>
    public const int PlakasizAzamiGucW = 250;

    private int _jantBoyu;
    private int _motorGucuW;
    private decimal? _bataryaAh;

    public int JantBoyu
    {
        get => _jantBoyu;
        set => _jantBoyu = value is >= 12 and <= 29
            ? value
            : throw new ArgumentException("Jant boyu 12 ile 29 inç arasında olmalıdır.");
    }

    public int MotorGucuW
    {
        get => _motorGucuW;
        set => _motorGucuW = value > 0 ? value : throw new ArgumentException("Motor gücü sıfırdan büyük olmalıdır.");
    }

    public decimal? BataryaAh
    {
        get => _bataryaAh;
        set => _bataryaAh = value is null ? null : Dogrula.Pozitif(value.Value, "Batarya kapasitesi");
    }

    public bool Katlanir { get; set; }

    public bool PlakaGerekir => MotorGucuW > PlakasizAzamiGucW;

    public override string TipAdi => "Elektrikli Bisiklet";

    public override string OzellikOzeti()
    {
        var ozet = $"{JantBoyu} jant · {MotorGucuW} W";
        if (BataryaAh is not null) ozet += $" · {BataryaAh:0.#} Ah";
        if (Katlanir) ozet += " · katlanır";
        return ozet;
    }

    public override string GarantiBilgisi() =>
        "Teslimden itibaren 2 yıl garanti. Lastik, fren, vites aşınması ve sele hasarı kapsam dışıdır.";

    public override IReadOnlyList<string> GerekliEvraklar() => PlakaGerekir
        ? [.. base.GerekliEvraklar(), Evraklar.TrafikSigortasi, Evraklar.Tescil]
        : base.GerekliEvraklar();
}
