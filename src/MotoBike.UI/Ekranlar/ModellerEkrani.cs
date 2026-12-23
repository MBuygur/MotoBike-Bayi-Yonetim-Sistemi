using MotoBike.Business;
using MotoBike.UI.Formlar;

namespace MotoBike.UI.Ekranlar;

/// <summary>Model kataloğu ve model bazlı stok; kritik stoktaki modeller kırmızı gösterilir.</summary>
public class ModellerEkrani(bool ozetGorunumu = false) : ListeEkrani<ModelStokSatiri>
{
    public override string Baslik => "Modeller ve Stok";
    public override bool KayitIslemleriVar => !ozetGorunumu;

    protected override List<ModelStokSatiri> VeriGetir() => Uygulama.Katalog.StokListesi();
    protected override int SatirId(ModelStokSatiri satir) => satir.Id;
    protected override bool VurgulanacakMi(ModelStokSatiri satir) => satir.Kritik;

    protected override void KolonlariDuzenle()
    {
        Gizle("Id", "Kritik");
        Kolon("Tip", "Araç Tipi");
        Kolon("Ozellik", "Özellikler");
        Kolon("NakitFiyat", "Nakit (TL)", "N0");
        Kolon("TaksitliFiyat", "Taksitli (TL)", "N0");
        Kolon("Stok", "Stokta");
        Kolon("KritikStok", "Kritik Seviye");
        Kolon("Garanti", "Garanti");
        if (View.Columns["Durum"] is { } durum) durum.VisibleIndex = 6;
        if (ozetGorunumu) Gizle("Ozellik", "TaksitliFiyat", "Garanti", "KritikStok");
    }

    public override void Yeni() => DialogAc(new ModelFormu());

    public override void Duzenle()
    {
        if (SeciliId is int id && Uygulama.Katalog.Getir(id) is { } model) DialogAc(new ModelFormu(model));
    }

    public override void Sil() => SecileniSil("Seçili model", Uygulama.Katalog.Sil);
}
