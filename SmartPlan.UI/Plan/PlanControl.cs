using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
using DevExpress.XtraSplashScreen;
using SmartPlan.Business;
using SmartPlan.Business.YapayZeka;
using SmartPlan.Entities;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Plan;

/// <summary>
/// Takvim görünümünde plan öğeleri. Ribbon'daki Plan sayfasının butonları bu kontrolün metotlarını çağırır.
/// Takvim yalnızca görünen aralığın öğelerini yükler. Ekleme, düzenleme ve silme her zaman
/// <see cref="PlanForm"/> ve iş katmanı üzerinden yapılır; sürükleyip bırakma ve boyutlandırma doğrudan kaydedilir.
/// </summary>
public partial class PlanControl : XtraUserControl
{
    private bool _yukleniyor;
    private bool _planlaniyor;

    public PlanControl()
    {
        InitializeComponent();

        var eslemeler = schedulerDataStorage.Appointments.Mappings;
        eslemeler.AppointmentId = nameof(PlanOgesi.Id);
        eslemeler.Start = nameof(PlanOgesi.Baslangic);
        eslemeler.End = nameof(PlanOgesi.Bitis);
        eslemeler.Subject = nameof(PlanOgesi.Baslik);
        eslemeler.Description = nameof(PlanOgesi.Notlar);

        schedulerControl.OptionsView.FirstDayOfWeek = DevExpress.XtraScheduler.FirstDayOfWeek.Monday;
        schedulerControl.OptionsCustomization.AllowInplaceEditor = UsedAppointmentType.None;
        schedulerControl.DayView.TopRowTime = TimeSpan.FromHours(8);
        schedulerControl.FullWeekView.TopRowTime = TimeSpan.FromHours(8);
        schedulerControl.AppointmentViewInfoCustomizing += schedulerControl_AppointmentViewInfoCustomizing;

        // Plan öğelerinde gün boyu etkinlik yoktur; o şerit takvimde boş yer kaplamasın.
        schedulerControl.DayView.ShowAllDayArea = false;
        schedulerControl.FullWeekView.ShowAllDayArea = false;
    }

    /// <summary>
    /// Takvim öğeleri bağlı oldukları görevin önceliğine göre renklenir (acil kırmızı, yüksek turuncu,
    /// orta mavi, düşük yeşil); kapanmış görevler soluk, görevsiz öğeler (mola, toplantı) nötr görünür.
    /// Renkler temadan alınıp açık bir tonla zemine karıştırılır; metin her zaman okunur kalır.
    /// </summary>
    private void schedulerControl_AppointmentViewInfoCustomizing(object sender, AppointmentViewInfoCustomizingEventArgs e)
    {
        if (e.ViewInfo.Appointment.GetSourceObject(schedulerDataStorage) is not PlanOgesi oge)
            return;

        var renk = oge.Gorev switch
        {
            null => Gorunum.SolukRenk,
            { Durum: Entities.Enums.GorevDurumu.Tamamlandi or Entities.Enums.GorevDurumu.IptalEdildi } => Gorunum.SolukRenk,
            { Oncelik: Entities.Enums.Oncelik.Acil } => Gorunum.KritikRenk,
            { Oncelik: Entities.Enums.Oncelik.Yuksek } => Gorunum.UyariRenk,
            { Oncelik: Entities.Enums.Oncelik.Orta } => Gorunum.VurguRenk,
            _ => Gorunum.BasariRenk,
        };

        var zemin = DevExpress.LookAndFeel.LookAndFeelHelper.GetSystemColor(DevExpress.LookAndFeel.UserLookAndFeel.Default, SystemColors.Window);
        var oran = oge.Gorev is null ? 0.16 : 0.26;
        e.ViewInfo.Appearance.BackColor = Color.FromArgb(
            (int)(zemin.R + (renk.R - zemin.R) * oran),
            (int)(zemin.G + (renk.G - zemin.G) * oran),
            (int)(zemin.B + (renk.B - zemin.B) * oran));
        e.ViewInfo.Appearance.BorderColor = renk;
    }
    private PlanOgesi? SeciliOge =>
        schedulerControl.SelectedAppointments.Count > 0
            ? schedulerControl.SelectedAppointments[0].GetSourceObject(schedulerDataStorage) as PlanOgesi
            : null;

