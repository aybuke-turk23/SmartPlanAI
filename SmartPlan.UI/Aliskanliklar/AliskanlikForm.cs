using DevExpress.XtraEditors;
using SmartPlan.Business;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Aliskanliklar;

/// <summary>
/// Alışkanlık ekleme ve düzenleme penceresi. Kaydet'e basıldığında alışkanlığı kendisi kaydeder;
/// bir iş kuralı ihlal edilirse uyarı gösterir ve açık kalır.
/// </summary>
public partial class AliskanlikForm : XtraForm
{
    private readonly Aliskanlik? _duzenlenen;

    /// <param name="aliskanlik">Düzenlenecek alışkanlık; yeni alışkanlık için null.</param>
    public AliskanlikForm(Aliskanlik? aliskanlik = null)
    {
        InitializeComponent();
        Gorunum.Diyalog(this, btnKaydet);

        _duzenlenen = aliskanlik;
        Text = aliskanlik is null ? "Yeni Alışkanlık" : "Alışkanlığı Düzenle";

        EnumMetinleri.Doldur(cmbSiklik.Properties, EnumMetinleri.Sikliklar);

        Doldur(aliskanlik ?? new Aliskanlik());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        txtAd.Focus();
    }

    /// <summary>
    /// Kaydedilen alışkanlığın Id'si; liste yenilenince bu satıra odaklanmak için.
    /// </summary>
    public int KaydedilenId { get; private set; }

    private void Doldur(Aliskanlik aliskanlik)
    {
        txtAd.Text = aliskanlik.Ad;
        cmbSiklik.EditValue = aliskanlik.Siklik;
        spinHedef.Value = aliskanlik.HaftalikHedef;
        dateBaslangic.EditValue = aliskanlik.BaslangicTarihi.ToDateTime(TimeOnly.MinValue);
        chkAktif.Checked = aliskanlik.AktifMi;
        memoAciklama.Text = aliskanlik.Aciklama;

        HedefAlaniniGuncelle();
    }

    /// <summary>
    /// Formdaki değerlerden yeni bir alışkanlık nesnesi oluşturur. Düzenlenen nesne değiştirilmez,
    /// böylece iptal edilen ya da hatalı bir düzenleme listedeki kaydı bozmaz.
    /// </summary>
    private Aliskanlik Oku() => new()
    {
        Id = _duzenlenen?.Id ?? 0,
        OlusturmaTarihi = _duzenlenen?.OlusturmaTarihi ?? DateTime.Now,
        GuncellemeTarihi = _duzenlenen?.GuncellemeTarihi,
        Ad = txtAd.Text,
        Aciklama = string.IsNullOrWhiteSpace(memoAciklama.Text) ? null : memoAciklama.Text.Trim(),
        Siklik = SeciliSiklik,
        HaftalikHedef = (int)spinHedef.Value,
        BaslangicTarihi = DateOnly.FromDateTime(dateBaslangic.EditValue as DateTime? ?? DateTime.Today),
        AktifMi = chkAktif.Checked,
    };

    private Siklik SeciliSiklik => cmbSiklik.EditValue is Siklik siklik ? siklik : Siklik.Gunluk;

    /// <summary>
    /// Haftalık hedef yalnızca haftalık alışkanlıklarda anlamlıdır.
    /// </summary>
    private void HedefAlaniniGuncelle()
    {
        var haftalik = SeciliSiklik == Siklik.Haftalik;

        spinHedef.Enabled = haftalik;

        if (!haftalik)
            spinHedef.Value = 1;
    }

    private void cmbSiklik_EditValueChanged(object sender, EventArgs e) => HedefAlaniniGuncelle();

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var aliskanlik = Oku();

        var kaydedildi = Hata.Yakala(this, () =>
        {
            using var servisler = new SmartPlanServisleri();

            if (aliskanlik.Id == 0)
                servisler.Aliskanliklar.Add(aliskanlik);
            else
                servisler.Aliskanliklar.Update(aliskanlik);
        });

        if (kaydedildi)
        {
            KaydedilenId = aliskanlik.Id;
            DialogResult = DialogResult.OK;
        }
    }
}
