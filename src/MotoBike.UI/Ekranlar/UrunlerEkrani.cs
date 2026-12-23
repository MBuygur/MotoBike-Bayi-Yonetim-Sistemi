using MotoBike.Business;
using MotoBike.UI.Formlar;

namespace MotoBike.UI.Ekranlar;

/// <summary>Aksesuar ve yedek parça stoğu; kritik stoktakiler kırmızı.</summary>
public class UrunlerEkrani : ListeEkrani<UrunSatiri>
{
    public override string Baslik => "Aksesuar ve Parçalar";

    protected override List<UrunSatiri> VeriGetir() => Uygulama.Urunler.Satirlar();
    protected override int SatirId(UrunSatiri satir) => satir.Id;
    protected override bool VurgulanacakMi(UrunSatiri satir) => satir.Kritik;

    protected override void KolonlariDuzenle()
    {
        Gizle("Id", "Kritik");
        Kolon("StokKodu", "Stok Kodu");
        Kolon("Ad", "Ürün");
        Kolon("StokAdedi", "Stok Adedi");
        Kolon("KritikStok", "Kritik Seviye");
        Kolon("SatisFiyati", "Satış Fiyatı (TL)", "N0");
    }

    public override void Yeni() => DialogAc(new UrunFormu());

    public override void Duzenle()
    {
        if (SeciliId is int id && Uygulama.Urunler.Getir(id) is { } urun) DialogAc(new UrunFormu(urun));
    }

    public override void Sil() => SecileniSil("Seçili ürün ve stok hareketleri", Uygulama.Urunler.Sil);

    public void StokHareketi() => DialogAc(new StokHareketFormu(SeciliId));
}
