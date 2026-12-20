using DevExpress.XtraEditors;
using SmartPlan.Business;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Gorunum.Uygula();
        TurkceMetinler.Etkinlestir();

        try
        {
            SmartPlanServisleri.VeritabaniniHazirla();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(
                "Veritabanına bağlanılamadı. SQL Server LocalDB'nin kurulu olduğundan emin olun.\n\n" + ex.Message,
                "SmartPlan AI", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm());
    }
}
