using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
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
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        SeciliSayfayiGoster();
        _gorevler.Yenile();
        _aliskanliklar.Yenile();
        _plan.Yenile();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _gorevler.Dispose();
        _aliskanliklar.Dispose();
        _plan.Dispose();
        _rapor.Dispose();
        _hazirlaniyor.Dispose();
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
}
