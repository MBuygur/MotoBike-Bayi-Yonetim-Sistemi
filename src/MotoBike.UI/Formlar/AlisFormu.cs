using DevExpress.XtraEditors;
using MotoBike.Entities;

namespace MotoBike.UI.Formlar;

/// <summary>Müşteriden 2. el araç alımı: araç bilgileri AracFormu'ndan miras alınır, müşteri ve tutar eklenir.</summary>
public class AlisFormu : AracFormu
{
    private LookUpEdit _musteri = null!;
    private SpinEdit _tutar = null!;
    private TextEdit _aciklama = null!;

    public AlisFormu() : base(null, "2. El Araç Alışı", durumGoster: false) { }

    protected override void BaslangicAlanlari()
    {
        _musteri = Alan("Satan müşteri *", Liste(Uygulama.Musteriler.Listele(), nameof(Musteri.AdSoyad)));
        _tutar = Alan("Alış tutarı (TL) *", Sayi(0, 0, 10_000_000, true));
        _aciklama = Alan("Not", Metin());
    }

    protected override bool Kaydet()
    {
        var musteriId = SeciliId(_musteri, "Müşteri");
        if (_tutar.Value <= 0) throw new ArgumentException("Alış tutarı girin.");
        Uygulama.Alislar.AlisYap(musteriId, AracBilgisi(), _tutar.Value, BosIseNull(_aciklama));
        return true;
    }
}
