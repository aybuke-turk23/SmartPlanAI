using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Svg;

namespace SmartPlan.UI.Yardimcilar;

/// <summary>
/// Tek bir sayıyı öne çıkaran özet kartı: solda renkli şerit ve ikon, büyük değer, altında kısa açıklama.
/// Renkler etkin temadan alınır; tema değişince kart da yeniden çizilir.
/// </summary>
public class OzetKarti : Control
{
    private string _deger = "—";
    private string _aciklama = string.Empty;
    private Color _vurgu = Color.Empty;
    private bool _degerVurgulu;

    public OzetKarti()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        UserLookAndFeel.Default.StyleChanged += TemaDegisti;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public SvgImage? Ikon { get; set; }

    [DefaultValue("—")]
    public string Deger
    {
        get => _deger;
        set { _deger = value; Invalidate(); }
    }

    [DefaultValue("")]
    public string Aciklama
    {
        get => _aciklama;
        set { _aciklama = value; Invalidate(); }
    }

    /// <summary>
    /// Şeridin ve ikon zemininin rengi. Boşsa temanın vurgu rengi kullanılır.
    /// </summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Vurgu
    {
        get => _vurgu;
        set { _vurgu = value; Invalidate(); }
    }

    /// <summary>
    /// Değer metni de vurgu rengiyle yazılsın mı (ör. kaçırılan görev varsa kırmızı).
    /// </summary>
    [DefaultValue(false)]
    public bool DegerVurgulu
    {
        get => _degerVurgulu;
        set { _degerVurgulu = value; Invalidate(); }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            UserLookAndFeel.Default.StyleChanged -= TemaDegisti;

        base.Dispose(disposing);
    }

    private void TemaDegisti(object? sender, EventArgs e) => Invalidate();

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var tema = UserLookAndFeel.Default;
        var zemin = LookAndFeelHelper.GetSystemColor(tema, SystemColors.Window);
        var yazi = LookAndFeelHelper.GetSystemColor(tema, SystemColors.WindowText);
        var soluk = Karistir(yazi, zemin, 0.38);
        var kenar = Karistir(zemin, yazi, 0.12);
        var vurgu = _vurgu.IsEmpty ? Gorunum.VurguRenk : _vurgu;
        var olcek = DeviceDpi / 96f;

        var kart = new Rectangle(0, 0, Width - 1, Height - 1);
        var yaricap = (int)(8 * olcek);

        using (var yol = Yuvarlak(kart, yaricap))
        {
            using var firca = new SolidBrush(zemin);
            g.FillPath(firca, yol);

            // Soldaki renkli şerit kartın şekline kırpılır.
            var eski = g.Clip;
            g.SetClip(yol, CombineMode.Intersect);
            using var serit = new SolidBrush(vurgu);
            g.FillRectangle(serit, 0, 0, (int)(5 * olcek), Height);
            g.Clip = eski;

            using var kalem = new Pen(kenar);
            g.DrawPath(kalem, yol);
        }

        var bosluk = (int)(16 * olcek);
        var ikonBoyu = (int)(40 * olcek);
        var x = (int)(5 * olcek) + bosluk;

        if (Ikon is not null && Width > ikonBoyu * 3)
        {
            var ikonAlani = new Rectangle(x, (Height - ikonBoyu) / 2, ikonBoyu, ikonBoyu);
            using (var daire = new SolidBrush(Color.FromArgb(32, vurgu)))
                g.FillEllipse(daire, ikonAlani);

            var ic = Rectangle.Inflate(ikonAlani, -(int)(9 * olcek), -(int)(9 * olcek));
            using (var cache = new GraphicsCache(g))
                cache.DrawSvgImage(Ikon, ic, null);

            x = ikonAlani.Right + (int)(12 * olcek);
        }

        var metinAlani = new Rectangle(x, 0, Math.Max(10, Width - x - bosluk / 2), Height);
        var aile = Font.FontFamily;
        var degerBoyutu = 18F;
        var degerYazi = new Font(aile, degerBoyutu, FontStyle.Bold);

        // Uzun değerler (ör. "24 sa 5 dk") kesilmesin diye yazı alana sığana kadar küçültülür.
        while (degerBoyutu > 11F && TextRenderer.MeasureText(g, _deger, degerYazi).Width > metinAlani.Width)
        {
            degerYazi.Dispose();
            degerBoyutu -= 1F;
            degerYazi = new Font(aile, degerBoyutu, FontStyle.Bold);
        }

        using var _ = degerYazi;
        using var aciklamaYazi = new Font(aile, 9F);
        var degerBoyu = TextRenderer.MeasureText(g, _deger, degerYazi);
        var aciklamaBoyu = TextRenderer.MeasureText(g, _aciklama, aciklamaYazi, metinAlani.Size, TextFormatFlags.WordBreak);
        var toplam = degerBoyu.Height + aciklamaBoyu.Height - (int)(4 * olcek);
        var y = (Height - toplam) / 2;

        var bicim = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, _deger, degerYazi, new Rectangle(metinAlani.X, y, metinAlani.Width, degerBoyu.Height),
            _degerVurgulu ? vurgu : yazi, bicim);
        TextRenderer.DrawText(g, _aciklama, aciklamaYazi,
            new Rectangle(metinAlani.X, y + degerBoyu.Height - (int)(4 * olcek), metinAlani.Width, aciklamaBoyu.Height),
            soluk, bicim | TextFormatFlags.WordBreak);
    }

    private static GraphicsPath Yuvarlak(Rectangle r, int yaricap)
    {
        var cap = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    private static Color Karistir(Color a, Color b, double oran) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * oran), (int)(a.G + (b.G - a.G) * oran), (int)(a.B + (b.B - a.B) * oran));
}
