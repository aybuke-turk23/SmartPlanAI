using System.Globalization;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using SmartPlan.Business;
using SmartPlan.Business.Models;
using SmartPlan.Entities.Enums;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Rapor;

/// <summary>
/// Haftalık özet: seçilen haftanın görev, takvim ve alışkanlık özeti. Ribbon'daki Rapor sayfasının
/// butonları haftalar arasında gezinmek ve özeti Excel'e ya da PDF'e aktarmak için bu kontrolün metotlarını çağırır.
/// </summary>
public partial class HaftalikOzetControl : XtraUserControl
{
    private const string YapildiIsareti = "X";
    private const string YapilmadiIsareti = "–";

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private DateOnly _haftaBasi = Business.Helpers.SeriHesaplayici.HaftaBasi(DateOnly.FromDateTime(DateTime.Today));
    private HaftalikOzet? _ozet;

    private readonly GridColumn[] _gunSutunlari = new GridColumn[7];
    private GridColumn _colIlerleme = null!;
    private GridColumn _colOran = null!;
    private GridColumn _colSeri = null!;

    public HaftalikOzetControl()
    {
        InitializeComponent();
        GorevSutunlariniOlustur();
        AliskanlikSutunlariniOlustur();
    }

    private static DateOnly BuHaftaninBasi => Business.Helpers.SeriHesaplayici.HaftaBasi(DateOnly.FromDateTime(DateTime.Today));

    public void OncekiHafta() => HaftayaGit(_haftaBasi.AddDays(-7));

    public void SonrakiHafta() => HaftayaGit(_haftaBasi.AddDays(7));

    public void BuHafta() => HaftayaGit(BuHaftaninBasi);

    private void HaftayaGit(DateOnly haftaBasi)
    {
        _haftaBasi = haftaBasi;
        Yenile();
    }

