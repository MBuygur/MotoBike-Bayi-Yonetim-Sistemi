using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using System.Globalization;

namespace MotoBike.UI.Ekranlar;

/// <summary>Ana sayfa: özet kartlar, tipe göre stok grafiği (ChartControl) ve kritik stok listesi.</summary>
public class OzetEkrani : XtraUserControl, IVeriEkrani
{
    private readonly TableLayoutPanel _kartlar = new() { Dock = DockStyle.Top, Height = 96, ColumnCount = 4, Padding = new Padding(8) };
    private readonly ChartControl _grafik = new() { Dock = DockStyle.Fill };
    private readonly ModellerEkrani _kritikListe = new(ozetGorunumu: true) { Dock = DockStyle.Fill };
    private readonly List<(LabelControl Deger, LabelControl Aciklama)> _kartEtiketleri = [];

    public OzetEkrani()
    {
        for (int i = 0; i < 4; i++)
        {
            _kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var kart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(6) };
            var deger = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = 44, Padding = new Padding(10, 6, 0, 0) };
            deger.Appearance.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            var aciklama = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = 22, Padding = new Padding(10, 0, 0, 0) };
            kart.Controls.Add(aciklama);
            kart.Controls.Add(deger);
            _kartlar.Controls.Add(kart, i, 0);
            _kartEtiketleri.Add((deger, aciklama));
        }

        var grafikGrubu = new GroupControl { Dock = DockStyle.Fill, Text = "Araç tipine göre stok" };
        grafikGrubu.Controls.Add(_grafik);
        var listeGrubu = new GroupControl { Dock = DockStyle.Fill, Text = "Model stokları (kırmızı: kritik seviyede)" };
        listeGrubu.Controls.Add(_kritikListe);

        var bolme = new SplitContainerControl { Dock = DockStyle.Fill, SplitterPosition = 460 };
        bolme.Panel1.Controls.Add(grafikGrubu);
        bolme.Panel2.Controls.Add(listeGrubu);

        Controls.Add(bolme);
        Controls.Add(_kartlar);
    }

    public string Baslik => "Özet";
    public bool KayitIslemleriVar => false;
    public int? SeciliId => null;

    public void Yenile()
    {
        var ozet = Uygulama.Ozet.Ozet();
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        Kart(0, ozet.StoktakiArac.ToString(), "Stoktaki araç", Color.FromArgb(43, 87, 151));
        Kart(1, ozet.KritikModel.ToString(), "Kritik stoktaki model", Color.FromArgb(192, 57, 43));
        Kart(2, ozet.KritikUrun.ToString(), "Kritik aksesuar / parça", Color.FromArgb(192, 57, 43));
        Kart(3, ozet.BuAySatisTutari.ToString("N0", tr) + " ₺", $"Bu ay {ozet.BuAySatisAdedi} satış · {ozet.EksikEvrakliSatis} eksik evraklı", Color.FromArgb(30, 132, 73));

        _grafik.Series.Clear();
        var seri = new Series("Stok", ViewType.Doughnut);
        foreach (var (tip, adet) in Uygulama.Ozet.TipeGoreStok())
            seri.Points.Add(new SeriesPoint(tip, adet));
        seri.Label.TextPattern = "{A}: {V}";
        _grafik.Series.Add(seri);
        _grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;

        _kritikListe.Yenile();
    }

    private void Kart(int i, string deger, string aciklama, Color renk)
    {
        _kartEtiketleri[i].Deger.Text = deger;
        _kartEtiketleri[i].Deger.Appearance.ForeColor = renk;
        _kartEtiketleri[i].Aciklama.Text = aciklama;
    }

    public void Yeni() { }
    public void Duzenle() { }
    public void Sil() { }
    public void ExcelAktar() => _kritikListe.ExcelAktar();
}
