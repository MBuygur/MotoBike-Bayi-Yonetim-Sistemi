using MotoBike.Entities;

namespace MotoBike.UI.Belgeler;

public class SatisBelgesi(Satis satis) : BelgeRaporu(satis)
{
    protected override string BelgeAdi => "Satış Belgesi";

    protected override void IcerikEkle()
    {
        Bolum("Ödeme");
        Satir("Satış Tutarı", Satis.Tutar.ToString("N2", Tr) + " TL");
        Satir("Ödeme Tipi", MotoBike.Business.SatisServisi.OdemeAdi(Satis.OdemeTipi));
        Satir("Not", Satis.Aciklama ?? "-");
        Bosluk();
        Bolum("Garanti");
        Yazi(Satis.Arac.Model.GarantiBilgisi(), 9);
    }
}
