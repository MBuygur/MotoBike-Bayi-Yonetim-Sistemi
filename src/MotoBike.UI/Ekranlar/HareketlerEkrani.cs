using MotoBike.Business;
using MotoBike.UI.Formlar;

namespace MotoBike.UI.Ekranlar;

public class HareketlerEkrani : ListeEkrani<HareketSatiri>
{
    public override string Baslik => "Stok Hareketleri";
    public override bool KayitIslemleriVar => false;

    protected override List<HareketSatiri> VeriGetir() => Uygulama.Urunler.Hareketler();
    protected override int SatirId(HareketSatiri satir) => satir.Id;

    protected override void KolonlariDuzenle()
    {
        Gizle("Id");
        Kolon("StokKodu", "Stok Kodu");
        Kolon("Aciklama", "Açıklama");
        if (View.Columns["Tarih"] is { } tarih) tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
    }

    public override void Yeni() => DialogAc(new StokHareketFormu());
}
