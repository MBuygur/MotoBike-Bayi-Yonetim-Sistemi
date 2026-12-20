namespace MotoBike.Entities;

public class Musteri : BaseEntity
{
    private string _adSoyad = string.Empty;
    private string? _tcKimlikNo;
    private string _telefon = string.Empty;
    private string? _email;

    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = Dogrula.Zorunlu(value, "Ad soyad", 100);
    }

    public string? TcKimlikNo
    {
        get => _tcKimlikNo;
        set
        {
            var tc = Dogrula.Istege(value, "TC kimlik no", 11);
            if (tc is not null && !TcKimlikGecerliMi(tc))
                throw new ArgumentException("TC kimlik no geçersiz.");
            _tcKimlikNo = tc;
        }
    }

    public string Telefon
    {
        get => _telefon;
        set
        {
            var telefon = Dogrula.Zorunlu(value, "Telefon", 20);
            if (telefon.Count(char.IsDigit) < 10)
                throw new ArgumentException("Telefon numarası en az 10 haneli olmalıdır.");
            _telefon = telefon;
        }
    }

    public string? Email
    {
        get => _email;
        set
        {
            var email = Dogrula.Istege(value, "E-posta", 100);
            if (email is not null && !email.Contains('@'))
                throw new ArgumentException("E-posta adresi geçersiz.");
            _email = email;
        }
    }

    public string? Adres { get; set; }

    public ICollection<Satis> Satislar { get; set; } = new List<Satis>();
    public ICollection<Alis> Alislar { get; set; } = new List<Alis>();

    /// <summary>11 hane, ilk hane sıfır değil, 10. ve 11. haneler resmi algoritmaya uygun.</summary>
    public static bool TcKimlikGecerliMi(string tc)
    {
        if (tc.Length != 11 || !tc.All(char.IsDigit) || tc[0] == '0')
            return false;

        int[] d = tc.Select(c => c - '0').ToArray();
        int tek = d[0] + d[2] + d[4] + d[6] + d[8];
        int cift = d[1] + d[3] + d[5] + d[7];

        int onuncu = ((tek * 7) - cift) % 10;
        if (onuncu < 0) onuncu += 10;

        int onBirinci = d.Take(10).Sum() % 10;
        return d[9] == onuncu && d[10] == onBirinci;
    }

    public override string ToString() => AdSoyad;
}
