using DevExpress.LookAndFeel;
using DevExpress.Images;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Colors;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// Uygulamanın ortak görünümü: tema, yazı tipi, ikonlar, ızgara ve diyalog düzeni.
/// Renkler sabit değil temadan (skin) okunur; böylece açık ve koyu paletlerde de okunur kalır.
/// </summary>
public static class Gorunum
{
    /// <summary>
    /// Uygulama açılırken, ilk form oluşturulmadan önce bir kez çağrılır.
    /// </summary>
    public static void Uygula()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
        WindowsFormsSettings.DefaultMenuFont = new Font("Segoe UI", 9.75F);
        WindowsFormsSettings.ForceDirectXPaint();
        WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent;
        WindowsFormsSettings.AllowRoundedWindowCorners = DefaultBoolean.True;
        WindowsFormsSettings.UseDXDialogs = DefaultBoolean.True;
        WindowsFormsSettings.FindPanelBehavior = FindPanelBehavior.Filter;

        UygulaPalet(KayitliKaranlikMi());
    }

    /// <summary>
    /// Karanlık mod açık mı. Uygulama başladığında son seçim geri yüklenir.
    /// </summary>
    public static bool KaranlikMod { get; private set; }

    /// <summary>
    /// Kullanıcının seçtiği temayı (karanlık ya da açık) uygular ve bir sonraki açılış için kaydeder.
    /// </summary>
    public static void KaranlikModuDegistir(bool karanlik)
    {
        UygulaPalet(karanlik);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(AyarDosyasi)!);
            File.WriteAllText(AyarDosyasi, karanlik ? "karanlik" : "acik");
        }
        catch (Exception)
        {
            // Tercih kaydedilemezse tema yine değişmiş olur; bir sonraki açılışta varsayılana döner.
        }
    }

    /// <summary>
    /// WXI temasının koyu ("Darkness") ya da açık ("Default") paleti. Her iki palet de WXI temasına aittir.
    /// </summary>
    private static void UygulaPalet(bool karanlik)
    {
        KaranlikMod = karanlik;
        UserLookAndFeel.Default.SetSkinStyle(karanlik ? SkinSvgPalette.WXI.Darkness : SkinSvgPalette.WXI.Default);
    }

    private static readonly string AyarDosyasi = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartPlan", "tema.txt");

    private static bool KayitliKaranlikMi()
    {
        try
        {
            return File.Exists(AyarDosyasi) && File.ReadAllText(AyarDosyasi).Trim() == "karanlik";
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// DevExpress ikon galerisinden SVG ikon. Ad, galerideki yolun "svgimages/" sonrasıdır
    /// (ör. "icon builder/actions_add"). SVG ikonlar temanın renklerine uyum sağlar.
    /// </summary>
    public static SvgImage Ikon(string ad) =>
        ImageResourceCache.Default.GetSvgImage("svgimages/" + ad.Replace(" ", "%20") + ".svg");

    /// <summary>
    /// Uygulamanın kendi ikonu (pencere başlığı ve görev çubuğu).
    /// </summary>
    public static SvgImage UygulamaIkonu => Ikon("business objects/bo_task");

    /// <summary>
    /// Temanın uyarı, başarı, vurgu ve soluk metin renkleri; etkin temadan gerçek renk olarak okunur
    /// (HTML metinlerde ve elle çizimde de kullanılabilsin diye).
    /// </summary>
    public static Color KritikRenk => TemaRengi(DXSkinColors.ForeColors.Critical);

    public static Color UyariRenk => TemaRengi(DXSkinColors.FillColors.Warning);

    public static Color BasariRenk => TemaRengi(DXSkinColors.FillColors.Success);

    public static Color VurguRenk => TemaRengi(DXSkinColors.FillColors.Primary);

    public static Color SolukRenk => TemaRengi(DXSkinColors.ForeColors.DisabledText);

    private static Color TemaRengi(Color tema) =>
        DXSkinColorHelper.GetDXSkinColor(tema, UserLookAndFeel.Default.ActiveSkinName, UserLookAndFeel.Default.ActiveSvgPaletteName);

    /// <summary>
    /// HTML biçimli metinlerde kullanılacak renk yazımı (ör. &lt;color=r,g,b&gt;).
    /// </summary>
    public static string Html(Color renk) => $"{renk.R},{renk.G},{renk.B}";

    /// <summary>
    /// Diyalog pencereleri için ortak ayar: uygulama ikonu, görev çubuğunda ayrı düğme yok, vurgulu (birincil) buton.
    /// </summary>
    public static void Diyalog(XtraForm form, SimpleButton? birincil = null)
    {
        form.IconOptions.SvgImage = UygulamaIkonu;
        form.ShowInTaskbar = false;

        if (birincil is not null)
            BirincilButon(birincil);
    }

    /// <summary>
    /// Butonu temanın vurgu rengiyle (WXI'de mavi) boyar; formun ana eylemi olduğu anlaşılır.
    /// </summary>
    public static void BirincilButon(SimpleButton buton)
    {
        buton.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        buton.Appearance.Options.UseBackColor = true;
    }

    /// <summary>
    /// Liste ızgaraları için ortak düzen: ferah satırlar, dikey çizgisiz, boş listede yol gösteren metin.
    /// </summary>
    public static void Izgara(GridView view, string bosMetin)
    {
        view.RowHeight = 34;
        view.ColumnPanelRowHeight = 36;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsView.EnableAppearanceEvenRow = false;
        view.OptionsSelection.EnableAppearanceHideSelection = false;
        view.Appearance.HeaderPanel.FontStyleDelta = FontStyle.Bold;
        view.Appearance.HeaderPanel.Options.UseFont = true;

        // Boş ızgarada ortada soluk renkte yol gösteren metin.
        view.CustomDrawEmptyForeground += (_, e) =>
        {
            if (view.RowCount > 0)
                return;

            var metin = string.IsNullOrEmpty(view.FindFilterText) ? bosMetin : "Aramaya uyan kayıt yok.";
            using var yazi = new Font(view.Appearance.Row.GetFont().FontFamily, 11F);
            using var firca = new SolidBrush(SolukRenk);
            using var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Cache.DrawString(metin, yazi, firca, Rectangle.Inflate(e.Bounds, -40, -40), bicim);
            e.Handled = true;
        };
    }
}
