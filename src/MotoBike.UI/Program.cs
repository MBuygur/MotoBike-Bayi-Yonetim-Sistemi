using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Microsoft.Extensions.Configuration;
using MotoBike.UI.Formlar;

namespace MotoBike.UI;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        try
        {
            var ayarlar = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddEnvironmentVariables("MOTOBIKE_")
                .Build();

            Uygulama.Baslat(ayarlar);
            Uygulama.VeritabaniHazirla();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                "Uygulama başlatılamadı.\n\n" + ex.Message +
                "\n\nappsettings.json dosyasını ve SQL Server'ın çalıştığını kontrol edin.",
                "MotoBike", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm(args));
    }
}
