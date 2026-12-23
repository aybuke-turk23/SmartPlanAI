using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using SmartPlan.Business;
using SmartPlan.Business.Services;
using SmartPlan.UI.Aliskanliklar;
using SmartPlan.UI.Gorevler;
using SmartPlan.UI.Plan;
using SmartPlan.UI.Rapor;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI;

public partial class MainForm : RibbonForm
{
    private readonly GorevlerControl _gorevler = new() { Dock = DockStyle.Fill };

    private readonly AliskanliklarControl _aliskanliklar = new() { Dock = DockStyle.Fill };

    private readonly PlanControl _plan = new() { Dock = DockStyle.Fill };

    private readonly HaftalikOzetControl _rapor = new() { Dock = DockStyle.Fill };

    private readonly LabelControl _hazirlaniyor = new()
    {
        Dock = DockStyle.Fill,
        Text = "Bu bölüm henüz hazırlanıyor.",
        AutoSizeMode = LabelAutoSizeMode.None,
        Appearance = { TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center, VAlignment = DevExpress.Utils.VertAlignment.Center } },
    };

    private readonly LabelControl _ayarlar = new()
    {
        Dock = DockStyle.Fill,
        Text = "Karanlık mod için Ayarlar sekmesindeki \"Karanlık Mod\" düğmesini kullanın. Seçim bir sonraki açılışta da korunur.",
        AutoSizeMode = LabelAutoSizeMode.None,
        Appearance = { TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center, VAlignment = DevExpress.Utils.VertAlignment.Center } },
    };

    private readonly Dictionary<RibbonPage, Control> _sayfaIcerikleri;

    public MainForm()
    {
        InitializeComponent();

        // Sayfa içerikleri kodda oluşturulur; böylece tasarımcı açılırken veritabanına bağlanılmaz.
        _sayfaIcerikleri = new Dictionary<RibbonPage, Control>
        {
            [ribbonPageGorevler] = _gorevler,
            [ribbonPageAliskanliklar] = _aliskanliklar,
            [ribbonPagePlan] = _plan,
            [ribbonPageRapor] = _rapor,
        };

        RibbonuHazirla();
        DurumCubugunuHazirla();
    }

    /// <summary>
    /// Ribbon'un modern görünümü ve SVG ikonları. İkonlar temaya göre renklenir, her DPI'da keskin kalır.
    /// </summary>
    private void RibbonuHazirla()
    {
        IconOptions.SvgImage = Gorunum.UygulamaIkonu;

        ribbonControl.RibbonStyle = RibbonControlStyle.Office2019;
        ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        ribbonControl.ShowToolbarCustomizeItem = false;
        ribbonControl.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
        ribbonControl.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
        ribbonControl.AllowMinimizeRibbon = true;

        Ikonla(btnGorevYeni, "outlook inspired/newtask");
        Ikonla(btnGorevDuzenle, "icon builder/actions_edit");
        Ikonla(btnGorevSil, "icon builder/actions_trash");
        Ikonla(btnGorevTamamla, "icon builder/actions_checkcircled");
        Ikonla(btnGorevYenile, "icon builder/actions_refresh");
        Ikonla(btnGorevDogalDil, "icon builder/business_idea");
        Ikonla(btnGorevExcel, "export/exporttoxlsx");
        Ikonla(btnGorevPdf, "export/exporttopdf");

        Ikonla(btnAliskanlikYeni, "icon builder/actions_addcircled");
        Ikonla(btnAliskanlikDuzenle, "icon builder/actions_edit");
        Ikonla(btnAliskanlikSil, "icon builder/actions_trash");
        Ikonla(btnAliskanlikIsaretle, "icon builder/actions_checkcircled");
        Ikonla(btnAliskanlikIsaretiKaldir, "icon builder/actions_rollback");
        Ikonla(btnAliskanlikYenile, "icon builder/actions_refresh");
        Ikonla(btnAliskanlikExcel, "export/exporttoxlsx");
        Ikonla(btnAliskanlikPdf, "export/exporttopdf");

        Ikonla(btnPlanYeni, "scheduling/newappointment");
        Ikonla(btnPlanDuzenle, "icon builder/actions_edit");
        Ikonla(btnPlanSil, "icon builder/actions_trash");
        Ikonla(btnPlanBugun, "scheduling/today");
        Ikonla(btnPlanGun, "scheduling/dayview");
        Ikonla(btnPlanHafta, "scheduling/fullweekview");
        Ikonla(btnPlanAy, "scheduling/monthview");
        Ikonla(btnPlanYenile, "icon builder/actions_refresh");
        Ikonla(btnPlanGunumuPlanla, "icon builder/business_idea");
        Ikonla(btnPlanSesle, "icon builder/electronics_microphone");

        Ikonla(btnRaporOnceki, "arrows/prev");
        Ikonla(btnRaporBuHafta, "scheduling/today");
        Ikonla(btnRaporSonraki, "arrows/next");
        Ikonla(btnRaporYenile, "icon builder/actions_refresh");
        Ikonla(btnRaporExcel, "export/exporttoxlsx");
        Ikonla(btnRaporPdf, "export/exporttopdf");

        // Ana eylemler büyük, yardımcı eylemler küçük gösterilir; ribbon daha sade görünür.
        foreach (var kucuk in new BarItem[]
                 {
                     btnGorevDuzenle, btnGorevSil, btnAliskanlikDuzenle, btnAliskanlikSil, btnPlanDuzenle, btnPlanSil,
                     btnGorevExcel, btnGorevPdf, btnAliskanlikExcel, btnAliskanlikPdf, btnRaporExcel, btnRaporPdf,
                     btnPlanGun, btnPlanHafta, btnPlanAy,
                 })
        {
            kucuk.RibbonStyle = RibbonItemStyles.SmallWithText;
        }

        foreach (var buyuk in new BarItem[]
                 {
                     btnGorevYeni, btnGorevTamamla, btnGorevYenile, btnGorevDogalDil,
                     btnAliskanlikYeni, btnAliskanlikIsaretle, btnAliskanlikIsaretiKaldir, btnAliskanlikYenile,
                     btnPlanYeni, btnPlanBugun, btnPlanYenile, btnPlanGunumuPlanla, btnPlanSesle,
                     btnRaporOnceki, btnRaporBuHafta, btnRaporSonraki, btnRaporYenile,
                 })
        {
            buyuk.RibbonStyle = RibbonItemStyles.Large;
        }

        btnGorevYeni.ItemShortcut = new BarShortcut(Keys.Control | Keys.N);
        btnGorevYenile.ItemShortcut = new BarShortcut(Keys.F5);

        AyarlarSayfasiniHazirla();
    }

    /// <summary>
    /// "Ayarlar" sekmesi: karanlık mod düğmesi. Düğme ribbon'da olduğu için pencerenin altında kalmaz.
    /// </summary>
    private void AyarlarSayfasiniHazirla()
    {
        _karanlikModu.Caption = "Karanlık Mod";
        _karanlikModu.Checked = Gorunum.KaranlikMod;
        _karanlikModu.RibbonStyle = RibbonItemStyles.Large;
        Ikonla(_karanlikModu, "icon builder/weather_moon");
        _karanlikModu.CheckedChanged += (_, _) => Gorunum.KaranlikModuDegistir(_karanlikModu.Checked);
        ribbonControl.Items.Add(_karanlikModu);

        _bildirimler.Caption = "Bildirimler";
        _bildirimler.Checked = Tercihler.Oku(BildirimAnahtari, true);
        _bildirimler.RibbonStyle = RibbonItemStyles.Large;
        Ikonla(_bildirimler, "icon builder/actions_bell");
        _bildirimler.CheckedChanged += (_, _) =>
        {
            Tercihler.Yaz(BildirimAnahtari, _bildirimler.Checked);
            BildirimleriUygula(_bildirimler.Checked);
        };
        ribbonControl.Items.Add(_bildirimler);

        var grup = new RibbonPageGroup { Text = "Görünüm ve Bildirim" };
        grup.ItemLinks.Add(_karanlikModu);
        grup.ItemLinks.Add(_bildirimler);

        var sayfa = new RibbonPage { Text = "Ayarlar" };
        sayfa.Groups.Add(grup);
        ribbonControl.Pages.Add(sayfa);

        _sayfaIcerikleri[sayfa] = _ayarlar;

        _bildirimSimgesi.Icon = SystemIcons.Application;
        _bildirimSimgesi.Text = "SmartPlan AI";
        _bildirimSimgesi.ContextMenuStrip = _tepsiMenusu;
        _bildirimSimgesi.DoubleClick += (_, _) => TepsidenGoster();
        _tepsiMenusu.Items.Add("Aç", null, (_, _) => TepsidenGoster());
        _tepsiMenusu.Items.Add("Çıkış", null, (_, _) => GercektenKapat());
        _bildirimZamanlayicisi.Tick += (_, _) => BildirimleriKontrolEt();
    }

    /// <summary>
    /// Bildirimler açıksa tepsi simgesi görünür ve dakikada bir kontrol yapılır; kapalıysa hepsi durur.
    /// </summary>
    private void BildirimleriUygula(bool acik)
    {
        _bildirimSimgesi.Visible = acik;
        _bildirimZamanlayicisi.Enabled = acik;

        if (acik)
            BildirimleriKontrolEt();
    }

    /// <summary>
    /// Yaklaşan ya da yeni geciken görevleri ve birazdan başlayacak plan öğelerini masaüstü bildirimi olarak gösterir.
    /// </summary>
    private void BildirimleriKontrolEt()
    {
        try
        {
            var simdi = DateTime.Now;
            using var servisler = new SmartPlanServisleri();
            var gorevler = servisler.Gorevler.GetAll();
            var planOgeleri = servisler.Plan.GetAralik(simdi, simdi.Add(BildirimHesaplayici.PlanUyarisi).AddMinutes(1));

            foreach (var bildirim in _bildirimHesaplayici.Hesapla(gorevler, planOgeleri, simdi))
                _bildirimSimgesi.ShowBalloonTip(8000, bildirim.Baslik, bildirim.Metin, ToolTipIcon.Info);
        }
        catch (Exception)
        {
            // Bildirim yardımcı bir özelliktir; veritabanı hatası uygulamayı durdurmaz.
        }
    }

    private static void Ikonla(BarItem oge, string ikon) => oge.ImageOptions.SvgImage = Gorunum.Ikon(ikon);

    private readonly BarStaticItem _durumTarih = new();
    private readonly BarStaticItem _durumGorev = new();
    private readonly BarStaticItem _durumAliskanlik = new();
    private readonly BarStaticItem _durumYapayZeka = new();
    private readonly BarCheckItem _karanlikModu = new();
    private readonly BarCheckItem _bildirimler = new();
    private readonly BildirimHesaplayici _bildirimHesaplayici = new();
    private readonly NotifyIcon _bildirimSimgesi = new();
    private readonly ContextMenuStrip _tepsiMenusu = new();
    private bool _gercektenKapat;
    private readonly System.Windows.Forms.Timer _bildirimZamanlayicisi = new() { Interval = 60_000 };
    private const string BildirimAnahtari = "bildirimler";

    /// <summary>
    /// Alt durum çubuğu: bugünün tarihi, açık ve geciken görev sayısı, bugünkü alışkanlık ilerlemesi.
    /// </summary>
    private void DurumCubugunuHazirla()
    {
        var cubuk = new RibbonStatusBar { Ribbon = ribbonControl, Dock = DockStyle.Bottom };
        Controls.Add(cubuk);
        StatusBar = cubuk;

        _durumTarih.ImageOptions.SvgImage = Gorunum.Ikon("icon builder/actions_calendar");
        _durumGorev.ImageOptions.SvgImage = Gorunum.Ikon("outlook inspired/task");
        _durumAliskanlik.ImageOptions.SvgImage = Gorunum.Ikon("icon builder/actions_checkcircled");
        _durumYapayZeka.ImageOptions.SvgImage = Gorunum.Ikon("icon builder/business_idea");

        foreach (var oge in new[] { _durumTarih, _durumGorev, _durumAliskanlik, _durumYapayZeka })
        {
            oge.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            oge.ImageOptions.SvgImageSize = new Size(16, 16);
            oge.AllowHtmlText = DevExpress.Utils.DefaultBoolean.True;
            ribbonControl.Items.Add(oge);
        }

        cubuk.ItemLinks.Add(_durumTarih);
        cubuk.ItemLinks.Add(_durumGorev, true);
        cubuk.ItemLinks.Add(_durumAliskanlik, true);

        _durumYapayZeka.Alignment = BarItemLinkAlignment.Right;
        cubuk.ItemLinks.Add(_durumYapayZeka);

        var anahtarVar = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GEMINI_API_KEY"));
        _durumYapayZeka.Caption = anahtarVar ? "Yapay zeka hazır" : "Yapay zeka kapalı (GEMINI_API_KEY tanımlı değil)";

        // Görev ya da alışkanlık listesi her yenilendiğinde (ribbon, çift tıklama, listedeki kutu) özet güncellenir.
        _gorevler.Yenilendi += (_, _) => DurumuGuncelle();
        _aliskanliklar.Yenilendi += (_, _) => DurumuGuncelle();
    }

    /// <summary>
    /// Durum çubuğundaki sayıları veritabanından yeniden hesaplar. Hata olursa sessizce eski değerleri bırakır;
    /// asıl hatayı kullanıcı zaten ilgili sayfada görür.
    /// </summary>
    private void DurumuGuncelle()
    {
        _durumTarih.Caption = DateTime.Today.ToString("d MMMM yyyy, dddd", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));

        try
        {
            using var servisler = new SmartPlan.Business.SmartPlanServisleri();
            var acik = servisler.Gorevler.GetAll()
                .Where(g => g.Durum is Entities.Enums.GorevDurumu.Yapilacak or Entities.Enums.GorevDurumu.DevamEdiyor)
                .ToList();
            var geciken = acik.Count(g => g.SonTarih < DateTime.Now);
            var aktifler = servisler.Aliskanliklar.GetOzetler().Where(o => o.AktifMi).ToList();

            _durumGorev.Caption = geciken > 0
                ? $"{acik.Count} açık görev, <color={Gorunum.Html(Gorunum.KritikRenk)}><b>{geciken} gecikmiş</b></color>"
                : $"{acik.Count} açık görev";
            _durumAliskanlik.Caption = $"Bugün {aktifler.Count(o => o.BugunYapildi)} / {aktifler.Count} alışkanlık yapıldı";
        }
        catch (Exception)
        {
            // Durum çubuğu yardımcı bilgidir; veritabanı hatası burada uygulamayı durdurmaz.
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        SeciliSayfayiGoster();
        _gorevler.Yenile();
        _aliskanliklar.Yenile();
        _plan.Yenile();
        DurumuGuncelle();
        BildirimleriUygula(_bildirimler.Checked);
    }

    /// <summary>
    /// Bildirimler açıkken pencere kapatılırsa uygulama tepsiye küçülür; bildirimler çalışmaya devam eder.
    /// Gerçek çıkış için tepsi menüsündeki "Çıkış" kullanılır.
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && !_gercektenKapat && _bildirimler.Checked)
        {
            e.Cancel = true;
            Hide();
            _bildirimSimgesi.ShowBalloonTip(3000, "SmartPlan AI",
                "Arka planda çalışmaya devam ediyor. Çıkmak için simgeye sağ tıklayın.", ToolTipIcon.Info);
            return;
        }

        base.OnFormClosing(e);
    }

    private void TepsidenGoster()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void GercektenKapat()
    {
        _gercektenKapat = true;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _gorevler.Dispose();
        _aliskanliklar.Dispose();
        _plan.Dispose();
        _rapor.Dispose();
        _hazirlaniyor.Dispose();
        _ayarlar.Dispose();
        _bildirimZamanlayicisi.Dispose();
        _bildirimSimgesi.Dispose();
        _tepsiMenusu.Dispose();
        base.OnFormClosed(e);
    }

    private void SeciliSayfayiGoster()
    {
        var icerik = _sayfaIcerikleri.GetValueOrDefault(ribbonControl.SelectedPage) ?? _hazirlaniyor;

        if (panelIcerik.Controls.Count == 1 && panelIcerik.Controls[0] == icerik)
            return;

        panelIcerik.Controls.Clear();
        panelIcerik.Controls.Add(icerik);
    }

    private void ribbonControl_SelectedPageChanged(object sender, EventArgs e)
    {
        SeciliSayfayiGoster();
        DurumuGuncelle();

        // "Bugün" ve seri gün değişince değişir; sayfaya her dönüşte güncel hali gösterilir.
        if (ribbonControl.SelectedPage == ribbonPageAliskanliklar)
            _aliskanliklar.Yenile();

        // Görev başlıkları ya da silinen görevler takvimdeki bağlantıları etkileyebilir.
        if (ribbonControl.SelectedPage == ribbonPagePlan)
            _plan.Yenile();

        // Diğer sayfalarda yapılan değişiklikler özete yansısın diye her dönüşte yeniden hesaplanır.
        if (ribbonControl.SelectedPage == ribbonPageRapor)
            _rapor.Yenile();
    }

    private void btnGorevYeni_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.Yeni();

    private void btnGorevDuzenle_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.Duzenle();

    private void btnGorevSil_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.Sil();

    private void btnGorevTamamla_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.Tamamla();

    private void btnGorevYenile_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.Yenile();

    private void btnGorevDogalDil_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.DogalDilleEkle();

    private void btnGorevExcel_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.DisaAktar(DosyaBicimi.Excel);

    private void btnGorevPdf_ItemClick(object sender, ItemClickEventArgs e) => _gorevler.DisaAktar(DosyaBicimi.Pdf);

    private void btnAliskanlikExcel_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.DisaAktar(DosyaBicimi.Excel);

    private void btnAliskanlikPdf_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.DisaAktar(DosyaBicimi.Pdf);

    private void btnRaporOnceki_ItemClick(object sender, ItemClickEventArgs e) => _rapor.OncekiHafta();

    private void btnRaporBuHafta_ItemClick(object sender, ItemClickEventArgs e) => _rapor.BuHafta();

    private void btnRaporSonraki_ItemClick(object sender, ItemClickEventArgs e) => _rapor.SonrakiHafta();

    private void btnRaporYenile_ItemClick(object sender, ItemClickEventArgs e) => _rapor.Yenile();

    private void btnRaporExcel_ItemClick(object sender, ItemClickEventArgs e) => _rapor.DisaAktar(DosyaBicimi.Excel);

    private void btnRaporPdf_ItemClick(object sender, ItemClickEventArgs e) => _rapor.DisaAktar(DosyaBicimi.Pdf);

    private void btnAliskanlikYeni_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.Yeni();

    private void btnAliskanlikDuzenle_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.Duzenle();

    private void btnAliskanlikSil_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.Sil();

    private void btnAliskanlikIsaretle_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.Isaretle();

    private void btnAliskanlikIsaretiKaldir_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.IsaretiKaldir();

    private void btnAliskanlikYenile_ItemClick(object sender, ItemClickEventArgs e) => _aliskanliklar.Yenile();

    private void btnPlanYeni_ItemClick(object sender, ItemClickEventArgs e) => _plan.Yeni();

    private void btnPlanDuzenle_ItemClick(object sender, ItemClickEventArgs e) => _plan.Duzenle();

    private void btnPlanSil_ItemClick(object sender, ItemClickEventArgs e) => _plan.Sil();

    private void btnPlanBugun_ItemClick(object sender, ItemClickEventArgs e) => _plan.Bugun();

    private void btnPlanGun_ItemClick(object sender, ItemClickEventArgs e) => _plan.GunGorunumu();

    private void btnPlanHafta_ItemClick(object sender, ItemClickEventArgs e) => _plan.HaftaGorunumu();

    private void btnPlanAy_ItemClick(object sender, ItemClickEventArgs e) => _plan.AyGorunumu();

    private void btnPlanYenile_ItemClick(object sender, ItemClickEventArgs e) => _plan.Yenile();

    // Hatalar GunumuPlanla içinde kullanıcıya gösterilir; olay işleyicisi bu yüzden async void olabilir.
    private async void btnPlanGunumuPlanla_ItemClick(object sender, ItemClickEventArgs e) => await _plan.GunumuPlanla();

    private async void btnPlanSesle_ItemClick(object sender, ItemClickEventArgs e) => await _plan.SesleePlanla();
}
