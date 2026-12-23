using DevExpress.XtraEditors;
using MotoBike.Entities;

namespace MotoBike.UI.Formlar;

public class MusteriFormu : KayitFormu
{
    private readonly Musteri _musteri;
    private readonly TextEdit _adSoyad, _tc, _telefon, _email;
    private readonly MemoEdit _adres;

    public MusteriFormu(Musteri? musteri = null) : base(musteri is null ? "Yeni Müşteri" : "Müşteri Düzenle")
    {
        _musteri = musteri ?? new Musteri();
        _adSoyad = Alan("Ad Soyad *", Metin(_musteri.AdSoyad));
        _tc = Alan("TC Kimlik No", Metin(_musteri.TcKimlikNo));
        _tc.Properties.MaxLength = 11;
        _telefon = Alan("Telefon *", Metin(_musteri.Telefon));
        _email = Alan("E-posta", Metin(_musteri.Email));
        _adres = Alan("Adres", CokSatir(_musteri.Adres));
    }

    protected override bool Kaydet()
    {
        _musteri.AdSoyad = _adSoyad.Text;
        _musteri.TcKimlikNo = BosIseNull(_tc);
        _musteri.Telefon = _telefon.Text;
        _musteri.Email = BosIseNull(_email);
        _musteri.Adres = BosIseNull(_adres);
        Uygulama.Musteriler.Kaydet(_musteri);
        return true;
    }
}
