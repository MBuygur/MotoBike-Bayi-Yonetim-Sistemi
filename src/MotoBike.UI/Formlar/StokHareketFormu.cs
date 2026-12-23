using DevExpress.XtraEditors;
using MotoBike.Business;
using MotoBike.Entities;

namespace MotoBike.UI.Formlar;

public class StokHareketFormu : KayitFormu
{
    private const string Giris = "Giriş (alım / tedarikçi)", Cikis = "Çıkış (satış / kullanım)";

    private readonly LookUpEdit _urun;
    private readonly ComboBoxEdit _tip;
    private readonly SpinEdit _adet;
    private readonly TextEdit _aciklama;

    public StokHareketFormu(int? urunId = null) : base("Stok Hareketi")
    {
        _urun = Alan("Ürün *", Liste(Uygulama.Urunler.Satirlar(), nameof(UrunSatiri.Ad), secili: urunId));
        _tip = Alan("Hareket", Secenekler([Giris, Cikis]));
        _adet = Alan("Adet *", Sayi(1, 1, 100_000));
        _aciklama = Alan("Açıklama", Metin());
    }

    protected override bool Kaydet()
    {
        var tip = _tip.Text == Giris ? StokHareketTipi.Giris : StokHareketTipi.Cikis;
        Uygulama.Urunler.StokHareketiYap(SeciliId(_urun, "Ürün"), tip, (int)_adet.Value, BosIseNull(_aciklama));
        return true;
    }
}
