namespace MotoBike.Entities;

public class BenzinliMotosiklet : AracModeli
{
    private decimal _motorHacmiCc;
    private decimal _gucKw;

    public decimal MotorHacmiCc
    {
        get => _motorHacmiCc;
        set => _motorHacmiCc = Dogrula.Pozitif(value, "Motor hacmi");
    }

    public decimal GucKw
    {
        get => _gucKw;
        set => _gucKw = Dogrula.Pozitif(value, "Motor gücü");
    }

    /// <summary>CSN Motor'un bazı modellerde verdiği 2 yıl / 100.000 km üretim onarım güvencesi.</summary>
    public bool UretimGuvencesi { get; set; }

    public override string TipAdi => "Benzinli Motosiklet";

    public override string OzellikOzeti() => $"{MotorHacmiCc:0.#} cc · {GucKw:0.#} kW";

    public override string GarantiBilgisi() => UretimGuvencesi
        ? "2 yıl / 30.000 km yasal garanti + 2 yıl / 100.000 km üretim onarım güvencesi"
        : "2 yıl / 30.000 km yasal garanti (hangisi önce dolarsa)";

    public override IReadOnlyList<string> GerekliEvraklar() =>
        [.. base.GerekliEvraklar(), Evraklar.TrafikSigortasi, Evraklar.Tescil];
}
