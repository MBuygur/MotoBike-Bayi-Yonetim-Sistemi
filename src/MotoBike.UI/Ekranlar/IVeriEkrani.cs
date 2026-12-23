namespace MotoBike.UI.Ekranlar;

/// <summary>Ana formun ribbon düğmelerinin, hangi ekran açık olursa olsun çağırdığı ortak işlemler.</summary>
public interface IVeriEkrani
{
    string Baslik { get; }
    bool KayitIslemleriVar { get; }
    int? SeciliId { get; }

    void Yenile();
    void Yeni();
    void Duzenle();
    void Sil();
    void ExcelAktar();
}