    /// <summary>
    /// Görünen aralığın öğelerini veritabanından yeniden yükler. Verilen Id'deki (yoksa seçili) öğeyi seçer.
    /// </summary>
    public void Yenile(int? secilecekId = null)
    {
        var id = secilecekId ?? SeciliOge?.Id;
        var aralik = schedulerControl.ActiveView.GetVisibleIntervals();
        List<PlanOgesi> ogeler = [];

        var yuklendi = Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            ogeler = servisler.Plan.GetAralik(aralik.Start, aralik.End);
        });

        if (!yuklendi)
            return;

        _yukleniyor = true;
        try
        {
            schedulerDataStorage.Appointments.DataSource = new BindingList<PlanOgesi>(ogeler);
        }
        finally
        {
            _yukleniyor = false;
        }

        if (id is int seciliId &&
            schedulerDataStorage.Appointments.Items.FirstOrDefault(a => Equals(a.Id, seciliId)) is Appointment randevu)
        {
            schedulerControl.ActiveView.SelectAppointment(randevu);
        }
    }

    public void Yeni()
    {
        var secili = schedulerControl.SelectedInterval;
        FormuAc(null, secili.Start, secili.End, secili.AllDay || secili.Duration >= TimeSpan.FromDays(1));
    }

    public void Duzenle()
    {
        if (SeciliOgeYoksaUyar() is PlanOgesi oge)
            Duzenle(oge.Id);
    }

    public void Sil()
    {
        if (SeciliOgeYoksaUyar() is PlanOgesi oge)
            Sil(oge.Id, oge.Baslik);
    }

    public void GunGorunumu() => schedulerControl.ActiveViewType = SchedulerViewType.Day;

    public void HaftaGorunumu() => schedulerControl.ActiveViewType = SchedulerViewType.FullWeek;

    public void AyGorunumu() => schedulerControl.ActiveViewType = SchedulerViewType.Month;

    public void Bugun() => schedulerControl.GoToToday();

    /// <summary>
    /// Takvimde seçili gün (geçmişse bugün) için yapay zekadan plan önerisi alır, önizleme penceresinde gösterir
    /// ve kullanıcının onayladığı öğeleri takvime ekler.
    /// </summary>
    public Task GunumuPlanla() => _planlaniyor ? Task.CompletedTask : PlanlaAsync(SeciliGun(), anlatim: null);

    /// <summary>
    /// Kullanıcı gününü sesle (ya da yazarak) anlatır; anlatım ve açık görevlerden plan önerisi alınır.
    /// </summary>
    public async Task SesleePlanla()
    {
        if (_planlaniyor)
            return;

        using var form = new SesliPlanForm(SeciliGun());

        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        await PlanlaAsync(form.Gun, form.Anlatim);
    }

    /// <summary>Takvimde seçili gün; geçmiş bir gün seçiliyse bugün.</summary>
    private DateOnly SeciliGun()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var gun = DateOnly.FromDateTime(schedulerControl.SelectedInterval.Start);
        return gun < bugun ? bugun : gun;
    }

    private async Task PlanlaAsync(DateOnly gun, string? anlatim)
    {
        if (_planlaniyor)
            return;

        List<Gorev> gorevler = [];
        List<PlanOgesi> mevcutPlanlar = [];

        var okundu = Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            gorevler = servisler.Gorevler.GetAll();
            mevcutPlanlar = servisler.Plan.GetGun(gun);
        });

        if (!okundu)
            return;

        GunPlaniOnerisi? oneri = null;
        _planlaniyor = true;

        try
        {
            await Hata.YakalaAsync(FindForm(), async () =>
            {
                // Veritabanı bağlantısı istek sürerken açık tutulmaz; yalnızca okunan veriler gönderilir.
                var bekleme = SplashScreenManager.ShowOverlayForm(this);

                try
                {
                    oneri = await new GunPlanlayici().OneriAlAsync(gun, gorevler, mevcutPlanlar, anlatim: anlatim);
                }
                finally
                {
                    SplashScreenManager.CloseOverlayForm(bekleme);
                }
            });
        }
        finally
        {
            _planlaniyor = false;
        }

        if (oneri is null)
            return;

        if (oneri.Oneriler.Count == 0)
        {
            XtraMessageBox.Show(FindForm(),
                "Yapay zeka bu gün için uygun bir öneri üretemedi. Günün boş saatleri dolu olabilir; başka bir gün deneyin.",
                anlatim is null ? "Günümü Planla" : "Sesle Planla", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new GunPlaniForm(oneri);

        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        schedulerControl.Start = gun.ToDateTime(TimeOnly.MinValue);
        Yenile();
    }

    private void Duzenle(int id)
    {
        PlanOgesi? oge = null;

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            oge = servisler.Plan.GetById(id);
        });

        if (oge is null)
        {
            Yenile();
            return;
        }

        FormuAc(oge, null, null, gunBoyu: false);
    }

    /// <param name="gunBoyu">Seçim saat içermiyorsa (ay görünümü gibi) öğe o gün sabah 09:00'a önerilir.</param>
    private void FormuAc(PlanOgesi? oge, DateTime? baslangic, DateTime? bitis, bool gunBoyu)
    {
        if (gunBoyu && baslangic is DateTime gun)
        {
            baslangic = gun.Date.AddHours(9);
            bitis = baslangic.Value.AddHours(1);
        }

        using var form = new PlanForm(oge, baslangic, bitis);

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile(form.KaydedilenId);
    }

    private void Sil(int id, string baslik)
    {
        var cevap = XtraMessageBox.Show(FindForm(), $"\"{baslik}\" planı silinsin mi?", "Planı Sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        if (cevap != DialogResult.Yes)
            return;

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            servisler.Plan.Delete(id);
        });

        Yenile();
    }

    private PlanOgesi? SeciliOgeYoksaUyar()
    {
        var oge = SeciliOge;

        if (oge is null)
            XtraMessageBox.Show(FindForm(), "Lütfen takvimden bir plan seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        return oge;
    }

    /// <summary>
    /// Takvimin kendi düzenleme penceresi yerine <see cref="PlanForm"/> açılır (çift tıklama, Enter, menü).
    /// </summary>
    private void schedulerControl_EditAppointmentFormShowing(object sender, AppointmentFormEventArgs e)
    {
        e.Handled = true;

        if (e.Appointment.GetSourceObject(schedulerDataStorage) is PlanOgesi oge)
            Duzenle(oge.Id);
        else
            FormuAc(null, e.Appointment.Start, e.Appointment.End, e.Appointment.AllDay);
    }

    /// <summary>
    /// Takvimin kendi başına öğe eklemesine izin verilmez (ör. Ctrl ile sürükleyip kopyalama);
    /// yeni öğeler yalnızca form üzerinden eklenir.
    /// </summary>
    private void schedulerDataStorage_AppointmentInserting(object sender, PersistentObjectCancelEventArgs e)
    {
        if (!_yukleniyor)
            e.Cancel = true;
    }

    /// <summary>
    /// Delete tuşu ya da menüyle silme: takvimin silmesi durdurulur, onay sorulup iş katmanıyla silinir.
    /// </summary>
    private void schedulerDataStorage_AppointmentDeleting(object sender, PersistentObjectCancelEventArgs e)
    {
        if (_yukleniyor)
            return;

        e.Cancel = true;

        if (e.Object is Appointment randevu && randevu.GetSourceObject(schedulerDataStorage) is PlanOgesi oge)
            BeginInvoke(() => Sil(oge.Id, oge.Baslik));
    }

    /// <summary>
    /// Sürükleyip bırakma ya da boyutlandırma ile değişen öğeler kaydedilir. Kayıt başarısız olursa takvim eski haline döner.
    /// </summary>
    private void schedulerDataStorage_AppointmentsChanged(object sender, PersistentObjectsEventArgs e)
    {
        if (_yukleniyor)
            return;

        var degisenler = e.Objects.OfType<Appointment>()
            .Select(a => a.GetSourceObject(schedulerDataStorage))
            .OfType<PlanOgesi>()
            .Select(Kopya)
            .ToList();

        if (degisenler.Count == 0)
            return;

        var kaydedildi = Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();

            foreach (var oge in degisenler)
                servisler.Plan.Update(oge);
        });

        if (!kaydedildi)
            BeginInvoke(() => Yenile());
    }

    /// <summary>
    /// Takvimin gösterdiği aralık değişince (ileri/geri, görünüm değişimi) o aralığın öğeleri yüklenir.
    /// </summary>
    private void schedulerControl_VisibleIntervalChanged(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            Yenile();
    }

    /// <summary>
    /// Plan öğelerinde tekrar ve gün boyu etkinlik yoktur; bu menü seçenekleri kaldırılır.
    /// </summary>
    private void schedulerControl_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
    {
        e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewRecurringAppointment);
        e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewRecurringEvent);
        e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewAllDayEvent);
    }

    /// <summary>
    /// Kaydetmek için yalnızca öğenin kendi alanlarını taşıyan kopya; görev ilişkisi EF tarafından yeniden yazılmasın diye.
    /// </summary>
    private static PlanOgesi Kopya(PlanOgesi oge) => new()
    {
        Id = oge.Id,
        OlusturmaTarihi = oge.OlusturmaTarihi,
        GuncellemeTarihi = oge.GuncellemeTarihi,
        Baslik = oge.Baslik,
        Baslangic = oge.Baslangic,
        Bitis = oge.Bitis,
        Notlar = oge.Notlar,
        GorevId = oge.GorevId,
    };
}
