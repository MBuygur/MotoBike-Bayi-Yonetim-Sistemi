using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using MotoBike.Business;
using MotoBike.UI.Formlar;

namespace MotoBike.UI.Ekranlar;

/// <summary>Satış listesi; altta seçili satışın evrak kontrol listesi işaretlenebilir.</summary>
public class SatislarEkrani : ListeEkrani<SatisSatiri>
{
    private readonly CheckedListBoxControl _evraklar = new() { Dock = DockStyle.Fill, CheckOnClick = true };
    private readonly GroupControl _evrakGrubu = new() { Dock = DockStyle.Fill, Text = "Evrak kontrol listesi" };
    private bool _evrakYukleniyor;

    public SatislarEkrani()
    {
        var bolme = new SplitContainerControl { Dock = DockStyle.Fill, Horizontal = false, SplitterPosition = 330 };
        Controls.Remove(Grid);
        bolme.Panel1.Controls.Add(Grid);
        _evrakGrubu.Controls.Add(_evraklar);
        bolme.Panel2.Controls.Add(_evrakGrubu);
        Controls.Add(bolme);

        View.FocusedRowChanged += (_, _) => EvraklariYukle();
        _evraklar.ItemCheck += EvrakIsaretlendi;
    }

    public override string Baslik => "Satışlar";

    protected override List<SatisSatiri> VeriGetir() => Uygulama.Satislar.Satirlar();
    protected override int SatirId(SatisSatiri satir) => satir.Id;
    protected override bool VurgulanacakMi(SatisSatiri satir) => satir.EksikEvrak > 0;

    protected override void KolonlariDuzenle()
    {
        Kolon("Id", "Satış No");
        Kolon("Musteri", "Müşteri");
        Kolon("Arac", "Araç");
        Kolon("SasiNo", "Şasi No");
        Kolon("Tutar", "Tutar (TL)", "N0");
        Kolon("OdemeTipi", "Ödeme");
        Kolon("EksikEvrak", "Eksik Evrak");
        Kolon("Aciklama", "Not");
        if (View.Columns["Tarih"] is { } tarih) tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        EvraklariYukle();
    }

    private void EvraklariYukle()
    {
        _evrakYukleniyor = true;
        _evraklar.Items.Clear();
        if (Secili is { } satis)
        {
            _evrakGrubu.Text = $"Evrak kontrol listesi – Satış {satis.Id}: {satis.Arac} ({satis.Musteri})";
            foreach (var e in Uygulama.Satislar.Evraklar(satis.Id))
                _evraklar.Items.Add(new CheckedListBoxItem(e.EvrakTipiId, e.Evrak, e.TeslimAlindi ? CheckState.Checked : CheckState.Unchecked));
        }
        _evrakYukleniyor = false;
    }

    private void EvrakIsaretlendi(object? sender, DevExpress.XtraEditors.Controls.ItemCheckEventArgs e)
    {
        if (_evrakYukleniyor || SeciliId is not int satisId) return;
        var evrakTipiId = (int)_evraklar.Items[e.Index].Value;
        if (Mesaj.Dene(() => Uygulama.Satislar.EvrakDurumuDegistir(satisId, evrakTipiId, e.State == CheckState.Checked)))
            Yenile();
    }

    public override void Yeni() => DialogAc(new SatisFormu());

    public override void Duzenle() => EvraklariYukle();

    public override void Sil() => SecileniSil("Seçili satış iptal edilsin ve araç stoğa dönsün; satış", Uygulama.Satislar.Iptal);
}
