using DevExpress.XtraEditors;

namespace MotoBike.UI.Formlar;

/// <summary>Yapay zeka asistanı penceresi: ilan metni, müşteriye model önerisi ve stok analizi.</summary>
public class AsistanFormu : XtraForm
{
    public enum Mod { IlanMetni, ModelOnerisi, StokAnalizi }

    private readonly Mod _mod;
    private readonly int? _aracId;
    private readonly MemoEdit _soru = new() { Dock = DockStyle.Top, Height = 70 };
    private readonly MemoEdit _yanit = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _calistir = new() { Text = "Yapay zekaya sor", Dock = DockStyle.Right, Width = 160 };
    private readonly SimpleButton _kopyala = new() { Text = "Kopyala", Dock = DockStyle.Right, Width = 100 };
    private readonly LabelControl _durum = new() { Dock = DockStyle.Fill, Padding = new Padding(4, 8, 0, 0) };

    public AsistanFormu(Mod mod, int? aracId = null)
    {
        _mod = mod;
        _aracId = aracId;
        Text = mod switch
        {
            Mod.IlanMetni => "Yapay Zeka – İlan Metni Oluştur",
            Mod.ModelOnerisi => "Yapay Zeka – Müşteriye Model Önerisi",
            _ => "Yapay Zeka – Stok Asistanı"
        };
        Size = new Size(720, 540);
        StartPosition = FormStartPosition.CenterParent;

        _yanit.Properties.ReadOnly = true;
        _yanit.Properties.ScrollBars = ScrollBars.Vertical;
        _yanit.Font = new Font("Segoe UI", 10);
        _soru.Properties.NullValuePrompt = "Müşterinin ihtiyacı, ör: Ehliyetim yok, şehir içinde işe gideceğim, bütçem 60 bin TL.";

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 40 };
        alt.Controls.Add(_durum);
        alt.Controls.Add(_kopyala);
        alt.Controls.Add(_calistir);

        Controls.Add(_yanit);
        if (mod == Mod.ModelOnerisi) Controls.Add(_soru);
        Controls.Add(alt);

        _durum.Text = "Sağlayıcı: " + Uygulama.Asistan.SaglayiciAdi;
        _calistir.Click += async (_, _) => await CalistirAsync();
        _kopyala.Click += (_, _) => { if (_yanit.Text.Length > 0) Clipboard.SetText(_yanit.Text); };
        if (mod != Mod.ModelOnerisi) Shown += async (_, _) => await CalistirAsync();
    }

    private async Task CalistirAsync()
    {
        _calistir.Enabled = false;
        UseWaitCursor = true;
        _yanit.Text = "Yanıt hazırlanıyor...";
        try
        {
            _yanit.Text = (_mod switch
            {
                Mod.IlanMetni => await Uygulama.Asistan.IlanMetniAsync(_aracId!.Value),
                Mod.ModelOnerisi => await Uygulama.Asistan.ModelOnerisiAsync(_soru.Text),
                _ => await Uygulama.Asistan.StokAnaliziAsync()
            }).Replace("\n", "\r\n").Replace("\r\r\n", "\r\n");
        }
        catch (Exception ex) when (Mesaj.Beklenen(ex))
        {
            _yanit.Text = "";
            Mesaj.Uyari(ex.Message);
        }
        finally
        {
            _calistir.Enabled = true;
            UseWaitCursor = false;
        }
    }
}
