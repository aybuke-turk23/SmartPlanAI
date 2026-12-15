namespace SmartPlan.DataAccess;

/// <summary>
/// Veritabanı bağlantı ayarları.
/// </summary>
public static class VeritabaniAyarlari
{
    /// <summary>
    /// Yerel SQL Server LocalDB bağlantısı. Windows kimlik doğrulaması kullanır, parola içermez.
    /// </summary>
    public const string BaglantiCumlesi =
        @"Server=(localdb)\MSSQLLocalDB;Database=SmartPlanDb;Trusted_Connection=True;TrustServerCertificate=True";
}
