using DevExpress.XtraEditors;
using MotoBike.Business;
using MotoBike.Entities;

namespace MotoBike.UI.Formlar;

/// <summary>
/// Satış. Araç seçildiğinde, aracın modeline göre gerekli evraklar ve garanti bilgisi gösterilir
/// (model.GerekliEvraklar() ve model.GarantiBilgisi() alt sınıfa göre farklı sonuç verir).
/// </summary>
public class SatisFormu : KayitFormu
{
    private readonly LookUpEdit _arac, _musteri;
    private readonly SpinEdit _tutar;
    private readonly ComboBoxEdit _odeme;
    private readonly TextEdit _aciklama;
    private readonly MemoEdit _bilgi;

    public SatisFormu(int? aracId = null) : base("Araç Satışı", 560)
    {
        _arac = Alan("Araç (stokta) *", Liste(Uygulama.Araclar.Satirlar(sadeceStoktakiler: true), nameof(AracSatiri.Gorunen)));
        _musteri = Alan("Müşteri *", Liste(Uygulama.Musteriler.Listele(), nameof(Musteri.AdSoyad)));
        _tutar = Alan("Satış tutarı (TL) *", Sayi(0, 0, 10_000_000, true));
        _odeme = Alan("Ödeme tipi", Secenekler(Enum.GetNames<OdemeTipi>()));
        _aciklama = Alan("Not", Metin());
        var bilgi = CokSatir();
        bilgi.Height = 190;
        bilgi.Properties.ReadOnly = true;
        _bilgi = Alan("Evrak ve garanti", bilgi);

        _arac.EditValueChanged += (_, _) => AracBilgisiniGoster();
        if (aracId is not null) _arac.EditValue = aracId;
    }

    private void AracBilgisiniGoster()
    {
        if (_arac.EditValue is not int id || Uygulama.Araclar.Getir(id) is not { } arac) return;

        _tutar.Value = arac.SatisFiyati;
        var model = arac.Model;
        _bilgi.Text = $"{model.TipAdi} · {model.OzellikOzeti()}\r\n\r\n" +
                      "Teslim alınması gereken evraklar:\r\n• " + string.Join("\r\n• ", model.GerekliEvraklar()) +
                      $"\r\n\r\nGaranti: {model.GarantiBilgisi()}";
    }

    protected override bool Kaydet()
    {
        var satis = Uygulama.Satislar.SatisYap(SeciliId(_arac, "Araç"), SeciliId(_musteri, "Müşteri"), _tutar.Value,
            Enum.Parse<OdemeTipi>(_odeme.Text), BosIseNull(_aciklama));
        Mesaj.Bilgi($"Satış kaydedildi (No: {satis.Id}). Evrak durumunu Satışlar ekranından işaretleyebilirsiniz.");
        return true;
    }
}
