using System.Globalization;
using System.Text;
using MotoBike.AI;

namespace MotoBike.Business;

/// <summary>
/// Yapay zeka özellikleri: ilan metni, müşteriye model önerisi ve stok asistanı.
/// Katalog ve stok bilgisi istemle birlikte modele gönderilir. Yapay zeka ayarlanmamışsa
/// (API anahtarı yoksa) kural tabanlı çevrimdışı yanıt üretilir, böylece uygulama yine çalışır.
/// </summary>
public class AsistanServisi(IAIService? ai, KatalogServisi katalog, AracServisi araclar, UrunServisi urunler)
{
    private const string Sistem =
        "Sen bir motosiklet ve elektrikli bisiklet bayisinin satış asistanısın. Türkçe, kısa ve net yaz. " +
        "Yalnızca sana verilen katalog ve stok bilgilerini kullan, bilgi uydurma. Fiyatları TL olarak yaz.";

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public bool Etkin => ai is not null;
    public string SaglayiciAdi => ai?.Ad ?? "Çevrimdışı mod (yapay zeka ayarlanmadı)";

    public async Task<string> IlanMetniAsync(int aracId)
    {
        var arac = araclar.Getir(aracId) ?? throw new IsKuraliException("Araç bulunamadı.");
        var m = arac.Model;
        var bilgi = $"Araç: {m.TamAd} ({m.TipAdi}), {arac.ModelYili} model, {arac.Renk}, {arac.Km} km, " +
                    $"{(arac.IkinciEl ? "ikinci el" : "sıfır")}. Özellikler: {m.OzellikOzeti()}. " +
                    $"Fiyat: {arac.SatisFiyati.ToString("N0", Tr)} TL. Garanti: {m.GarantiBilgisi()}. {m.Aciklama}";

        if (ai is null)
            return $"🏍️ {m.TamAd} – {arac.ModelYili} – {arac.Renk}\n\n{m.OzellikOzeti()}\n{(arac.IkinciEl ? $"İkinci el, {arac.Km} km" : "Sıfır kilometre")}\n" +
                   $"Garanti: {m.GarantiBilgisi()}\n\nFiyat: {arac.SatisFiyati.ToString("N0", Tr)} TL\nBayimize bekleriz!";

        return await ai.YanitAlAsync(Sistem,
            "Aşağıdaki araç için ikinci el / sıfır araç ilan sitelerine uygun, dikkat çekici bir satış ilanı yaz. " +
            "Başlık, 3-5 madde halinde öne çıkan özellik ve kısa bir kapanış cümlesi olsun.\n\n" + bilgi);
    }

    public async Task<string> ModelOnerisiAsync(string ihtiyac)
    {
        if (string.IsNullOrWhiteSpace(ihtiyac))
            throw new IsKuraliException("Müşterinin ihtiyacını yazın.");

        var modeller = katalog.StokListesi();

        if (ai is null)
        {
            var stokta = modeller.Where(x => x.Stok > 0).OrderBy(x => x.NakitFiyat).Take(5)
                .Select(x => $"• {x.Marka} {x.Model} – {x.Ozellik} – {x.NakitFiyat.ToString("N0", Tr)} TL (stok: {x.Stok})");
            return "Çevrimdışı mod: ihtiyaç yorumlanamadı. Stoktaki en uygun fiyatlı modeller:\n" + string.Join("\n", stokta);
        }

        var katalogMetni = new StringBuilder();
        foreach (var x in modeller)
            katalogMetni.AppendLine($"- {x.Marka} {x.Model} | {x.Tip} | {x.Ozellik} | nakit {x.NakitFiyat:N0} TL | stok {x.Stok}");

        return await ai.YanitAlAsync(Sistem,
            $"Müşterinin ihtiyacı: \"{ihtiyac}\"\n\n" +
            "Katalogdan en uygun 2-3 modeli öner ve her birini tek cümleyle gerekçelendir. Stokta olanları öncele. " +
            "250 W ve altı elektrikli bisikletler ehliyet, plaka ve sigorta gerektirmez; motosikletler gerektirir.\n\n" +
            "Katalog:\n" + katalogMetni);
    }

    public async Task<string> StokAnaliziAsync()
    {
        var kritikModeller = katalog.StokListesi().Where(x => x.Stok <= x.KritikStok).ToList();
        var kritikUrunler = urunler.Satirlar().Where(u => u.Kritik).ToList();

        var veri = new StringBuilder("Kritik stoktaki modeller (stok / kritik seviye):\n");
        foreach (var x in kritikModeller.Where(x => x.Stok > 0))
            veri.AppendLine($"- {x.Marka} {x.Model} ({x.Tip}): {x.Stok} / {x.KritikStok}");
        veri.AppendLine($"Stokta hiç olmayan model sayısı: {kritikModeller.Count(x => x.Stok == 0)}");
        veri.AppendLine("Kritik stoktaki aksesuar ve parçalar:");
        foreach (var u in kritikUrunler)
            veri.AppendLine($"- {u.StokKodu} {u.Ad}: {u.StokAdedi} / {u.KritikStok}");

        if (ai is null)
            return "Çevrimdışı mod – sipariş verilmesi önerilenler:\n\n" + veri;

        return await ai.YanitAlAsync(Sistem,
            "Aşağıdaki stok durumuna göre tedarikçilere (CSN Motor ve Strada) verilecek siparişi öncelik sırasıyla öner. " +
            "Her kalem için önerilen adet ve kısa gerekçe yaz. Sonunda tek cümlelik genel değerlendirme yap.\n\n" + veri);
    }
}
