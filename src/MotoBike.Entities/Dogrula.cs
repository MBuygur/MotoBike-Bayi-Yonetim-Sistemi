namespace MotoBike.Entities;

/// <summary>Property'lerde kullanılan ortak doğrulama kuralları.</summary>
internal static class Dogrula
{
    public static string Zorunlu(string? deger, string alan, int maxUzunluk = 100)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new ArgumentException($"{alan} boş bırakılamaz.");

        deger = deger.Trim();
        if (deger.Length > maxUzunluk)
            throw new ArgumentException($"{alan} en fazla {maxUzunluk} karakter olabilir.");

        return deger;
    }

    public static string? Istege(string? deger, string alan, int maxUzunluk = 250)
    {
        if (string.IsNullOrWhiteSpace(deger))
            return null;

        return Zorunlu(deger, alan, maxUzunluk);
    }

    public static decimal Pozitif(decimal deger, string alan)
    {
        if (deger <= 0)
            throw new ArgumentException($"{alan} sıfırdan büyük olmalıdır.");
        return deger;
    }

    public static int NegatifOlamaz(int deger, string alan)
    {
        if (deger < 0)
            throw new ArgumentException($"{alan} negatif olamaz.");
        return deger;
    }
}
