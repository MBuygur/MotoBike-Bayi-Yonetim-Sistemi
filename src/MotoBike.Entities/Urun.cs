namespace MotoBike.Entities;

/// <summary>Adetle takip edilen aksesuar veya yedek parça.</summary>
public class Urun : BaseEntity
{
    private string _stokKodu = string.Empty;
    private string _ad = string.Empty;
    private int _stokAdedi;
    private int _kritikStok = 3;
    private decimal _satisFiyati;

    public int KategoriId { get; set; }
    public Kategori Kategori { get; set; } = null!;

    public int? MarkaId { get; set; }
    public Marka? Marka { get; set; }

    public string StokKodu
    {
        get => _stokKodu;
        set => _stokKodu = Dogrula.Zorunlu(value, "Stok kodu", 30).ToUpperInvariant();
    }

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.Zorunlu(value, "Ürün adı", 100);
    }

    public int StokAdedi
    {
        get => _stokAdedi;
        set => _stokAdedi = Dogrula.NegatifOlamaz(value, "Stok adedi");
    }

    public int KritikStok
    {
        get => _kritikStok;
        set => _kritikStok = Dogrula.NegatifOlamaz(value, "Kritik stok");
    }

    public decimal SatisFiyati
    {
        get => _satisFiyati;
        set => _satisFiyati = Dogrula.Pozitif(value, "Satış fiyatı");
    }

    public ICollection<StokHareketi> Hareketler { get; set; } = new List<StokHareketi>();

    public bool KritikMi => StokAdedi <= KritikStok;

    /// <summary>Stok adedini değiştirir ve kaydedilecek hareketi döner.</summary>
    public StokHareketi HareketUygula(StokHareketTipi tip, int adet, string? aciklama = null)
    {
        if (adet <= 0)
            throw new ArgumentException("Adet sıfırdan büyük olmalıdır.");

        if (tip == StokHareketTipi.Cikis && adet > StokAdedi)
            throw new InvalidOperationException($"Yetersiz stok: {Ad} için stokta {StokAdedi} adet var.");

        StokAdedi += tip == StokHareketTipi.Giris ? adet : -adet;

        var hareket = new StokHareketi { Urun = this, Tip = tip, Adet = adet, Aciklama = aciklama };
        Hareketler.Add(hareket);
        return hareket;
    }

    public override string ToString() => $"{StokKodu} - {Ad}";
}
