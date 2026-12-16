using DevExpress.XtraEditors;
using SmartPlan.Business.Exceptions;

namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// İşlemleri çalıştırıp hataları kullanıcıya uygun bir mesajla gösterir.
/// </summary>
public static class Hata
{
    /// <summary>
    /// İşlemi çalıştırır. Başarılıysa true döner; hata olursa mesaj gösterip false döner.
    /// </summary>
    public static bool Yakala(IWin32Window? sahip, Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (IsKuraliException ex)
        {
            XtraMessageBox.Show(sahip, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(sahip, "Beklenmeyen bir hata oluştu:\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        return false;
    }
}
