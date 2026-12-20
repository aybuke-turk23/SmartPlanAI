using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SmartPlan.Business;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Gorevler;

/// <summary>
/// Görev ekleme ve düzenleme penceresi. Kaydet'e basıldığında görevi kendisi kaydeder;
/// bir iş kuralı ihlal edilirse uyarı gösterir ve açık kalır.
/// </summary>
public partial class GorevForm : XtraForm
{
    private const string TarihBicimi = "dd.MM.yyyy HH:mm";

    private readonly Gorev? _duzenlenen;

    /// <param name="gorev">
    /// Düzenlenecek görev; yeni görev için null. Kaydedilmemiş bir görev (Id = 0) verilirse
    /// form onun değerleriyle dolu olarak yeni görev ekler (ör. doğal dille oluşturulan taslak).
    /// </param>
    public GorevForm(Gorev? gorev = null)
    {
        InitializeComponent();
        Gorunum.Diyalog(this, btnKaydet);

        _duzenlenen = gorev;
        Text = gorev is null || gorev.Id == 0 ? "Yeni Görev" : "Görevi Düzenle";

        EnumMetinleri.Doldur(cmbOncelik.Properties, EnumMetinleri.Oncelikler, EnumMetinleri.OncelikIkonlari);
        EnumMetinleri.Doldur(cmbDurum.Properties, EnumMetinleri.GorevDurumlari, EnumMetinleri.GorevDurumuIkonlari);

        dateSonTarih.Properties.MaskSettings.Set("mask", TarihBicimi);
        dateSonTarih.Properties.UseMaskAsDisplayFormat = true;

        Doldur(gorev ?? new Gorev());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        Hata.Yakala(this, () =>
        {
            using var servisler = new SmartPlanServisleri();
            lookUpKategori.Properties.DataSource = servisler.Kategoriler.GetAll();
        });

        txtBaslik.Focus();
    }

    private void Doldur(Gorev gorev)
    {
        txtBaslik.Text = gorev.Baslik;
        lookUpKategori.EditValue = gorev.KategoriId;
        cmbOncelik.EditValue = gorev.Oncelik;
        cmbDurum.EditValue = gorev.Durum;
        dateSonTarih.EditValue = gorev.SonTarih;
        spinSure.Value = gorev.TahminiSureDakika ?? 0;
        memoAciklama.Text = gorev.Aciklama;
    }

    /// <summary>
    /// Formdaki değerlerden yeni bir görev nesnesi oluşturur. Düzenlenen nesne değiştirilmez,
    /// böylece iptal edilen ya da hatalı bir düzenleme listedeki kaydı bozmaz.
    /// </summary>
    private Gorev Oku() => new()
    {
        Id = _duzenlenen?.Id ?? 0,
        OlusturmaTarihi = _duzenlenen?.OlusturmaTarihi ?? DateTime.Now,
        GuncellemeTarihi = _duzenlenen?.GuncellemeTarihi,
        TamamlanmaTarihi = _duzenlenen?.TamamlanmaTarihi,
        Baslik = txtBaslik.Text,
        Aciklama = string.IsNullOrWhiteSpace(memoAciklama.Text) ? null : memoAciklama.Text.Trim(),
        KategoriId = lookUpKategori.EditValue as int?,
        Oncelik = cmbOncelik.EditValue is Oncelik oncelik ? oncelik : Oncelik.Orta,
        Durum = cmbDurum.EditValue is GorevDurumu durum ? durum : GorevDurumu.Yapilacak,
        SonTarih = dateSonTarih.EditValue as DateTime?,
        TahminiSureDakika = spinSure.Value > 0 ? (int)spinSure.Value : null,
    };

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var gorev = Oku();

        var kaydedildi = Hata.Yakala(this, () =>
        {
            using var servisler = new SmartPlanServisleri();

            if (gorev.Id == 0)
                servisler.Gorevler.Add(gorev);
            else
                servisler.Gorevler.Update(gorev);
        });

        if (kaydedildi)
        {
            KaydedilenId = gorev.Id;
            DialogResult = DialogResult.OK;
        }
    }

    /// <summary>
    /// Kaydedilen görevin Id'si; liste yenilenince bu satıra odaklanmak için.
    /// </summary>
    public int KaydedilenId { get; private set; }

    private void lookUpKategori_ButtonClick(object sender, ButtonPressedEventArgs e)
    {
        if (e.Button.Kind == ButtonPredefines.Delete)
            lookUpKategori.EditValue = null;
    }
}
