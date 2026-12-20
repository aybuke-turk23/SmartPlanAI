using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using SmartPlan.Business;
using SmartPlan.Business.Models;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Aliskanliklar;

/// <summary>
/// Alışkanlık listesi. Ribbon'daki Alışkanlıklar sayfasının butonları bu kontrolün metotlarını çağırır.
/// "Bugün" sütunundaki kutuya tıklamak da bugünkü işareti açıp kapatır.
/// </summary>
public partial class AliskanliklarControl : XtraUserControl
{
    private List<AliskanlikOzeti> _ozetler = [];

    public AliskanliklarControl()
    {
        InitializeComponent();

        var siklikDuzenleyicisi = new RepositoryItemImageComboBox();
        EnumMetinleri.Doldur(siklikDuzenleyicisi, EnumMetinleri.Sikliklar);
        gridControl.RepositoryItems.Add(siklikDuzenleyicisi);
        colSiklik.ColumnEdit = siklikDuzenleyicisi;

        var durumDuzenleyicisi = new RepositoryItemImageComboBox();
        durumDuzenleyicisi.Items.Add(new ImageComboBoxItem("Aktif", true));
        durumDuzenleyicisi.Items.Add(new ImageComboBoxItem("Pasif", false));
        gridControl.RepositoryItems.Add(durumDuzenleyicisi);
        colDurum.ColumnEdit = durumDuzenleyicisi;

        var bugunDuzenleyicisi = new RepositoryItemCheckEdit();
        gridControl.RepositoryItems.Add(bugunDuzenleyicisi);
        colBugun.ColumnEdit = bugunDuzenleyicisi;

        // Bugün sütunu büyük, yuvarlak bir onay işareti olarak görünür; tıklanabilir olduğu belli olur.
        bugunDuzenleyicisi.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.SvgCheckBox1;
        bugunDuzenleyicisi.CheckBoxOptions.SvgImageSize = new Size(20, 20);
        bugunDuzenleyicisi.GlyphAlignment = DevExpress.Utils.HorzAlignment.Center;
        colBugun.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

        Gorunum.Izgara(gridView, "Henüz alışkanlık yok.\n\"Yeni Alışkanlık\" ile takip etmek istediğiniz ilk alışkanlığı ekleyin.");
        gridView.FocusRectStyle = DrawFocusRectStyle.None;
        gridView.RowCellStyle += gridView_RowCellStyle;
        colAd.AppearanceCell.FontStyleDelta = FontStyle.Bold;
        colAd.AppearanceCell.Options.UseFont = true;

        foreach (var sutun in new[] { colHedef, colBuHafta, colSeri })
        {
            sutun.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            sutun.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        }    }

    private AliskanlikOzeti? SeciliOzet => gridView.GetFocusedRow() as AliskanlikOzeti;

    /// <summary>
    /// Liste veritabanından her yeniden yüklendiğinde (ekleme, düzenleme, işaretleme sonrası) tetiklenir.
    /// </summary>
    public event EventHandler? Yenilendi;

