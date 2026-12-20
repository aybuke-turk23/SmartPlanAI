using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using SmartPlan.Business.YapayZeka;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Plan;

/// <summary>
/// "Sesle Planla": kullanıcı gününü mikrofona anlatır, kayıt yapay zekayla yazıya dökülür.
/// Kullanıcı dökümü düzeltip (ya da doğrudan yazıp) "Günü Planla" der; plan önerisini çağıran taraf alır.
/// Kayıt yalnızca bellekte tutulur, diske yazılmaz.
/// </summary>
public partial class SesliPlanForm : XtraForm
{
    private readonly SesKaydedici _kaydedici = new();
    private CancellationTokenSource? _iptal;

    public SesliPlanForm(DateOnly gun)
    {
        InitializeComponent();
        Gorunum.Diyalog(this, btnPlanla);

        btnKayit.ImageOptions.SvgImage = Gorunum.Ikon("icon builder/electronics_microphone");
        btnKayit.ImageOptions.SvgImageSize = new Size(20, 20);
        btnPlanla.ImageOptions.SvgImage = Gorunum.Ikon("icon builder/business_idea");
        btnPlanla.ImageOptions.SvgImageSize = new Size(16, 16);

        var bugun = DateTime.Today;
        dateGun.Properties.MinValue = bugun;
        dateGun.DateTime = gun.ToDateTime(TimeOnly.MinValue) < bugun ? bugun : gun.ToDateTime(TimeOnly.MinValue);

        progressSeviye.Properties.Maximum = 100;
        lblSure.Text = SureMetni(TimeSpan.Zero);

        _kaydedici.Ilerledi += (_, durum) =>
        {
            // Konuşma sesi genelde düşük genliklidir; ölçer daha canlı görünsün diye karekökle büyütülür.
            progressSeviye.Position = (int)(Math.Sqrt(durum.Seviye) * 100);
            lblSure.Text = SureMetni(durum.Sure);
        };
        _kaydedici.Durdu += async (_, hata) => await KayitBitti(hata);
    }

    /// <summary>Kullanıcının (düzeltilmiş) gün anlatımı.</summary>
    public string Anlatim { get; private set; } = string.Empty;

    /// <summary>Planlanacak gün.</summary>
    public DateOnly Gun { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        btnKayit.Focus();
    }

    /// <summary>
    /// Kapatılırken kayıt durdurulur, sürüyorsa yazıya dökme isteği iptal edilir.
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        _kaydedici.Dispose();
        base.OnFormClosing(e);
    }

    private void btnKayit_Click(object sender, EventArgs e)
    {
        if (_kaydedici.KayitYapiliyor)
        {
            _kaydedici.Durdur();
            btnKayit.Enabled = false; // Kayıt kapanıp yazıya dökülene kadar.
            return;
        }

        if (!SesKaydedici.MikrofonVar)
        {
            XtraMessageBox.Show(this,
                "Bilgisayarda bir mikrofon bulunamadı. Bir mikrofon bağlayıp tekrar deneyin; isterseniz gününüzü metin kutusuna yazabilirsiniz.",
                "Mikrofon Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            memoMetin.Focus();
            return;
        }

        try
        {
            _kaydedici.Baslat();
        }
        catch (Exception ex)
        {
            MikrofonHatasi(ex);
            return;
        }

        KayitGorunumu(true);
    }

    private void KayitGorunumu(bool kayitta)
    {
        btnKayit.Text = kayitta ? "Kaydı Durdur" : "Kaydı Başlat";
        btnKayit.ImageOptions.SvgImage = Gorunum.Ikon(kayitta ? "xaf/action_pauserecording" : "icon builder/electronics_microphone");
        btnKayit.Appearance.BackColor = kayitta ? Gorunum.KritikRenk : Color.Empty;
        btnKayit.Appearance.Options.UseBackColor = kayitta;
        btnKayit.Enabled = true;

        memoMetin.Properties.ReadOnly = kayitta;
        btnPlanla.Enabled = !kayitta;
        dateGun.Enabled = !kayitta;

        if (!kayitta)
            progressSeviye.Position = 0;
    }

    /// <summary>
    /// Kayıt bitince (kullanıcı durdurdu ya da 3 dakika doldu) ses yazıya dökülür ve metin kutusuna eklenir.
    /// Birden fazla kayıt yapılırsa dökümler art arda eklenir.
    /// </summary>
    private async Task KayitBitti(Exception? hata)
    {
        if (IsDisposed)
            return;

        KayitGorunumu(false);

        if (hata is not null)
        {
            MikrofonHatasi(hata);
            return;
        }

        var kayit = _kaydedici.Kayit;

        if (_kaydedici.Sure < TimeSpan.FromSeconds(1))
        {
            XtraMessageBox.Show(this, "Kayıt çok kısa. Kaydı başlatıp gününüzü anlattıktan sonra durdurun.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string? dokum = null;
        _iptal = new CancellationTokenSource();
        var iptal = _iptal.Token;
        btnKayit.Enabled = btnPlanla.Enabled = false;
        memoMetin.Properties.ReadOnly = true;

        try
        {
            await Hata.YakalaAsync(this, async () =>
            {
                var bekleme = SplashScreenManager.ShowOverlayForm(layoutControl);

                try
                {
                    dokum = await new SesCozucu().YaziyaCevirAsync(kayit, "audio/wav", iptal);
                }
                catch (OperationCanceledException) when (iptal.IsCancellationRequested)
                {
                    // Pencere kapatıldı; kullanıcıya hata gösterilmez.
                }
                finally
                {
                    SplashScreenManager.CloseOverlayForm(bekleme);
                }
            });
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
        }

        if (iptal.IsCancellationRequested || IsDisposed)
            return;

        btnKayit.Enabled = btnPlanla.Enabled = true;
        memoMetin.Properties.ReadOnly = false;

        if (dokum is null)
            return;

        var onceki = memoMetin.Text.TrimEnd();
        memoMetin.Text = onceki.Length == 0 ? dokum : onceki + Environment.NewLine + dokum;
        memoMetin.Focus();
        memoMetin.SelectionStart = memoMetin.Text.Length;
    }

    private void MikrofonHatasi(Exception ex) =>
        XtraMessageBox.Show(this,
            "Mikrofondan kayıt yapılamadı. Mikrofonun takılı olduğunu ve Windows Ayarlar > Gizlilik ve güvenlik > Mikrofon " +
            "bölümünde masaüstü uygulamalarının mikrofona erişimine izin verildiğini kontrol edin.\n\n" + ex.Message,
            "Mikrofon Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void btnPlanla_Click(object sender, EventArgs e)
    {
        var metin = memoMetin.Text.Trim();

        if (metin.Length == 0)
        {
            XtraMessageBox.Show(this, "Önce gününüzü sesli anlatın ya da metin kutusuna yazın.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnKayit.Focus();
            return;
        }

        Anlatim = metin;
        Gun = DateOnly.FromDateTime(dateGun.DateTime);
        DialogResult = DialogResult.OK;
    }

    private static string SureMetni(TimeSpan sure) =>
        $"{sure:mm\\:ss} / {SesKaydedici.EnUzunSure:mm\\:ss}";
}
