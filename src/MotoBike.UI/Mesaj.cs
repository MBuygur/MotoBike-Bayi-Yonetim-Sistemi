using DevExpress.XtraEditors;
using MotoBike.AI;
using MotoBike.Business;

namespace MotoBike.UI;

/// <summary>Kullanıcıya gösterilen mesajlar ve ortak hata yakalama.</summary>
internal static class Mesaj
{
    public static void Bilgi(string metin) =>
        XtraMessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string metin) =>
        XtraMessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Onay(string metin) =>
        XtraMessageBox.Show(metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>İşlemi çalıştırır; beklenen hataları uyarı, beklenmeyenleri hata olarak gösterir.</summary>
    public static bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception ex) when (Beklenen(ex))
        {
            Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    public static bool Beklenen(Exception ex) =>
        ex is ArgumentException or IsKuraliException or YapayZekaException or InvalidOperationException;
}
