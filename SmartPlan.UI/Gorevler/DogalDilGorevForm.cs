using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using SmartPlan.Business;
using SmartPlan.Business.YapayZeka;
using SmartPlan.Entities;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Gorevler;

/// <summary>
/// Doğal dille görev ekleme: kullanıcı görevi serbest metinle yazar, yapay zeka görev taslağına çevirir.
/// Taslak burada kaydedilmez; çağıran taraf onu <see cref="GorevForm"/> ile inceletip kaydettirir.
/// </summary>
public partial class DogalDilGorevForm : XtraForm
{
    private CancellationTokenSource? _iptal;

    public DogalDilGorevForm()
    {
        InitializeComponent();
        Gorunum.Diyalog(this, btnOlustur);
        btnOlustur.ImageOptions.SvgImage = Gorunum.Ikon("icon builder/business_idea");
        btnOlustur.ImageOptions.SvgImageSize = new Size(16, 16);
    }

    /// <summary>
    /// Yapay zekanın çıkardığı, henüz kaydedilmemiş görev.
    /// </summary>
    public Gorev? Taslak { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        memoMetin.Focus();
    }

    /// <summary>
    /// İstek sürerken pencere kapatılırsa istek iptal edilir.
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        base.OnFormClosing(e);
    }

    private async void btnOlustur_Click(object sender, EventArgs e) => await Olustur();

    private async void memoMetin_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && e.Control)
        {
            e.SuppressKeyPress = true;
            await Olustur();
        }
    }

    private async Task Olustur()
    {
        if (_iptal is not null)
            return;

        List<Kategori> kategoriler = [];

        if (!Hata.Yakala(this, () =>
            {
                using var servisler = new SmartPlanServisleri();
                kategoriler = servisler.Kategoriler.GetAll();
            }))
            return;

        var metin = memoMetin.Text;
        Gorev? taslak = null;

        _iptal = new CancellationTokenSource();
        var iptal = _iptal.Token;
        btnOlustur.Enabled = false;
        memoMetin.Properties.ReadOnly = true;

        try
        {
            await Hata.YakalaAsync(this, async () =>
            {
                var bekleme = SplashScreenManager.ShowOverlayForm(layoutControl);

                try
                {
                    taslak = await new GorevAyristirici().TaslakOlusturAsync(metin, kategoriler, iptal: iptal);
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

        btnOlustur.Enabled = true;
        memoMetin.Properties.ReadOnly = false;

        if (taslak is null)
        {
            memoMetin.Focus();
            return;
        }

        Taslak = taslak;
        DialogResult = DialogResult.OK;
    }
}
