using DevExpress.XtraEditors;
using SmartPlan.Business;
using SmartPlan.Business.YapayZeka;
using SmartPlan.Entities;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Plan;

/// <summary>
/// Yapay zekanın gün planı önerisini gösterir. Kullanıcı istediği öğeleri işaretler;
/// "Takvime Ekle" ile yalnızca işaretlenenler plan öğesi olarak kaydedilir.
/// </summary>
public partial class GunPlaniForm : XtraForm
{
    private readonly List<OneriSatiri> _satirlar;

    public GunPlaniForm(GunPlaniOnerisi oneri)
    {
        InitializeComponent();
        Gorunum.Diyalog(this, btnEkle);

        Text = $"Günümü Planla – {oneri.Gun.ToDateTime(TimeOnly.MinValue):dd MMMM yyyy, dddd}";

        var bilgi = string.IsNullOrWhiteSpace(oneri.Ozet) ? "Yapay zekanın önerisi aşağıda." : oneri.Ozet;

        if (oneri.ElenenSayisi > 0)
            bilgi += $"\n({oneri.ElenenSayisi} öneri geçersiz saat ya da mevcut planlarla çakışma nedeniyle çıkarıldı.)";

        lblOzet.Text = bilgi + "\nTakvime eklemek istemediklerinizin işaretini kaldırın.";

        _satirlar = oneri.Oneriler.Select(o => new OneriSatiri(o)).ToList();
        gridControl.DataSource = _satirlar;
    }

    /// <summary>
    /// Takvime eklenen öğe sayısı.
    /// </summary>
    public int EklenenSayisi { get; private set; }

    private void btnEkle_Click(object sender, EventArgs e)
    {
        gridView.CloseEditor();
        gridView.UpdateCurrentRow();

        var secilenler = _satirlar.Where(s => s.Secili).ToList();

        if (secilenler.Count == 0)
        {
            XtraMessageBox.Show(this, "Takvime eklenecek bir öneri seçmediniz.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var eklenen = 0;

        Hata.Yakala(this, () =>
        {
            using var servisler = new SmartPlanServisleri();

            foreach (var satir in secilenler)
            {
                servisler.Plan.Add(new PlanOgesi
                {
                    Baslik = satir.Baslik,
                    Baslangic = satir.Oneri.Baslangic,
                    Bitis = satir.Oneri.Bitis,
                    GorevId = satir.Oneri.GorevId,
                    Notlar = satir.Gerekce,
                });

                eklenen++;
            }
        });

        EklenenSayisi = eklenen;

        // Bir kısmı eklendikten sonra hata olduysa da pencere kapanır, takvim eklenenleri gösterir.
        if (eklenen > 0)
            DialogResult = DialogResult.OK;
    }

    private void btnTumu_Click(object sender, EventArgs e) => HepsiniIsaretle(true);

    private void btnHicbiri_Click(object sender, EventArgs e) => HepsiniIsaretle(false);

    private void HepsiniIsaretle(bool secili)
    {
        gridView.CloseEditor();

        foreach (var satir in _satirlar)
            satir.Secili = secili;

        gridView.RefreshData();
    }

    /// <summary>
    /// Grid satırı: öneri ve kullanıcının "ekle" seçimi.
    /// </summary>
    internal sealed class OneriSatiri(PlanOnerisi oneri)
    {
        public PlanOnerisi Oneri { get; } = oneri;

        public bool Secili { get; set; } = true;

        public string Saat => $"{Oneri.Baslangic:HH:mm} – {Oneri.Bitis:HH:mm}";

        public string Baslik => Oneri.Baslik;

        public string Gorev => Oneri.GorevBasligi ?? "—";

        public string? Gerekce => Oneri.Gerekce;
    }
}
