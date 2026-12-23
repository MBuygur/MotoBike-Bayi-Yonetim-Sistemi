using MotoBike.Business;
using MotoBike.UI.Formlar;

namespace MotoBike.UI.Ekranlar;

/// <summary>Bayideki fiziksel araçlar (şasi numarasıyla).</summary>
public class AraclarEkrani : ListeEkrani<AracSatiri>
{
    public override string Baslik => "Araçlar";

    protected override List<AracSatiri> VeriGetir() => Uygulama.Araclar.Satirlar();
    protected override int SatirId(AracSatiri satir) => satir.Id;

    protected override void KolonlariDuzenle()
    {
        Gizle("Id", "Gorunen");
        Kolon("Tip", "Araç Tipi");
        Kolon("SasiNo", "Şasi No");
        Kolon("ModelYili", "Model Yılı");
        Kolon("SatisFiyati", "Satış Fiyatı (TL)", "N0");
        Kolon("IkinciEl", "2. El");
        if (View.Columns["Marka"] is { } marka) marka.GroupIndex = 0;
        View.ExpandAllGroups();
    }

    public override void Yeni() => DialogAc(new AracFormu());

    public override void Duzenle()
    {
        if (SeciliId is int id && Uygulama.Araclar.Getir(id) is { } arac) DialogAc(new AracFormu(arac));
    }

    public override void Sil() => SecileniSil("Seçili araç", Uygulama.Araclar.Sil);
}
