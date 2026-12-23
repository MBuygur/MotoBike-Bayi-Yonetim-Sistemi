using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

namespace MotoBike.UI.Formlar;

/// <summary>
/// Ekleme/düzenleme pencerelerinin ortak atası. Alanlar DevExpress LayoutControl ile dizilir;
/// alt sınıflar yalnızca alanları ekler ve Kaydet() metodunu yazar.
/// </summary>
public abstract class KayitFormu : XtraForm
{
    private const int SatirYuksekligi = 30;
    private readonly LayoutControl _yerlesim;
    private readonly Dictionary<Control, LayoutControlItem> _ogeler = [];
    private readonly int _genislik;

    protected KayitFormu(string baslik, int genislik = 480)
    {
        Text = baslik;
        _genislik = genislik;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;

        _yerlesim = new LayoutControl { Dock = DockStyle.Fill };
        Controls.Add(_yerlesim);
    }

    protected T Alan<T>(string etiket, T kontrol) where T : Control
    {
        var istenenYukseklik = kontrol.Height; // AddItem kontrolü yeniden boyutlandırdığı için önce okunur
        var oge = _yerlesim.Root.AddItem(etiket, kontrol);
        if (kontrol is MemoEdit)
        {
            // Çok satırlı alanın yüksekliğini sabitle (LayoutControl aksi halde tek satıra sıkıştırır).
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, istenenYukseklik);
            oge.MaxSize = new Size(0, istenenYukseklik);
        }
        _ogeler[kontrol] = oge;
        return kontrol;
    }

    protected void Goster(Control kontrol, bool gorunur) =>
        _ogeler[kontrol].Visibility = gorunur ? LayoutVisibility.Always : LayoutVisibility.Never;

    protected override void OnLoad(EventArgs e)
    {
        var kaydet = new SimpleButton { Text = "Kaydet" };
        var iptal = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel };
        kaydet.Click += (_, _) => Mesaj.Dene(() => { if (Kaydet()) DialogResult = DialogResult.OK; });

        var kaydetOge = _yerlesim.Root.AddItem("", kaydet);
        kaydetOge.TextVisible = false;
        _yerlesim.Root.AddItem("", iptal, kaydetOge, InsertType.Right).TextVisible = false;

        AcceptButton = kaydet;
        CancelButton = iptal;
        BoyutuAyarla();
        base.OnLoad(e);
    }

    protected void BoyutuAyarla()
    {
        // Yükseklik: LayoutControl'ün görünür öğeler için hesapladığı en küçük yükseklik.
        var yukseklik = Math.Max(_yerlesim.Root.MinSize.Height, 4 * SatirYuksekligi) + 16;
        ClientSize = new Size(_genislik, yukseklik);
    }

    /// <summary>Girilen değerleri nesneye aktarıp kaydeder. Başarılıysa true döner.</summary>
    protected abstract bool Kaydet();

    // --- Editör oluşturma yardımcıları ---

    protected static TextEdit Metin(string? deger = null) => new() { Text = deger };

    protected static MemoEdit CokSatir(string? deger = null) => new() { Text = deger, Height = 60 };

    protected static SpinEdit Sayi(decimal deger, decimal min, decimal max, bool ondalik = false)
    {
        var spin = new SpinEdit { Value = deger };
        spin.Properties.MinValue = min;
        spin.Properties.MaxValue = max;
        spin.Properties.IsFloatValue = ondalik;
        spin.Properties.Mask.EditMask = ondalik ? "n2" : "n0";
        return spin;
    }

    protected static CheckEdit Secim(string metin, bool deger = false) => new() { Text = metin, Checked = deger };

    protected static LookUpEdit Liste<T>(IEnumerable<T> veri, string gorunen, string deger = "Id", object? secili = null)
    {
        var liste = new LookUpEdit();
        liste.Properties.DataSource = veri.ToList();
        liste.Properties.DisplayMember = gorunen;
        liste.Properties.ValueMember = deger;
        liste.Properties.NullText = "Seçiniz...";
        liste.Properties.ShowHeader = false;
        liste.Properties.Columns.Add(new LookUpColumnInfo(gorunen));
        liste.Properties.SearchMode = SearchMode.AutoFilter;
        liste.EditValue = secili;
        return liste;
    }

    protected static ComboBoxEdit Secenekler(IEnumerable<string> secenekler, string? secili = null)
    {
        var combo = new ComboBoxEdit();
        combo.Properties.Items.AddRange(secenekler.ToArray());
        combo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        combo.EditValue = secili ?? combo.Properties.Items[0];
        return combo;
    }

    protected static int SeciliId(LookUpEdit liste, string alanAdi) =>
        liste.EditValue is int id ? id : throw new ArgumentException($"{alanAdi} seçin.");

    protected static string? BosIseNull(BaseEdit edit) =>
        string.IsNullOrWhiteSpace(edit.Text) ? null : edit.Text.Trim();
}
