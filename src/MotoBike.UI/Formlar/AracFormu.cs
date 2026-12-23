using DevExpress.XtraEditors;
using MotoBike.Entities;

namespace MotoBike.UI.Formlar;

/// <summary>Stoğa araç ekleme/düzenleme. 2. el alışta da aynı alanlar kullanılır (AlisFormu bu sınıftan türer).</summary>
public class AracFormu : KayitFormu
{
    private readonly Arac _arac;
    private readonly List<AracModeli> _modeller = Uygulama.Katalog.Listele();
    protected readonly LookUpEdit ModelListesi;
    private readonly TextEdit _sasi, _motorNo, _renk;
    private readonly SpinEdit _yil, _km, _satis;
    private readonly ComboBoxEdit? _durum;

    public AracFormu(Arac? arac = null) : this(arac, arac is null ? "Stoğa Araç Ekle" : "Araç Düzenle", durumGoster: true) { }

    protected AracFormu(Arac? arac, string baslik, bool durumGoster) : base(baslik)
    {
        _arac = arac ?? new Arac();
        BaslangicAlanlari();
        ModelListesi = Alan("Model *", Liste(_modeller, nameof(AracModeli.TamAd), secili: arac?.ModelId));
        _sasi = Alan("Şasi no *", Metin(arac?.SasiNo));
        _motorNo = Alan("Motor no", Metin(arac?.MotorNo));
        _renk = Alan("Renk *", Metin(arac?.Renk));
        _yil = Alan("Model yılı", Sayi(arac?.ModelYili ?? DateTime.Today.Year, 1990, DateTime.Today.Year + 1));
        _km = Alan("Kilometre", Sayi(arac?.Km ?? 0, 0, 1_000_000));
        _satis = Alan("Satış fiyatı (TL) *", Sayi(arac?.SatisFiyati ?? 0, 0, 10_000_000, true));
        if (durumGoster)
            _durum = Alan("Durum", Secenekler(Enum.GetNames<AracDurumu>(), arac?.Durum.ToString()));

        // Model seçilince satış fiyatı katalog fiyatıyla doldurulur.
        ModelListesi.EditValueChanged += (_, _) =>
        {
            if (ModelListesi.EditValue is int id && _satis.Value == 0)
                _satis.Value = _modeller.First(m => m.Id == id).NakitFiyat;
        };
    }

    /// <summary>Alt sınıfların en üste alan eklemesi için.</summary>
    protected virtual void BaslangicAlanlari() { }

    /// <summary>Formdaki değerleri araç nesnesine aktarır (doğrulama property'lerde yapılır).</summary>
    protected Arac AracBilgisi()
    {
        _arac.ModelId = SeciliId(ModelListesi, "Model");
        _arac.SasiNo = _sasi.Text;
        _arac.MotorNo = BosIseNull(_motorNo);
        _arac.Renk = _renk.Text;
        _arac.ModelYili = (int)_yil.Value;
        _arac.Km = (int)_km.Value;
        _arac.SatisFiyati = _satis.Value;
        if (_durum is not null) _arac.Durum = Enum.Parse<AracDurumu>(_durum.Text);
        return _arac;
    }

    protected override bool Kaydet()
    {
        Uygulama.Araclar.Kaydet(AracBilgisi());
        return true;
    }
}
