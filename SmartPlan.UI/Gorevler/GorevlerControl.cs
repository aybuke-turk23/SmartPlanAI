using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using SmartPlan.Business;
using SmartPlan.Entities;
using SmartPlan.Entities.Enums;
using SmartPlan.UI.Yardimcilar;

namespace SmartPlan.UI.Gorevler;

/// <summary>
/// Görev listesi. Ribbon'daki Görevler sayfasının butonları bu kontrolün metotlarını çağırır.
/// </summary>
public partial class GorevlerControl : XtraUserControl
{
    public GorevlerControl()
    {
        InitializeComponent();

        colOncelik.ColumnEdit = EnumDuzenleyicisi(EnumMetinleri.Oncelikler);
        colDurum.ColumnEdit = EnumDuzenleyicisi(EnumMetinleri.GorevDurumlari);
    }

    private Gorev? SeciliGorev => gridView.GetFocusedRow() as Gorev;

    /// <summary>
    /// Listeyi veritabanından yeniden yükler. Verilen Id'ye (yoksa seçili satıra) odaklanır.
    /// </summary>
    public void Yenile(int? odaklanilacakId = null)
    {
        var id = odaklanilacakId ?? SeciliGorev?.Id;

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            gridControl.DataSource = servisler.Gorevler.GetAll();
        });

        if (id is int seciliId)
        {
            var satir = gridView.LocateByValue(nameof(Gorev.Id), seciliId);
            if (satir >= 0)
                gridView.FocusedRowHandle = satir;
        }
    }

    public void Yeni()
    {
        using var form = new GorevForm();

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile(form.KaydedilenId);
    }

    /// <summary>
    /// Görevi serbest metinden yapay zekayla oluşturur; taslak kaydedilmeden önce görev formunda gösterilir.
    /// </summary>
    public void DogalDilleEkle()
    {
        Gorev? taslak;

        using (var dogalDil = new DogalDilGorevForm())
        {
            if (dogalDil.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            taslak = dogalDil.Taslak;
        }

        if (taslak is null)
            return;

        using var form = new GorevForm(taslak);

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile(form.KaydedilenId);
    }

    public void Duzenle()
    {
        if (SeciliGorevYoksaUyar() is not Gorev gorev)
            return;

        using var form = new GorevForm(gorev);

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            Yenile(form.KaydedilenId);
    }

    public void Sil()
    {
        if (SeciliGorevYoksaUyar() is not Gorev gorev)
            return;

        var cevap = XtraMessageBox.Show(FindForm(), $"\"{gorev.Baslik}\" görevi silinsin mi?", "Görevi Sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        if (cevap != DialogResult.Yes)
            return;

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            servisler.Gorevler.Delete(gorev.Id);
        });

        Yenile();
    }

    public void Tamamla()
    {
        if (SeciliGorevYoksaUyar() is not Gorev gorev)
            return;

        if (gorev.Durum == GorevDurumu.Tamamlandi)
        {
            XtraMessageBox.Show(FindForm(), "Bu görev zaten tamamlanmış.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Hata.Yakala(FindForm(), () =>
        {
            using var servisler = new SmartPlanServisleri();
            servisler.Gorevler.Tamamla(gorev.Id);
        });

        Yenile(gorev.Id);
    }

    /// <summary>
    /// Listeyi ekranda görüldüğü haliyle (arama ve sıralama dahil) Excel'e ya da PDF'e aktarır.
    /// </summary>
    public void DisaAktar(DosyaBicimi bicim)
    {
        if (gridView.DataRowCount == 0)
        {
            XtraMessageBox.Show(FindForm(), "Dışa aktarılacak görev yok.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DisaAktarma.Liste(FindForm(), gridControl, bicim, "Görevler", $"Gorevler_{DateTime.Today:yyyy-MM-dd}");
    }

    private Gorev? SeciliGorevYoksaUyar()
    {
        var gorev = SeciliGorev;

        if (gorev is null)
            XtraMessageBox.Show(FindForm(), "Lütfen listeden bir görev seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        return gorev;
    }

    private RepositoryItemImageComboBox EnumDuzenleyicisi<T>(IReadOnlyDictionary<T, string> metinler)
        where T : struct, Enum
    {
        var duzenleyici = new RepositoryItemImageComboBox();
        EnumMetinleri.Doldur(duzenleyici, metinler);
        gridControl.RepositoryItems.Add(duzenleyici);
        return duzenleyici;
    }

    private void gridView_DoubleClick(object sender, EventArgs e)
    {
        var nokta = gridControl.PointToClient(MousePosition);

        if (gridView.CalcHitInfo(nokta).InRow)
            Duzenle();
    }

    /// <summary>
    /// Kapanmış görevler gri ve üstü çizili, son tarihi geçmiş açık görevler kırmızı görünür.
    /// </summary>
    private void gridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is not Gorev gorev)
            return;

        if (gorev.Durum is GorevDurumu.Tamamlandi or GorevDurumu.IptalEdildi)
        {
            e.Appearance.ForeColor = Color.Gray;
            e.Appearance.FontStyleDelta = FontStyle.Strikeout;
            e.HighPriority = true;
        }
        else if (gorev.SonTarih < DateTime.Now)
        {
            e.Appearance.ForeColor = Color.Firebrick;
            e.HighPriority = true;
        }

        // Öncelikli renk seçim rengini de ezer; seçili satırın arka planı korunur (yazdırırken değil).
        if (e.HighPriority && e.RowHandle == gridView.FocusedRowHandle && !DisaAktarma.Yazdiriliyor)
            e.Appearance.BackColor = gridView.PaintAppearance.FocusedRow.BackColor;
    }
}
