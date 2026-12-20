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
    private GridColumn _colSonTarih = null!;

    public HaftalikOzetControl()
    {
        InitializeComponent();
        GorevSutunlariniOlustur();
        AliskanlikSutunlariniOlustur();
        GorunumuHazirla();
    }

    private void GorunumuHazirla()
    {
        kartTamamlanan.Ikon = Gorunum.Ikon("icon builder/actions_checkcircled");
        kartAcik.Ikon = Gorunum.Ikon("outlook inspired/task");
        kartKacirilan.Ikon = Gorunum.Ikon("icon builder/actions_flag");
        kartEklenen.Ikon = Gorunum.Ikon("icon builder/actions_addcircled");
        kartPlan.Ikon = Gorunum.Ikon("icon builder/actions_clock");
        kartAliskanlik.Ikon = Gorunum.Ikon("icon builder/actions_rating");

        Gorunum.Izgara(viewGorevler, "Bu hafta tamamlanan ya da son tarihi bu hafta olan görev yok.");
        Gorunum.Izgara(viewAliskanliklar, "Takip edilen alışkanlık yok.");

        foreach (var view in new[] { viewGorevler, viewAliskanliklar })
            view.FocusRectStyle = DrawFocusRectStyle.None;

        viewAliskanliklar.CustomDrawCell += viewAliskanliklar_CustomDrawCell;
        viewGorevler.RowCellStyle += viewGorevler_RowCellStyle;

        // Izgaralar kartların altında ezilmesin: alan yetmezse sayfa kaydırılır.
        foreach (var (oge, yukseklik) in new[] { (lciGorevler, 200), (lciAliskanliklar, 200) })
        {
            oge.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            oge.MinSize = new Size(200, yukseklik);
            oge.MaxSize = Size.Empty;
        }

        foreach (var view in new[] { viewGorevler, viewAliskanliklar })
            view.RowHeight = 30;    }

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

        Kart(kartTamamlanan, ozet.TamamlananGorev.ToString(), "Tamamlanan görev", Gorunum.BasariRenk);
        Kart(kartAcik, ozet.AcikGorev.ToString(), "Son tarihi bu hafta, açık", Gorunum.VurguRenk);
        Kart(kartKacirilan, ozet.KacirilanGorev.ToString(), "Kaçırılan görev",
            ozet.KacirilanGorev > 0 ? Gorunum.KritikRenk : Gorunum.SolukRenk, vurgulu: ozet.KacirilanGorev > 0);
        Kart(kartEklenen, ozet.EklenenGorev.ToString(), "Yeni eklenen görev", Gorunum.VurguRenk);
        Kart(kartPlan, SureMetni(ozet.PlanlananDakika), $"Takvimde planlı ({ozet.PlanOgesiSayisi} öğe)", Gorunum.UyariRenk);
        Kart(kartAliskanlik, OranMetni(ozet.AliskanlikBasariOrani), "Alışkanlık hedefine ulaşma", Gorunum.BasariRenk);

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

    private static void Kart(OzetKarti kart, string deger, string aciklama, Color vurgu, bool vurgulu = false)
    {
        kart.Deger = deger;
        kart.Aciklama = aciklama;
        kart.Vurgu = vurgu;
        kart.DegerVurgulu = vurgulu;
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
        var baslik = Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Baslik), "Başlık", 260);
        baslik.AppearanceCell.FontStyleDelta = FontStyle.Bold;
        baslik.AppearanceCell.Options.UseFont = true;
        Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Kategori), "Kategori", 110);
        Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Oncelik), "Öncelik", 80).ColumnEdit =
            EnumDuzenleyicisi(gridGorevler, EnumMetinleri.Oncelikler, EnumMetinleri.OncelikIkonlari);
        Sutun(viewGorevler, nameof(HaftalikGorevSatiri.Durum), "Durum", 100).ColumnEdit =
            EnumDuzenleyicisi(gridGorevler, EnumMetinleri.GorevDurumlari, EnumMetinleri.GorevDurumuIkonlari);
        _colSonTarih = Sutun(viewGorevler, nameof(HaftalikGorevSatiri.SonTarih), "Son Tarih", 120);
        TarihSutunu(_colSonTarih);
        TarihSutunu(Sutun(viewGorevler, nameof(HaftalikGorevSatiri.TamamlanmaTarihi), "Tamamlanma", 120));
    }

    private void AliskanlikSutunlariniOlustur()
    {
        Sutun(viewAliskanliklar, nameof(HaftalikAliskanlikSatiri.Ad), "Alışkanlık", 200);
        Sutun(viewAliskanliklar, nameof(HaftalikAliskanlikSatiri.Siklik), "Sıklık", 75).ColumnEdit =
            EnumDuzenleyicisi(gridAliskanliklar, EnumMetinleri.Sikliklar, null);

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

    private static RepositoryItemImageComboBox EnumDuzenleyicisi<T>(DevExpress.XtraGrid.GridControl grid, IReadOnlyDictionary<T, string> metinler,
        IReadOnlyDictionary<T, string>? ikonlar)
        where T : struct, Enum
    {
        var duzenleyici = new RepositoryItemImageComboBox();
        EnumMetinleri.Doldur(duzenleyici, metinler, ikonlar);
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
    /// Kapanmış görevler soluk görünür; kaçırılan görevlerde son tarih hücresi kırmızı ve kalındır
    /// (<see cref="viewGorevler_RowCellStyle"/>).
    /// </summary>
    private void viewGorevler_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (viewGorevler.GetRow(e.RowHandle) is not HaftalikGorevSatiri { Durum: GorevDurumu.Tamamlandi or GorevDurumu.IptalEdildi })
            return;

        e.Appearance.ForeColor = Gorunum.SolukRenk;
        e.HighPriority = true;

        // Yazdırırken (PDF) seçili satır vurgulanmaz.
        if (e.RowHandle == viewGorevler.FocusedRowHandle && !DisaAktarma.Yazdiriliyor)
            e.Appearance.BackColor = viewGorevler.PaintAppearance.FocusedRow.BackColor;
    }

    /// <summary>
    /// Ekranda gün hücreleri yuvarlak işaretlerle (yapıldı: dolu yeşil, yapılmadı: boş daire),
    /// başarı oranı da küçük bir ilerleme çubuğuyla çizilir. Dışa aktarmada hücrelerin metni (X, –, %) kullanılır.
    /// </summary>
    private void viewAliskanliklar_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (DisaAktarma.Yazdiriliyor)
            return;

        // DirectX çiziminde yalnızca GraphicsCache yöntemleri çalışır; Graphics'e doğrudan çizilmez.
        var cache = e.Cache;
        var olcek = DeviceDpi / 96f;

        if (Array.IndexOf(_gunSutunlari, e.Column) >= 0)
        {
            var deger = e.CellValue as string;

            if (string.IsNullOrEmpty(deger))
                return;

            cache.FillRectangle(e.Appearance.GetBackBrush(cache), e.Bounds);

            var cap = (int)(18 * olcek);
            var daire = new Rectangle(e.Bounds.X + (e.Bounds.Width - cap) / 2, e.Bounds.Y + (e.Bounds.Height - cap) / 2, cap, cap);

            if (deger == YapildiIsareti)
            {
                cache.FillEllipse(daire.X, daire.Y, daire.Width, daire.Height, Gorunum.BasariRenk);
                var tik = cache.GetPen(Color.White, Math.Max(2, (int)(2 * olcek)));
                cache.DrawLine(tik, new Point(daire.X + cap * 28 / 100, daire.Y + cap * 52 / 100), new Point(daire.X + cap * 44 / 100, daire.Y + cap * 68 / 100));
                cache.DrawLine(tik, new Point(daire.X + cap * 44 / 100, daire.Y + cap * 68 / 100), new Point(daire.X + cap * 73 / 100, daire.Y + cap * 36 / 100));
            }
            else
            {
                cache.DrawEllipse(cache.GetPen(Color.FromArgb(150, Gorunum.SolukRenk), Math.Max(1, (int)(1.5f * olcek))), Rectangle.Inflate(daire, -1, -1));
            }

            e.Handled = true;
        }
        else if (e.Column == _colOran && e.CellValue is double oran)
        {
            cache.FillRectangle(e.Appearance.GetBackBrush(cache), e.Bounds);

            var renk = oran >= 0.8 ? Gorunum.BasariRenk : oran >= 0.5 ? Gorunum.UyariRenk : Gorunum.KritikRenk;
            var icAlan = Rectangle.Inflate(e.Bounds, -(int)(8 * olcek), 0);
            var metinGenisligi = (int)(40 * olcek);
            var cubukYuksekligi = (int)(6 * olcek);
            var cubuk = new Rectangle(icAlan.X, icAlan.Y + (icAlan.Height - cubukYuksekligi) / 2,
                Math.Max(0, icAlan.Width - metinGenisligi), cubukYuksekligi);

            cache.FillRectangle(Color.FromArgb(45, Gorunum.SolukRenk), cubuk);
            cache.FillRectangle(renk, cubuk with { Width = (int)(cubuk.Width * Math.Clamp(oran, 0, 1)) });

            var metin = new Rectangle(cubuk.Right, icAlan.Y, metinGenisligi, icAlan.Height);
            e.Appearance.DrawString(cache, e.DisplayText, metin, new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center });
            e.Handled = true;
        }
    }

    private void viewGorevler_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column == _colSonTarih && viewGorevler.GetRow(e.RowHandle) is HaftalikGorevSatiri { Kacirildi: true })
        {
            e.Appearance.ForeColor = Gorunum.KritikRenk;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
    }
}