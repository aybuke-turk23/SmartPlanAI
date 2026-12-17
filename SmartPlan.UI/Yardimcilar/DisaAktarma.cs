using System.Diagnostics;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Export;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;

namespace SmartPlan.UI.Yardimcilar;

public enum DosyaBicimi
{
    Excel,
    Pdf,
}

/// <summary>
/// Belgenin bir bölümü: isteğe bağlı başlık ve yazdırılabilir içerik (ör. bir GridControl).
/// </summary>
public sealed record BelgeBolumu(string? Baslik, IPrintable Icerik);

/// <summary>
/// Listeleri ve raporları Excel (.xlsx) ya da PDF olarak dışa aktarır. Kaydetme yeri kullanıcıya sorulur,
/// kayıttan sonra dosyayı açmak isteyip istemediği sorulur.
/// </summary>
public static class DisaAktarma
{
    /// <summary>
    /// Belge oluşturulurken true. Listelerin RowStyle olayları bu sırada seçili satırı vurgulamaz;
    /// böylece PDF'e seçim rengi basılmaz.
    /// </summary>
    public static bool Yazdiriliyor { get; private set; }

    /// <summary>
    /// Tek bir listeyi dışa aktarır. Excel'de veriler hücre hücre (sütun başlıkları ve ekrandaki metinlerle),
    /// PDF'te başlıklı ve yatay sayfalı bir belge olarak yazılır.
    /// </summary>
    public static void Liste(IWin32Window? sahip, GridControl grid, DosyaBicimi bicim, string baslik, string dosyaAdi)
    {
        Kaydet(sahip, bicim, dosyaAdi, yol =>
        {
            if (bicim == DosyaBicimi.Excel)
            {
                grid.ExportToXlsx(yol, new XlsxExportOptionsEx
                {
                    SheetName = Kisalt(baslik, 31),
                    TextExportMode = TextExportMode.Text,
                    ShowGroupSummaries = DevExpress.Utils.DefaultBoolean.False,
                });
            }
            else
            {
                Belge(baslik, [$"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}"], yatay: true, [new BelgeBolumu(null, grid)], bicim, yol);
            }
        });
    }

    /// <summary>
    /// Birden çok bölümden oluşan bir raporu dışa aktarır (ör. haftalık özet).
    /// Excel'de bütün bölümler tek sayfada alt alta yer alır.
    /// </summary>
    public static void Rapor(IWin32Window? sahip, DosyaBicimi bicim, string baslik, IReadOnlyList<string> aciklamaSatirlari,
        IReadOnlyList<BelgeBolumu> bolumler, string dosyaAdi, bool yatay = false)
    {
        Kaydet(sahip, bicim, dosyaAdi, yol => Belge(baslik, aciklamaSatirlari, yatay, bolumler, bicim, yol));
    }

    /// <summary>
    /// Başlık, açıklama satırları ve bölümlerden bir belge oluşturup verilen yola yazar.
    /// </summary>
    public static void Belge(string baslik, IReadOnlyList<string> aciklamaSatirlari, bool yatay,
        IReadOnlyList<BelgeBolumu> bolumler, DosyaBicimi bicim, string yol)
    {
        using var ps = new PrintingSystem();
        var belge = new CompositeLink(ps)
        {
            Landscape = yatay,
            PaperKind = DXPaperKind.A4,
            Margins = new DXMargins(40, 40, 45, 45),
        };

        belge.Links.Add(MetinBolumu(ps, baslik, 16, aciklamaSatirlari));

        foreach (var bolum in bolumler)
        {
            if (bolum.Baslik is not null)
                belge.Links.Add(MetinBolumu(ps, bolum.Baslik, 12, []));

            belge.Links.Add(new PrintableComponentLink(ps) { Component = bolum.Icerik });
        }

        Yazdiriliyor = true;
        try
        {
            belge.CreateDocument();
        }
        finally
        {
            Yazdiriliyor = false;
        }

        if (bicim == DosyaBicimi.Excel)
            belge.ExportToXlsx(yol, new XlsxExportOptions { ExportMode = XlsxExportMode.SingleFile, SheetName = Kisalt(baslik, 31) });
        else
            belge.ExportToPdf(yol, new PdfExportOptions { DocumentOptions = { Title = baslik, Producer = "SmartPlan AI" } });
    }

