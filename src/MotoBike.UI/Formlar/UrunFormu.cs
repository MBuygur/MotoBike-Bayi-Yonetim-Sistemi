using DevExpress.XtraEditors;
using MotoBike.Entities;

namespace MotoBike.UI.Formlar;

public class UrunFormu : KayitFormu
{
    private readonly Urun _urun;
    private readonly LookUpEdit _kategori, _marka;
    private readonly TextEdit _kod, _ad;
    private readonly SpinEdit _stok, _kritik, _fiyat;

    public UrunFormu(Urun? urun = null) : base(urun is null ? "Yeni Aksesuar / Parça" : "Aksesuar / Parça Düzenle")
    {
        _urun = urun ?? new Urun();
        _kategori = Alan("Kategori *", Liste(Uygulama.Urunler.Kategoriler(), nameof(Kategori.Ad), secili: urun?.KategoriId));
        _marka = Alan("Marka", Liste(Uygulama.Katalog.Markalar(), nameof(Marka.Ad), secili: urun?.MarkaId));
        _kod = Alan("Stok kodu *", Metin(urun?.StokKodu));
        _ad = Alan("Ürün adı *", Metin(urun?.Ad));
        _stok = Alan("Başlangıç stoğu", Sayi(urun?.StokAdedi ?? 0, 0, 100_000));
        _stok.Enabled = urun is null; // sonradan stok yalnızca stok hareketiyle değişir
        _kritik = Alan("Kritik stok", Sayi(urun?.KritikStok ?? 3, 0, 100_000));
        _fiyat = Alan("Satış fiyatı (TL) *", Sayi(urun?.SatisFiyati ?? 0, 0, 1_000_000, true));
    }

    protected override bool Kaydet()
    {
        _urun.KategoriId = SeciliId(_kategori, "Kategori");
        _urun.MarkaId = _marka.EditValue as int?;
        _urun.StokKodu = _kod.Text;
        _urun.Ad = _ad.Text;
        _urun.StokAdedi = (int)_stok.Value;
        _urun.KritikStok = (int)_kritik.Value;
        _urun.SatisFiyati = _fiyat.Value;
        Uygulama.Urunler.Kaydet(_urun);
        return true;
    }
}
