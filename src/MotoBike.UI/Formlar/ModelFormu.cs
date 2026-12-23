using DevExpress.XtraEditors;
using MotoBike.Entities;

namespace MotoBike.UI.Formlar;

/// <summary>Model ekleme/düzenleme. Seçilen araç tipine göre ilgili alanlar gösterilir.</summary>
public class ModelFormu : KayitFormu
{
    private const string Benzinli = "Benzinli Motosiklet", ElektrikliMoto = "Elektrikli Motosiklet", Bisiklet = "Elektrikli Bisiklet";

    private readonly AracModeli? _model;
    private readonly ComboBoxEdit _tip;
    private readonly LookUpEdit _marka;
    private readonly TextEdit _ad;
    private readonly SpinEdit _teker, _nakit, _taksitli, _kritik;
    private readonly SpinEdit _cc, _kw, _watt, _menzil, _jant, _batarya;
    private readonly CheckEdit _guvence, _katlanir;
    private readonly MemoEdit _aciklama;

    public ModelFormu(AracModeli? model = null) : base(model is null ? "Yeni Model" : "Model Düzenle")
    {
        _model = model;
        _tip = Alan("Araç tipi", Secenekler([Benzinli, ElektrikliMoto, Bisiklet], model?.TipAdi));
        _tip.Enabled = model is null;
        _marka = Alan("Marka *", Liste(Uygulama.Katalog.Markalar(), nameof(Marka.Ad), secili: model?.MarkaId));
        _ad = Alan("Model adı *", Metin(model?.Ad));
        _teker = Alan("Teker sayısı", Sayi(model?.TekerSayisi ?? 2, 2, 3));
        _nakit = Alan("Nakit fiyat (TL) *", Sayi(model?.NakitFiyat ?? 0, 0, 10_000_000, true));
        _taksitli = Alan("Taksitli fiyat (TL)", Sayi(model?.TaksitliFiyat ?? 0, 0, 10_000_000, true));
        _kritik = Alan("Kritik stok", Sayi(model?.KritikStok ?? 2, 0, 1000));

        var b = model as BenzinliMotosiklet;
        var e = model as ElektrikliMotosiklet;
        var bs = model as ElektrikliBisiklet;
        _cc = Alan("Motor hacmi (cc)", Sayi(b?.MotorHacmiCc ?? 125, 0, 2000, true));
        _kw = Alan("Motor gücü (kW)", Sayi(b?.GucKw ?? 6.8m, 0, 200, true));
        _guvence = Alan(" ", Secim("2 yıl / 100.000 km üretim onarım güvencesi", b?.UretimGuvencesi ?? false));
        _watt = Alan("Motor gücü (W)", Sayi(e?.MotorGucuW ?? bs?.MotorGucuW ?? 250, 0, 20_000));
        _menzil = Alan("Menzil (km)", Sayi(e?.MenzilKm ?? 50, 0, 1000));
        _jant = Alan("Jant boyu (inç)", Sayi(bs?.JantBoyu ?? 20, 12, 29));
        _batarya = Alan("Batarya (Ah)", Sayi(bs?.BataryaAh ?? 0, 0, 100, true));
        _katlanir = Alan(" ", Secim("Katlanır", bs?.Katlanir ?? false));
        _aciklama = Alan("Açıklama", CokSatir(model?.Aciklama));

        _tip.SelectedIndexChanged += (_, _) => { TipAlanlariniGoster(); BoyutuAyarla(); };
        TipAlanlariniGoster();
    }

    private void TipAlanlariniGoster()
    {
        var tip = _tip.Text;
        foreach (var c in new Control[] { _cc, _kw, _guvence }) Goster(c, tip == Benzinli);
        Goster(_menzil, tip == ElektrikliMoto);
        foreach (var c in new Control[] { _jant, _batarya, _katlanir }) Goster(c, tip == Bisiklet);
        Goster(_watt, tip != Benzinli);
    }

    protected override bool Kaydet()
    {
        AracModeli model = _model ?? _tip.Text switch
        {
            Benzinli => new BenzinliMotosiklet(),
            ElektrikliMoto => new ElektrikliMotosiklet(),
            _ => new ElektrikliBisiklet()
        };

        model.MarkaId = SeciliId(_marka, "Marka");
        model.Ad = _ad.Text;
        model.TekerSayisi = (int)_teker.Value;
        model.NakitFiyat = _nakit.Value;
        model.TaksitliFiyat = _taksitli.Value > 0 ? _taksitli.Value : null;
        model.KritikStok = (int)_kritik.Value;
        model.Aciklama = BosIseNull(_aciklama);

        // Tipe özel alanlar: hangi alt sınıf olduğuna göre (pattern matching) doldurulur.
        switch (model)
        {
            case BenzinliMotosiklet b:
                b.MotorHacmiCc = _cc.Value;
                b.GucKw = _kw.Value;
                b.UretimGuvencesi = _guvence.Checked;
                break;
            case ElektrikliMotosiklet e:
                e.MotorGucuW = (int)_watt.Value;
                e.MenzilKm = (int)_menzil.Value;
                break;
            case ElektrikliBisiklet bs:
                bs.JantBoyu = (int)_jant.Value;
                bs.MotorGucuW = (int)_watt.Value;
                bs.BataryaAh = _batarya.Value > 0 ? _batarya.Value : null;
                bs.Katlanir = _katlanir.Checked;
                break;
        }

        Uygulama.Katalog.Kaydet(model);
        return true;
    }
}