    /// <summary>
    /// Kalın bir başlık ve altında düz metin satırlarından oluşan bölüm; ardından küçük bir boşluk bırakır.
    /// </summary>
    private static Link MetinBolumu(PrintingSystem ps, string baslik, float baslikBoyutu, IReadOnlyList<string> satirlar)
    {
        var link = new Link(ps);

        link.CreateDetailArea += (_, e) =>
        {
            var g = e.Graph;
            var genislik = g.ClientPageSize.Width;
            float y = 6;

            g.BackColor = Color.Transparent;
            g.BorderColor = Color.Transparent;
            g.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);

            var baslikYuksekligi = baslikBoyutu * 2.1f;
            g.Font = new DXFont("Segoe UI", baslikBoyutu, DXFontStyle.Bold);
            g.DrawString(baslik, Color.Black, new RectangleF(0, y, genislik, baslikYuksekligi), BorderSide.None);
            y += baslikYuksekligi;

            g.Font = new DXFont("Segoe UI", 9.5f);

            foreach (var satir in satirlar)
            {
                g.DrawString(satir, Color.FromArgb(64, 64, 64), new RectangleF(0, y, genislik, 18), BorderSide.None);
                y += 18;
            }

            // Bölümden sonra boşluk.
            g.DrawEmptyBrick(new RectangleF(0, y, genislik, 8));
        };

        return link;
    }

    private static void Kaydet(IWin32Window? sahip, DosyaBicimi bicim, string dosyaAdi, Action<string> yaz)
    {
        var (uzanti, filtre) = bicim == DosyaBicimi.Excel
            ? (".xlsx", "Excel Dosyası (*.xlsx)|*.xlsx")
            : (".pdf", "PDF Dosyası (*.pdf)|*.pdf");

        using var pencere = new SaveFileDialog
        {
            Title = bicim == DosyaBicimi.Excel ? "Excel'e Aktar" : "PDF'e Aktar",
            Filter = filtre,
            DefaultExt = uzanti,
            FileName = GecerliDosyaAdi(dosyaAdi) + uzanti,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            OverwritePrompt = true,
        };

        if (pencere.ShowDialog(sahip) != DialogResult.OK)
            return;

        var yol = pencere.FileName;

        var yazildi = Hata.Yakala(sahip, () =>
        {
            try
            {
                yaz(yol);
            }
            catch (IOException ex)
            {
                throw new Business.Exceptions.IsKuraliException(
                    "Dosya kaydedilemedi. Dosya başka bir programda (ör. Excel'de) açıksa kapatıp tekrar deneyin.\n\n" + ex.Message);
            }
        });

        if (!yazildi)
            return;

        var cevap = XtraMessageBox.Show(sahip, $"Dosya kaydedildi:\n{yol}\n\nŞimdi açılsın mı?", "Dışa Aktar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Information);

        if (cevap == DialogResult.Yes)
            Hata.Yakala(sahip, () => Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true }));
    }

    private static string GecerliDosyaAdi(string ad)
    {
        var gecersiz = Path.GetInvalidFileNameChars();
        return new string(ad.Select(c => gecersiz.Contains(c) ? '_' : c).ToArray());
    }

    private static string Kisalt(string metin, int uzunluk)
    {
        // Excel sayfa adlarında : \ / ? * [ ] kullanılamaz ve en fazla 31 karakter olabilir.
        var temiz = new string(metin.Where(c => !":\\/?*[]".Contains(c)).ToArray());
        return temiz.Length <= uzunluk ? temiz : temiz[..uzunluk];
    }
}
