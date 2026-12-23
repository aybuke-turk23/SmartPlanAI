namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// Kullanıcı tercihleri: %LOCALAPPDATA%\SmartPlan\ayarlar.txt içinde "anahtar=true|false" satırları.
/// Dosya okunamaz ya da yazılamazsa varsayılan değer kullanılır; tercih kaybı uygulamayı durdurmaz.
/// </summary>
public static class Tercihler
{
    private static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartPlan", "ayarlar.txt");

    public static bool Oku(string anahtar, bool varsayilan)
    {
        var deger = OkuTum().GetValueOrDefault(anahtar);
        return deger is null ? varsayilan : deger == "true";
    }

    public static void Yaz(string anahtar, bool deger)
    {
        var tum = OkuTum();
        tum[anahtar] = deger ? "true" : "false";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
            File.WriteAllLines(Dosya, tum.Select(p => $"{p.Key}={p.Value}"));
        }
        catch (Exception)
        {
            // Yazılamayan tercih bir sonraki açılışta varsayılana döner.
        }
    }

    private static Dictionary<string, string> OkuTum()
    {
        var sozluk = new Dictionary<string, string>();

        try
        {
            if (!File.Exists(Dosya))
                return sozluk;

            foreach (var satir in File.ReadAllLines(Dosya))
            {
                var esittir = satir.IndexOf('=');
                if (esittir > 0)
                    sozluk[satir[..esittir].Trim()] = satir[(esittir + 1)..].Trim();
            }
        }
        catch (Exception)
        {
            // Okunamayan dosya boş tercih gibi davranır.
        }

        return sozluk;
    }
}
