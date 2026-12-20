using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SmartPlan.Business;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Plan;

/// <summary>
/// Plan öğesi ekleme ve düzenleme penceresi. Kaydet'e basıldığında öğeyi kendisi kaydeder.
/// Zamanı başka bir öğeyle çakışıyorsa kullanıcıya sorar; bir iş kuralı ihlal edilirse uyarı gösterir ve açık kalır.
/// </summary>
public partial class PlanForm : XtraForm
{
    private const string TarihBicimi = "dd.MM.yyyy HH:mm";

    private readonly PlanOgesi? _duzenlenen;

    /// <param name="oge">Düzenlenecek öğe; yeni öğe için null.</param>
    /// <param name="baslangic">Yeni öğe için önerilen başlangıç (takvimde seçili zaman).</param>
    /// <param name="bitis">Yeni öğe için önerilen bitiş.</param>
    public PlanForm(PlanOgesi? oge = null, DateTime? baslangic = null, DateTime? bitis = null)
    {
        InitializeComponent();
        Gorunum.Diyalog(this, btnKaydet);

        _duzenlenen = oge;
        Text = oge is null ? "Yeni Plan" : "Planı Düzenle";

        foreach (var tarih in new[] { dateBaslangic, dateBitis })
        {
            tarih.Properties.MaskSettings.Set("mask", TarihBicimi);
            tarih.Properties.UseMaskAsDisplayFormat = true;
        }

        var yeniBaslangic = baslangic ?? SonrakiYarimSaat(DateTime.Now);

        Doldur(oge ?? new PlanOgesi
        {
            Baslangic = yeniBaslangic,
            Bitis = bitis is DateTime b && b > yeniBaslangic ? b : yeniBaslangic.AddHours(1),
        });
    }

    /// <summary>
    /// Kaydedilen öğenin Id'si; takvim yenilenince bu öğeyi seçmek için.
    /// </summary>
    public int KaydedilenId { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        Hata.Yakala(this, () =>
        {
            using var servisler = new SmartPlanServisleri();

            // Açık görevler ve (kapanmış olsa bile) öğenin zaten bağlı olduğu görev listelenir.
            lookUpGorev.Properties.DataSource = servisler.Gorevler.GetAll()
                .Where(g => g.Durum is not (GorevDurumu.Tamamlandi or GorevDurumu.IptalEdildi) || g.Id == _duzenlenen?.GorevId)
                .ToList();
        });

        txtBaslik.Focus();
    }

    private void Doldur(PlanOgesi oge)
    {
        txtBaslik.Text = oge.Baslik;
        lookUpGorev.EditValue = oge.GorevId;
        dateBaslangic.EditValue = oge.Baslangic;
        dateBitis.EditValue = oge.Bitis;
        memoNotlar.Text = oge.Notlar;
    }

    /// <summary>
    /// Formdaki değerlerden yeni bir öğe nesnesi oluşturur. Düzenlenen nesne değiştirilmez,
    /// böylece iptal edilen ya da hatalı bir düzenleme takvimdeki kaydı bozmaz.
    /// </summary>
    private PlanOgesi Oku() => new()
    {
        Id = _duzenlenen?.Id ?? 0,
        OlusturmaTarihi = _duzenlenen?.OlusturmaTarihi ?? DateTime.Now,
        GuncellemeTarihi = _duzenlenen?.GuncellemeTarihi,
        Baslik = txtBaslik.Text,
        GorevId = lookUpGorev.EditValue as int?,
        Baslangic = dateBaslangic.EditValue as DateTime? ?? DateTime.MinValue,
        Bitis = dateBitis.EditValue as DateTime? ?? DateTime.MinValue,
        Notlar = string.IsNullOrWhiteSpace(memoNotlar.Text) ? null : memoNotlar.Text.Trim(),
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var oge = Oku();

        if (oge.Baslangic == DateTime.MinValue || oge.Bitis == DateTime.MinValue)
        {
            XtraMessageBox.Show(this, "Başlangıç ve bitiş zamanı girilmelidir.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Çakışma yalnızca geçerli bir aralık için sorulur; geçersiz aralığı kaydetme adımındaki iş kuralı yakalar.
        if (oge.Bitis > oge.Baslangic)
        {
            List<PlanOgesi> cakisanlar = [];

            var kontrolEdildi = Hata.Yakala(this, () =>
            {
                using var servisler = new SmartPlanServisleri();
                cakisanlar = servisler.Plan.CakisanlariBul(oge);
            });

            if (!kontrolEdildi || !CakismaOnaylandi(cakisanlar))
                return;
        }

        var kaydedildi = Hata.Yakala(this, () =>
        {
            using var servisler = new SmartPlanServisleri();

            if (oge.Id == 0)
                servisler.Plan.Add(oge);
            else
                servisler.Plan.Update(oge);
        });

        if (kaydedildi)
        {
            KaydedilenId = oge.Id;
            DialogResult = DialogResult.OK;
        }
    }

    private bool CakismaOnaylandi(List<PlanOgesi> cakisanlar)
    {
        if (cakisanlar.Count == 0)
            return true;

        var liste = string.Join("\n", cakisanlar.Take(5).Select(p => $"• {p.Baslangic:HH:mm}–{p.Bitis:HH:mm}  {p.Baslik}"));

        if (cakisanlar.Count > 5)
            liste += $"\n• ... ve {cakisanlar.Count - 5} öğe daha";

        return XtraMessageBox.Show(this, $"Bu zaman aralığında başka planlar var:\n\n{liste}\n\nYine de kaydedilsin mi?",
            "Çakışma", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    /// <summary>
    /// Görev seçilince başlık boşsa görevin başlığı, süre de görevin tahmini süresi kadar ayarlanır.
    /// </summary>
    private void lookUpGorev_EditValueChanged(object sender, EventArgs e)
    {
        if (lookUpGorev.GetSelectedDataRow() is not Gorev gorev)
            return;

        if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            txtBaslik.Text = gorev.Baslik;

        if (gorev.TahminiSureDakika is int dakika && dateBaslangic.EditValue is DateTime baslangic)
            dateBitis.EditValue = baslangic.AddMinutes(dakika);
    }

    private void lookUpGorev_ButtonClick(object sender, ButtonPressedEventArgs e)
    {
        if (e.Button.Kind == ButtonPredefines.Delete)
            lookUpGorev.EditValue = null;
    }

    /// <summary>
    /// Başlangıç değişince öğenin süresi korunarak bitiş de kaydırılır.
    /// </summary>
    private void dateBaslangic_EditValueChanging(object sender, ChangingEventArgs e)
    {
        if (e.OldValue is DateTime eski && e.NewValue is DateTime yeni && dateBitis.EditValue is DateTime bitis && bitis > eski)
            dateBitis.EditValue = yeni + (bitis - eski);
    }

    private static DateTime SonrakiYarimSaat(DateTime zaman)
    {
        var tabani = new DateTime(zaman.Year, zaman.Month, zaman.Day, zaman.Hour, zaman.Minute >= 30 ? 30 : 0, 0);
        return tabani.AddMinutes(30);
    }
}
