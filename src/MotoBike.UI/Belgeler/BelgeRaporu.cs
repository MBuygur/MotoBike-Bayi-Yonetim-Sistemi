using System.Globalization;
using DevExpress.Drawing;
using DevExpress.XtraReports.UI;
using MotoBike.Entities;

namespace MotoBike.UI.Belgeler;

/// <summary>
/// Satışa ait yazdırılabilir belgelerin (XtraReports) ortak atası. Başlık, müşteri ve araç bölümü
/// burada çizilir; her belge kendi içeriğini IcerikEkle() metodunu ezerek ekler.
/// </summary>
public abstract class BelgeRaporu : XtraReport
{
    private const float Genislik = 640;
    protected static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private readonly DetailBand _detay = new();
    private float _y;

    protected BelgeRaporu(Satis satis)
    {
        Satis = satis;
        Bands.Add(_detay);
    }

    protected Satis Satis { get; }
    protected abstract string BelgeAdi { get; }

    /// <summary>Belgeyi oluşturur (yapıcıda sanal metot çağırmamak için ayrı tutulur).</summary>
    public BelgeRaporu Olustur()
    {
        var arac = Satis.Arac;
        var model = arac.Model;

        Yazi("MotoBike Motosiklet & Bisiklet Bayi", 11, kalin: true);
        Yazi(BelgeAdi.ToUpper(Tr), 18, kalin: true, yukseklik: 34);
        Yazi($"Belge No: {Satis.Id:00000}    Tarih: {Satis.Tarih:dd.MM.yyyy HH:mm}", 9);
        Bosluk();

        Bolum("Müşteri");
        Satir("Ad Soyad", Satis.Musteri.AdSoyad);
        Satir("TC Kimlik No", Satis.Musteri.TcKimlikNo ?? "-");
        Satir("Telefon", Satis.Musteri.Telefon);
        Satir("Adres", Satis.Musteri.Adres ?? "-");
        Bosluk();

        Bolum("Araç");
        Satir("Marka / Model", model.TamAd);
        Satir("Tip", model.TipAdi);
        Satir("Özellikler", model.OzellikOzeti());
        Satir("Şasi No", arac.SasiNo);
        Satir("Motor No", arac.MotorNo ?? "-");
        Satir("Renk / Model Yılı", $"{arac.Renk} / {arac.ModelYili}");
        Satir("Kilometre", $"{arac.Km:N0} km {(arac.IkinciEl ? "(2. el)" : "(sıfır)")}");
        Bosluk();

        IcerikEkle();

        Bosluk(30);
        Yazi("Teslim Eden (Bayi)                                                   Teslim Alan (Müşteri)", 10, kalin: true);
        Yazi("İmza:                                                                          İmza:", 10, yukseklik: 40);
        Bosluk();
        Yazi("Bu belge işletme içi kullanım içindir; resmi fatura yerine geçmez.", 8);

        _detay.HeightF = _y + 10;
        return this;
    }

    protected abstract void IcerikEkle();

    protected void Bolum(string baslik)
    {
        Yazi(baslik, 12, kalin: true, yukseklik: 24);
    }

    protected void Satir(string etiket, string deger)
    {
        Etiket(etiket, 0, 170, 9, kalin: true);
        Etiket(deger, 170, Genislik - 170, 9, kalin: false);
        _y += 20;
    }

    protected void Yazi(string metin, float boyut, bool kalin = false, float yukseklik = 22)
    {
        Etiket(metin, 0, Genislik, boyut, kalin, yukseklik);
        _y += yukseklik;
    }

    protected void Bosluk(float yukseklik = 12) => _y += yukseklik;

    private void Etiket(string metin, float x, float genislik, float boyut, bool kalin, float yukseklik = 20) =>
        _detay.Controls.Add(new XRLabel
        {
            Text = metin,
            LocationF = new PointF(x, _y),
            SizeF = new SizeF(genislik, yukseklik),
            Font = new DXFont("Segoe UI", boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            Multiline = true
        });
}
