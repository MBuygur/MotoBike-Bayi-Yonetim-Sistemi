using MotoBike.Business;
using MotoBike.UI.Formlar;

namespace MotoBike.UI.Ekranlar;

public class AlislarEkrani : ListeEkrani<AlisSatiri>
{
    public override string Baslik => "2. El Alışlar";
    public override bool KayitIslemleriVar => false;

    protected override List<AlisSatiri> VeriGetir() => Uygulama.Alislar.Satirlar();
    protected override int SatirId(AlisSatiri satir) => satir.Id;

    protected override void KolonlariDuzenle()
    {
        Gizle("Id");
        Kolon("Musteri", "Müşteri");
        Kolon("Arac", "Araç");
        Kolon("SasiNo", "Şasi No");
        Kolon("Tutar", "Alış Tutarı (TL)", "N0");
        Kolon("Aciklama", "Not");
        if (View.Columns["Tarih"] is { } tarih) tarih.DisplayFormat.FormatString = "dd.MM.yyyy";
    }

    public override void Yeni() => DialogAc(new AlisFormu());
}
