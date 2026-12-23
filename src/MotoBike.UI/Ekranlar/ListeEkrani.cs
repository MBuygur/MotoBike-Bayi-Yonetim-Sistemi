using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace MotoBike.UI.Ekranlar;

/// <summary>
/// DevExpress GridControl içeren tüm liste ekranlarının generic atası.
/// Alt sınıflar veriyi, kolonları ve kayıt işlemlerini kendileri belirler.
/// </summary>
public abstract class ListeEkrani<TSatir> : XtraUserControl, IVeriEkrani where TSatir : class
{
    protected readonly GridControl Grid;
    protected readonly GridView View;
    private bool _kolonlarHazir;

    protected ListeEkrani()
    {
        Grid = new GridControl { Dock = DockStyle.Fill };
        View = new GridView(Grid);
        Grid.MainView = View;

        View.OptionsBehavior.Editable = false;
        View.OptionsFind.AlwaysVisible = true;
        View.OptionsFind.ShowFindButton = false;
        View.OptionsFind.FindNullPrompt = "Listede aramak için yazın...";
        View.OptionsView.ShowGroupPanel = true;
        View.OptionsView.ShowIndicator = false;
        View.OptionsSelection.EnableAppearanceFocusedCell = false;
        View.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        View.DoubleClick += (_, _) => { if (KayitIslemleriVar) Duzenle(); };
        View.RowStyle += (_, e) =>
        {
            if (e.RowHandle >= 0 && View.GetRow(e.RowHandle) is TSatir satir && VurgulanacakMi(satir))
            {
                e.Appearance.BackColor = Color.FromArgb(255, 228, 225);
                e.Appearance.ForeColor = Color.FromArgb(160, 20, 20);
                e.HighPriority = true;
            }
        };

        Controls.Add(Grid);
    }

    public abstract string Baslik { get; }
    public virtual bool KayitIslemleriVar => true;

    protected abstract List<TSatir> VeriGetir();
    protected abstract int SatirId(TSatir satir);
    protected virtual void KolonlariDuzenle() { }
    protected virtual bool VurgulanacakMi(TSatir satir) => false;

    protected TSatir? Secili => View.GetFocusedRow() as TSatir;
    public int? SeciliId => Secili is null ? null : SatirId(Secili);

    public void Yenile()
    {
        var odak = View.FocusedRowHandle;
        Grid.DataSource = VeriGetir();
        if (!_kolonlarHazir)
        {
            View.PopulateColumns();
            KolonlariDuzenle();
            View.BestFitColumns();
            _kolonlarHazir = true;
        }
        if (odak >= 0 && odak < View.RowCount) View.FocusedRowHandle = odak;
    }

    public virtual void Yeni() { }
    public virtual void Duzenle() { }
    public virtual void Sil() { }

    public void ExcelAktar()
    {
        using var dialog = new SaveFileDialog { Filter = "Excel dosyası (*.xlsx)|*.xlsx", FileName = $"{Baslik}.xlsx" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        Grid.ExportToXlsx(dialog.FileName);
        Mesaj.Bilgi($"Liste dışa aktarıldı:\n{dialog.FileName}");
    }

    /// <summary>Seçili kaydı onay alıp siler, sonra listeyi yeniler.</summary>
    protected void SecileniSil(string tanim, Action<int> silme)
    {
        if (SeciliId is not int id) { Mesaj.Uyari("Önce listeden bir kayıt seçin."); return; }
        if (!Mesaj.Onay($"{tanim} silinsin mi?")) return;
        if (Mesaj.Dene(() => silme(id))) Yenile();
    }

    /// <summary>Kolon başlığını ve biçimini ayarlar.</summary>
    protected void Kolon(string alan, string baslik, string? para = null)
    {
        var kolon = View.Columns[alan];
        if (kolon is null) return;
        kolon.Caption = baslik;
        if (para is not null)
        {
            kolon.DisplayFormat.FormatType = FormatType.Numeric;
            kolon.DisplayFormat.FormatString = para;
        }
    }

    protected void Gizle(params string[] alanlar)
    {
        foreach (var alan in alanlar)
            if (View.Columns[alan] is { } kolon) kolon.Visible = false;
    }

    protected bool DialogAc(Form form)
    {
        using (form)
        {
            if (form.ShowDialog(FindForm()) != DialogResult.OK) return false;
        }
        Yenile();
        return true;
    }
}