    /// <summary>
    /// Seçili haftanın özetini veritabanından yeniden hesaplar.
    /// </summary>
    public void Yenile()
    {
        HaftalikOzet? ozet = null;

        var okundu = Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            ozet = servisler.Raporlar.GetHaftalikOzet(_haftaBasi);
        });

        if (!okundu || ozet is null)
            return;

        _ozet = ozet;
        Goster(ozet);
    }

    /// <summary>
    /// Gösterilen özeti dışa aktarır: başlık, sayılar, görev ve alışkanlık tabloları.
    /// </summary>
    public void DisaAktar(DosyaBicimi bicim)
    {
        if (_ozet is null)
            Yenile();

        if (_ozet is not HaftalikOzet ozet)
            return;

        var satirlar = new List<string>
        {
            $"Tamamlanan görev: {ozet.TamamlananGorev}    Son tarihi bu hafta olan açık görev: {ozet.AcikGorev}    " +
            $"Kaçırılan: {ozet.KacirilanGorev}    Yeni eklenen: {ozet.EklenenGorev}",
            $"Takvim: {ozet.PlanOgesiSayisi} öğe, {SureMetni(ozet.PlanlananDakika)}    " +
            $"Alışkanlık hedeflerine ulaşma: {OranMetni(ozet.AliskanlikBasariOrani)}",
            $"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}",
        };

        DisaAktarma.Rapor(FindForm(), bicim, "Haftalık Özet – " + AralikMetni(ozet), satirlar,
            [
                new BelgeBolumu($"Haftanın Görevleri ({ozet.Gorevler.Count})", gridGorevler),
                new BelgeBolumu($"Alışkanlıklar ({ozet.Aliskanliklar.Count})", gridAliskanliklar),
            ],
            $"Haftalik_Ozet_{ozet.HaftaBasi:yyyy-MM-dd}", yatay: true);
    }

    private void Goster(HaftalikOzet ozet)
    {
        var buHafta = ozet.HaftaBasi == BuHaftaninBasi;
        lblBaslik.Text = "Haftalık Özet: " + AralikMetni(ozet) + (buHafta ? " (bu hafta)" : string.Empty);

        lblTamamlanan.Text = Kart(ozet.TamamlananGorev.ToString(), "Tamamlanan görev");
        lblAcik.Text = Kart(ozet.AcikGorev.ToString(), "Son tarihi bu hafta, açık");
        lblKacirilan.Text = Kart(ozet.KacirilanGorev.ToString(), "Kaçırılan görev", ozet.KacirilanGorev > 0 ? "Firebrick" : null);
        lblEklenen.Text = Kart(ozet.EklenenGorev.ToString(), "Yeni eklenen görev");
        lblPlan.Text = Kart(SureMetni(ozet.PlanlananDakika), $"Takvimde ({ozet.PlanOgesiSayisi} öğe)");
        lblAliskanlik.Text = Kart(OranMetni(ozet.AliskanlikBasariOrani), "Alışkanlık hedefi");

        grupGorevler.Text = $"Haftanın Görevleri ({ozet.Gorevler.Count}): bu hafta tamamlanan ya da son tarihi bu hafta olan";
        grupAliskanliklar.Text = $"Alışkanlıklar ({ozet.Aliskanliklar.Count})";

        for (var i = 0; i < 7; i++)
        {
            var gun = ozet.HaftaBasi.AddDays(i);
            _gunSutunlari[i].Caption = gun.ToString("ddd d", Turkce);
        }

        gridGorevler.DataSource = ozet.Gorevler;
        gridAliskanliklar.DataSource = ozet.Aliskanliklar;
    }

    private static string Kart(string deger, string aciklama, string? renk = null)
    {
        var sayi = $"<size=+9><b>{deger}</b></size>";

        if (renk is not null)
            sayi = $"<color={renk}>{sayi}</color>";

        return $"{sayi}<br>{aciklama}";
    }

    private static string AralikMetni(HaftalikOzet ozet)
    {
        var bas = ozet.HaftaBasi;
        var son = ozet.HaftaSonu;

        return bas.Month == son.Month
            ? $"{bas.Day} – {son.ToString("d MMMM yyyy", Turkce)}"
            : bas.Year == son.Year
                ? $"{bas.ToString("d MMMM", Turkce)} – {son.ToString("d MMMM yyyy", Turkce)}"
                : $"{bas.ToString("d MMMM yyyy", Turkce)} – {son.ToString("d MMMM yyyy", Turkce)}";
    }

    private static string SureMetni(int dakika) => dakika switch
    {
        0 => "0 sa",
        < 60 => $"{dakika} dk",
        _ when dakika % 60 == 0 => $"{dakika / 60} sa",
        _ => $"{dakika / 60} sa {dakika % 60} dk",
    };

    private static string OranMetni(double? oran) => oran is double o ? "%" + Math.Round(o * 100) : "—";

    private void GorevSutunlariniOlustur()
    {
        Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Baslik), "Başlık", 260);
        Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Kategori), "Kategori", 110);
        Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Oncelik), "Öncelik", 80).ColumnEdit = EnumDuzenleyicisi(gridGorevler, EnumMetinleri.Oncelikler);
        Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Durum), "Durum", 100).ColumnEdit = EnumDuzenleyicisi(gridGorevler, EnumMetinleri.GorevDurumlari);
        TarihSutunu(Sutun(viewGorevler, nameof(HaftalikGorevSatiri.SonTarih), "Son Tarih", 120));
        TarihSutunu(Sutun(viewGorevler, nameof(HaftalikGorevSatiri.TamamlanmaTarihi), "Tamamlanma", 120));
    }

    private void AliskanlikSutunlariniOlustur()
    {
        Sutun(viewAliskanliklar, nameof(HaftalikAliskanlikSatiri.Ad), "Alışkanlık", 200);
        Sutun(viewAliskanliklar, nameof(HaftalikAliskanlikSatiri.Siklik), "Sıklık", 75).ColumnEdit =
            EnumDuzenleyicisi(gridAliskanliklar, EnumMetinleri.Sikliklar);

        for (var i = 0; i < 7; i++)
        {
            var sutun = Sutun(viewAliskanliklar, "Gun" + i, "", 52);
            sutun.UnboundDataType = typeof(string);
            sutun.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            sutun.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            sutun.OptionsColumn.AllowSort = DefaultBoolean.False;
            _gunSutunlari[i] = sutun;
        }

        _colIlerleme = Sutun(viewAliskanliklar, "Ilerleme", "Yapılan / Hedef", 100);
        _colIlerleme.UnboundDataType = typeof(string);
        _colIlerleme.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;

        _colOran = Sutun(viewAliskanliklar, "OranSutunu", "Başarı", 70);
        _colOran.UnboundDataType = typeof(double);
        _colOran.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;

        _colSeri = Sutun(viewAliskanliklar, nameof(HaftalikAliskanlikSatiri.Seri), "Seri", 75);
        _colSeri.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
    }

    private static GridColumn Sutun(GridView view, string alan, string baslik, int genislik)
    {
        var sutun = view.Columns.AddVisible(alan, baslik);
        sutun.Width = genislik;
        return sutun;
    }

    private static void TarihSutunu(GridColumn sutun)
    {
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
    }

    private static RepositoryItemImageComboBox EnumDuzenleyicisi<T>(DevExpress.XtraGrid.GridControl grid, IReadOnlyDictionary<T, string> metinler)
        where T : struct, Enum
    {
        var duzenleyici = new RepositoryItemImageComboBox();
        EnumMetinleri.Doldur(duzenleyici, metinler);
        grid.RepositoryItems.Add(duzenleyici);
        return duzenleyici;
    }

    /// <summary>
    /// Gün sütunları: yapıldıysa X, sayılan ama yapılmamış günlerde çizgi; gelecek günler ve
    /// alışkanlığın başlamadığı günler boş. "Yapılan / Hedef" ve başarı oranı da burada hesaplanır.
    /// </summary>
    private void viewAliskanliklar_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
    {
        if (!e.IsGetData || e.Row is not HaftalikAliskanlikSatiri satir || _ozet is null)
            return;

        var gunIndeksi = Array.IndexOf(_gunSutunlari, e.Column);

        if (gunIndeksi >= 0)
        {
            var gun = _ozet.HaftaBasi.AddDays(gunIndeksi);
            e.Value = satir.Gunler[gunIndeksi] ? YapildiIsareti
                : gun <= DateOnly.FromDateTime(DateTime.Today) ? YapilmadiIsareti
                : string.Empty;
        }
        else if (e.Column == _colIlerleme)
        {
            e.Value = satir.Hedef > 0 ? $"{satir.Yapilan} / {satir.Hedef}" : $"{satir.Yapilan}";
        }
        else if (e.Column == _colOran)
        {
            e.Value = satir.Oran;
        }
    }

    private void viewAliskanliklar_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column == _colOran)
        {
            e.DisplayText = OranMetni(e.Value as double?);
        }
        else if (e.Column == _colSeri && e.Value is int seri)
        {
            var satir = e.ListSourceRowIndex >= 0 && _ozet is not null && e.ListSourceRowIndex < _ozet.Aliskanliklar.Count
                ? _ozet.Aliskanliklar[e.ListSourceRowIndex]
                : null;

            e.DisplayText = seri == 0 ? "—" : $"{seri} {(satir?.Siklik == Siklik.Haftalik ? "hafta" : "gün")}";
        }
    }

    /// <summary>
    /// Kaçırılan görevler kırmızı, kapanmış görevler gri görünür.
    /// </summary>
    private void viewGorevler_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (viewGorevler.GetRow(e.RowHandle) is not HaftalikGorevSatiri satir)
            return;

        if (satir.Kacirildi)
            e.Appearance.ForeColor = Color.Firebrick;
        else if (satir.Durum is GorevDurumu.Tamamlandi or GorevDurumu.IptalEdildi)
            e.Appearance.ForeColor = Color.Gray;
        else
            return;

        e.HighPriority = true;

        // Yazdırırken (PDF) seçili satır vurgulanmaz.
        if (e.RowHandle == viewGorevler.FocusedRowHandle && !DisaAktarma.Yazdiriliyor)
            e.Appearance.BackColor = viewGorevler.PaintAppearance.FocusedRow.BackColor;
    }
}
