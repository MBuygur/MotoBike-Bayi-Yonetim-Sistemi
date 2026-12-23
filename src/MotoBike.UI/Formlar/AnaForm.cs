using System.IO;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using MotoBike.UI.Belgeler;
using MotoBike.UI.Ekranlar;

namespace MotoBike.UI.Formlar;

/// <summary>Ana pencere: DevExpress Ribbon menü, solda AccordionControl gezinme menüsü, ortada aktif ekran.</summary>
public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon = new();
    private readonly AccordionControl _menu = new() { Dock = DockStyle.Left, Width = 230 };
    private readonly PanelControl _icerik = new() { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
    private readonly BarStaticItem _durum = new();
    private readonly Dictionary<string, Func<IVeriEkrani>> _ekranTanimlari;
    private readonly Dictionary<string, IVeriEkrani> _acikEkranlar = [];
    private readonly string[] _args;
    private BarButtonItem _duzenle = null!, _sil = null!;
    private IVeriEkrani? _aktif;

    public AnaForm(string[] args)
    {
        _args = args;
        Text = "MotoBike Bayi Yönetim Sistemi";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 700);

        _ekranTanimlari = new()
        {
            ["Özet"] = () => new OzetEkrani(),
            ["Modeller ve Stok"] = () => new ModellerEkrani(),
            ["Araçlar"] = () => new AraclarEkrani(),
            ["Müşteriler"] = () => new MusterilerEkrani(),
            ["Satışlar"] = () => new SatislarEkrani(),
            ["2. El Alışlar"] = () => new AlislarEkrani(),
            ["Aksesuar ve Parçalar"] = () => new UrunlerEkrani(),
            ["Stok Hareketleri"] = () => new HareketlerEkrani(),
        };

        RibbonOlustur();
        MenuOlustur();

        var durumCubugu = new RibbonStatusBar { Ribbon = _ribbon };
        durumCubugu.ItemLinks.Add(_durum);
        var ai = new BarStaticItem { Caption = "Yapay zeka: " + Uygulama.Asistan.SaglayiciAdi, Alignment = BarItemLinkAlignment.Right };
        _ribbon.Items.Add(ai);
        durumCubugu.ItemLinks.Add(ai);

        Controls.Add(_icerik);
        Controls.Add(_menu);
        Controls.Add(durumCubugu);
        Controls.Add(_ribbon);
        Ribbon = _ribbon;
        StatusBar = durumCubugu;

        EkranAc("Özet");
    }

    private void RibbonOlustur()
    {
        _ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;

        var anaSayfa = new RibbonPage("Ana Sayfa");
        var kayit = Grup(anaSayfa, "Kayıt");
        Dugme(kayit, "Yeni", "Add", () => Aktif(e => e.Yeni()));
        _duzenle = Dugme(kayit, "Düzenle", "Edit", () => Aktif(e => e.Duzenle()));
        _sil = Dugme(kayit, "Sil", "Delete", () => Aktif(e => e.Sil()));
        Dugme(kayit, "Yenile", "Refresh", () => Aktif(e => e.Yenile()));

        var islem = Grup(anaSayfa, "İşlemler");
        Dugme(islem, "Satış Yap", "Currency", SatisYap);
        Dugme(islem, "2. El Alış", "Undo", () => DialogAc(new AlisFormu(), "2. El Alışlar"));
        Dugme(islem, "Stok Hareketi", "InsertRows", StokHareketi);

        var belge = Grup(anaSayfa, "Belgeler");
        Dugme(belge, "Satış Belgesi", "Print", () => BelgeGoster(s => new SatisBelgesi(s)));
        Dugme(belge, "Teslim Tutanağı", "Report", () => BelgeGoster(s => new TeslimTutanagi(s)));
        Dugme(belge, "Excel'e Aktar", "ExportToXLSX", () => Aktif(e => e.ExcelAktar()));

        var yz = Grup(anaSayfa, "Yapay Zeka");
        Dugme(yz, "İlan Metni", "Lightbulb", IlanMetni);
        Dugme(yz, "Model Önerisi", "Find", () => AsistanAc(AsistanFormu.Mod.ModelOnerisi));
        Dugme(yz, "Stok Asistanı", "Chart", () => AsistanAc(AsistanFormu.Mod.StokAnalizi));

        _ribbon.Pages.Add(anaSayfa);
    }

    private static RibbonPageGroup Grup(RibbonPage sayfa, string baslik)
    {
        var grup = new RibbonPageGroup(baslik) { ShowCaptionButton = false };
        sayfa.Groups.Add(grup);
        return grup;
    }

    private BarButtonItem Dugme(RibbonPageGroup grup, string baslik, string ikon, Action islem)
    {
        var dugme = new BarButtonItem(_ribbon.Manager, baslik) { RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.ImageUri.Uri = ikon;
        dugme.ItemClick += (_, _) => islem();
        grup.ItemLinks.Add(dugme);
        return dugme;
    }

    private void MenuOlustur()
    {
        void Grup(string baslik, params string[] ekranlar)
        {
            var grup = new AccordionControlElement(ElementStyle.Group) { Text = baslik, Expanded = true };
            foreach (var ad in ekranlar)
            {
                var oge = new AccordionControlElement(ElementStyle.Item) { Text = ad };
                oge.Click += (_, _) => EkranAc(ad);
                grup.Elements.Add(oge);
            }
            _menu.Elements.Add(grup);
        }

        Grup("Genel", "Özet");
        Grup("Katalog ve Stok", "Modeller ve Stok", "Araçlar");
        Grup("İşlemler", "Müşteriler", "Satışlar", "2. El Alışlar");
        Grup("Aksesuar", "Aksesuar ve Parçalar", "Stok Hareketleri");
    }

    /// <summary>Ekranı (ilk açılışta oluşturup) içerik alanında gösterir.</summary>
    private void EkranAc(string ad)
    {
        Mesaj.Dene(() =>
        {
            if (!_acikEkranlar.TryGetValue(ad, out var ekran))
            {
                ekran = _ekranTanimlari[ad]();
                ((Control)ekran).Dock = DockStyle.Fill;
                _acikEkranlar[ad] = ekran;
            }

            _icerik.Controls.Clear();
            _icerik.Controls.Add((Control)ekran);
            ekran.Yenile();
            _aktif = ekran;
            _duzenle.Enabled = _sil.Enabled = ekran.KayitIslemleriVar;
            _durum.Caption = ekran.Baslik;
        });
    }

    private void Aktif(Action<IVeriEkrani> islem)
    {
        if (_aktif is not null) Mesaj.Dene(() => islem(_aktif));
    }

    private void DialogAc(Form form, string sonrakiEkran)
    {
        using (form)
            if (form.ShowDialog(this) != DialogResult.OK) return;
        _acikEkranlar.Values.OfType<OzetEkrani>().FirstOrDefault()?.Yenile();
        EkranAc(sonrakiEkran);
    }

    private void SatisYap()
    {
        int? aracId = _aktif is AraclarEkrani a ? a.SeciliId : null;
        DialogAc(new SatisFormu(aracId), "Satışlar");
    }

    private void StokHareketi()
    {
        int? urunId = _aktif is UrunlerEkrani u ? u.SeciliId : null;
        DialogAc(new StokHareketFormu(urunId), "Aksesuar ve Parçalar");
    }

    private void BelgeGoster(Func<MotoBike.Entities.Satis, BelgeRaporu> belge)
    {
        if (_aktif is not SatislarEkrani { SeciliId: int satisId })
        {
            Mesaj.Uyari("Belge için önce Satışlar ekranından bir satış seçin.");
            EkranAc("Satışlar");
            return;
        }
        Mesaj.Dene(() =>
        {
            using var rapor = belge(Uygulama.Satislar.Getir(satisId)).Olustur();
            new ReportPrintTool(rapor).ShowPreviewDialog();
        });
    }

    private void IlanMetni()
    {
        if (_aktif is not AraclarEkrani { SeciliId: int aracId })
        {
            Mesaj.Uyari("İlan metni için önce Araçlar ekranından bir araç seçin.");
            EkranAc("Araçlar");
            return;
        }
        AsistanAc(AsistanFormu.Mod.IlanMetni, aracId);
    }

    private void AsistanAc(AsistanFormu.Mod mod, int? aracId = null)
    {
        using var form = new AsistanFormu(mod, aracId);
        form.ShowDialog(this);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        var i = Array.IndexOf(_args, "--ekran-goruntusu");
        if (i >= 0 && i + 1 < _args.Length) await EkranGoruntuleriAl(_args[i + 1]);
    }

    /// <summary>README için tüm ekranların görüntüsünü alıp uygulamayı kapatır.</summary>
    private async Task EkranGoruntuleriAl(string klasor)
    {
        Directory.CreateDirectory(klasor);
        WindowState = FormWindowState.Normal;
        Bounds = new Rectangle(0, 0, 1400, 820);
        var sira = 1;
        foreach (var ad in _ekranTanimlari.Keys)
        {
            EkranAc(ad);
            await Task.Delay(1200);
            Kaydet(this, Path.Combine(klasor, $"{sira++:00}-{DosyaAdi(ad)}.png"));
        }

        // Pencereler: satış formu (evrak listesi araç tipine göre) ve model formu.
        foreach (var (form, ad) in new (Form, string)[] { (new SatisFormu(1), "satis-formu"), (new ModelFormu(), "model-formu") })
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(200, 120);
            form.Show(this);
            await Task.Delay(1200);
            Kaydet(form, Path.Combine(klasor, $"{sira++:00}-{ad}.png"));
            form.Close();
        }
        Close();
    }

    internal static void Kaydet(Form form, string yol)
    {
        using var bmp = new Bitmap(form.Width, form.Height);
        using (var g = Graphics.FromImage(bmp))
            g.CopyFromScreen(form.Location, Point.Empty, form.Size);
        bmp.Save(yol, System.Drawing.Imaging.ImageFormat.Png);
    }

    private static string DosyaAdi(string ad) => ad.ToLowerInvariant()
        .Replace(' ', '-').Replace('.', '-').Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
        .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u").Replace("--", "-");
}
