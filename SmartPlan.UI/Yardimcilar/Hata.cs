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
        catch (Exception ex)
        {
            Goster(sahip, ex);
            return false;
        }
    }

    /// <summary>
    /// <see cref="Yakala"/> metodunun beklenebilir (async) işlemler için sürümü.
    /// </summary>
    public static async Task<bool> YakalaAsync(IWin32Window? sahip, Func<Task> islem)
    {
        try
        {
            await islem();
            return true;
        }
        catch (Exception ex)
        {
            Goster(sahip, ex);
            return false;
        }
    }

    private static void Goster(IWin32Window? sahip, Exception ex)
    {
        if (ex is IsKuraliException)
            XtraMessageBox.Show(sahip, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            XtraMessageBox.Show(sahip, "Beklenmeyen bir hata oluştu:\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