    /// <summary>
    /// Listeyi veritabanından yeniden yükler. Verilen Id'ye (yoksa seçili satıra) odaklanır.
    /// </summary>
    public void Yenile(int? odaklanilacakId = null)
    {
        var id = odaklanilacakId ?? SeciliOzet?.Id;

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            _ozetler = servisler.Aliskanliklar.GetOzetler();
            gridControl.DataSource = _ozetler;
        });

        if (id is int seciliId)
        {
            var satir = gridView.LocateByValue(nameof(AliskanlikOzeti.Id), seciliId);
            if (satir >= 0)
                gridView.FocusedRowHandle = satir;
        }

        Yenilendi?.Invoke(this, EventArgs.Empty);
    }

    public void Yeni()
    {
        using var form = new AliskanlikForm();

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile(form.KaydedilenId);
    }

    public void Duzenle()
    {
        if (SeciliOzetYoksaUyar() is not AliskanlikOzeti ozet)
            return;

        Aliskanlik? aliskanlik = null;

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            aliskanlik = servisler.Aliskanliklar.GetById(ozet.Id);
        });

        if (aliskanlik is null)
        {
            Yenile();
            return;
        }

        using var form = new AliskanlikForm(aliskanlik);

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile(form.KaydedilenId);
    }

    public void Sil()
    {
        if (SeciliOzetYoksaUyar() is not AliskanlikOzeti ozet)
            return;

        var cevap = XtraMessageBox.Show(FindForm(),
            $"\"{ozet.Ad}\" alışkanlığı ve tüm geçmiş kayıtları silinsin mi?\n\n" +
            "Geçmişi korumak isterseniz silmek yerine düzenleyip pasife alabilirsiniz.",
            "Alışkanlığı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        if (cevap != DialogResult.Yes)
            return;

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            servisler.Aliskanliklar.Delete(ozet.Id);
        });

        Yenile();
    }

    /// <summary>
    /// Seçili alışkanlığı bugün için yapıldı olarak işaretler.
    /// </summary>
    public void Isaretle()
    {
        if (SeciliOzetYoksaUyar() is not AliskanlikOzeti ozet)
            return;

        if (ozet.BugunYapildi)
        {
            Bilgi("Bu alışkanlık bugün zaten işaretlenmiş.");
            return;
        }

        BugunuDegistir(ozet, yapildi: true);
    }

    /// <summary>
    /// Seçili alışkanlığın bugünkü işaretini kaldırır.
    /// </summary>
    public void IsaretiKaldir()
    {
        if (SeciliOzetYoksaUyar() is not AliskanlikOzeti ozet)
            return;

        if (!ozet.BugunYapildi)
        {
            Bilgi("Bu alışkanlık bugün henüz işaretlenmemiş.");
            return;
        }

        BugunuDegistir(ozet, yapildi: false);
    }

    private void BugunuDegistir(AliskanlikOzeti ozet, bool yapildi)
    {
        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();

            if (yapildi)
                servisler.Aliskanliklar.Isaretle(ozet.Id);
            else
                servisler.Aliskanliklar.IsaretiKaldir(ozet.Id);
        });

        Yenile(ozet.Id);
    }

    /// <summary>
    /// Listeyi ekranda görüldüğü haliyle (arama ve sıralama dahil) Excel'e ya da PDF'e aktarır.
    /// </summary>
    public void DisaAktar(DosyaBicimi bicim)
    {
        if (gridView.DataRowCount == 0)
        {
            Bilgi("Dışa aktarılacak alışkanlık yok.");
            return;
        }

        DisaAktarma.Liste(FindForm(), gridControl, bicim, "Alışkanlıklar", $"Aliskanliklar_{DateTime.Today:yyyy-MM-dd}");
    }

    private AliskanlikOzeti? SeciliOzetYoksaUyar()
    {
        var ozet = SeciliOzet;

        if (ozet is null)
            Bilgi("Lütfen listeden bir alışkanlık seçin.");

        return ozet;
    }

    private void Bilgi(string mesaj) =>
        XtraMessageBox.Show(FindForm(), mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void gridView_RowCellClick(object sender, RowCellClickEventArgs e)
    {
        if (e.Column != colBugun || e.Button != MouseButtons.Left || e.Clicks != 1)
            return;

        if (gridView.GetRow(e.RowHandle) is AliskanlikOzeti ozet)
            BugunuDegistir(ozet, !ozet.BugunYapildi);
    }

    private void gridView_DoubleClick(object sender, EventArgs e)
    {
        var bilgi = gridView.CalcHitInfo(gridControl.PointToClient(MousePosition));

        if (bilgi.InRow && bilgi.Column != colBugun)
            Duzenle();
    }

    /// <summary>
    /// Hedef, bu hafta ve seri sütunlarını okunur metne çevirir; sıralama sayısal değerlerle yapılmaya devam eder.
    /// </summary>
    private void gridView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.ListSourceRowIndex < 0 || e.ListSourceRowIndex >= _ozetler.Count)
            return;

        var ozet = _ozetler[e.ListSourceRowIndex];
        var haftalik = ozet.Siklik == Siklik.Haftalik;

        if (e.Column == colHedef)
            e.DisplayText = haftalik ? $"Haftada {ozet.HaftalikHedef} kez" : "Her gün";
        else if (e.Column == colBuHafta)
            e.DisplayText = haftalik ? $"{ozet.BuHaftaYapilan} / {ozet.HaftalikHedef}" : $"{ozet.BuHaftaYapilan} gün";
        else if (e.Column == colSeri)
            e.DisplayText = ozet.Seri == 0 ? "—" : $"{ozet.Seri} {(haftalik ? "hafta" : "gün")}";
    }

    /// <summary>
    /// Pasif alışkanlıklar gri görünür.
    /// </summary>
    private void gridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is AliskanlikOzeti { AktifMi: false })
        {
            e.Appearance.ForeColor = Gorunum.SolukRenk;
            e.HighPriority = true;

            // Öncelikli renk seçim rengini de ezer; seçili satırın arka planı korunur (yazdırırken değil).
            if (e.RowHandle == gridView.FocusedRowHandle && !DisaAktarma.Yazdiriliyor)
                e.Appearance.BackColor = gridView.PaintAppearance.FocusedRow.BackColor;
        }
    }

    /// <summary>
    /// Süren seriler (aktif alışkanlıklarda) temanın başarı rengiyle ve kalın yazılır.
    /// </summary>
    private void gridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column == colSeri && gridView.GetRow(e.RowHandle) is AliskanlikOzeti { AktifMi: true, Seri: > 0 })
        {
            e.Appearance.ForeColor = Gorunum.BasariRenk;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
    }
}