using MotoBike.Entities;
using MotoBike.UI.Formlar;

namespace MotoBike.UI.Ekranlar;

public class MusterilerEkrani : ListeEkrani<Musteri>
{
    public override string Baslik => "Müşteriler";

    protected override List<Musteri> VeriGetir() => Uygulama.Musteriler.Listele();
    protected override int SatirId(Musteri satir) => satir.Id;

    protected override void KolonlariDuzenle()
    {
        Gizle("Id", "Satislar", "Alislar");
        Kolon("AdSoyad", "Ad Soyad");
        Kolon("TcKimlikNo", "TC Kimlik No");
        Kolon("Email", "E-posta");
    }

    public override void Yeni() => DialogAc(new MusteriFormu());

    public override void Duzenle()
    {
        if (SeciliId is int id && Uygulama.Musteriler.Getir(id) is { } musteri) DialogAc(new MusteriFormu(musteri));
    }

    public override void Sil() => SecileniSil("Seçili müşteri", Uygulama.Musteriler.Sil);
}
