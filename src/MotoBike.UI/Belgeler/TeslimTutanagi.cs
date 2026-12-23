using MotoBike.Entities;

namespace MotoBike.UI.Belgeler;

/// <summary>Araç teslim tutanağı: evrakların teslim durumu ve araca özel garanti bilgisi.</summary>
public class TeslimTutanagi(Satis satis) : BelgeRaporu(satis)
{
    protected override string BelgeAdi => "Araç Teslim Tutanağı";

    protected override void IcerikEkle()
    {
        Bolum("Evraklar");
        foreach (var evrak in Satis.Evraklar.OrderBy(e => e.EvrakTipiId))
            Satir(evrak.TeslimAlindi ? "[X] Teslim edildi" : "[  ] Eksik", evrak.EvrakTipi.Ad);
        Bosluk();
        Bolum("Garanti");
        Yazi(Satis.Arac.Model.GarantiBilgisi(), 9);
        Bosluk();
        Yazi("Yukarıda bilgileri yazılı aracı eksiksiz ve çalışır durumda teslim aldım.", 9);
    }
}
