namespace SmartPlan.UI.Gorevler;

partial class GorevlerControl
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        gridControl = new DevExpress.XtraGrid.GridControl();
        gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
        colBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
        colKategori = new DevExpress.XtraGrid.Columns.GridColumn();
        colOncelik = new DevExpress.XtraGrid.Columns.GridColumn();
        colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
        colSonTarih = new DevExpress.XtraGrid.Columns.GridColumn();
        colTahminiSure = new DevExpress.XtraGrid.Columns.GridColumn();
        colTamamlanmaTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
        ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
        SuspendLayout();
        //
        // gridControl
        //
        gridControl.Dock = DockStyle.Fill;
        gridControl.Location = new Point(0, 0);
        gridControl.MainView = gridView;
        gridControl.Name = "gridControl";
        gridControl.Size = new Size(900, 500);
        gridControl.TabIndex = 0;
        gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
        //
        // gridView
        //
        gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colBaslik, colKategori, colOncelik, colDurum, colSonTarih, colTahminiSure, colTamamlanmaTarihi });
        gridView.GridControl = gridControl;
        gridView.Name = "gridView";
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Görevlerde ara...";
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowIndicator = false;
        gridView.RowStyle += gridView_RowStyle;
        gridView.DoubleClick += gridView_DoubleClick;
        //
        // colBaslik
        //
        colBaslik.Caption = "Başlık";
        colBaslik.FieldName = "Baslik";
        colBaslik.Name = "colBaslik";
        colBaslik.Visible = true;
        colBaslik.VisibleIndex = 0;
        colBaslik.Width = 280;
        //
        // colKategori
        //
        colKategori.Caption = "Kategori";
        colKategori.FieldName = "Kategori.Ad";
        colKategori.Name = "colKategori";
        colKategori.Visible = true;
        colKategori.VisibleIndex = 1;
        colKategori.Width = 110;
        //
        // colOncelik
        //
        colOncelik.Caption = "Öncelik";
        colOncelik.FieldName = "Oncelik";
        colOncelik.Name = "colOncelik";
        colOncelik.Visible = true;
        colOncelik.VisibleIndex = 2;
        colOncelik.Width = 80;
        //
        // colDurum
        //
        colDurum.Caption = "Durum";
        colDurum.FieldName = "Durum";
        colDurum.Name = "colDurum";
        colDurum.Visible = true;
        colDurum.VisibleIndex = 3;
        colDurum.Width = 100;
        //
        // colSonTarih
        //
        colSonTarih.Caption = "Son Tarih";
        colSonTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        colSonTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colSonTarih.FieldName = "SonTarih";
        colSonTarih.Name = "colSonTarih";
        colSonTarih.Visible = true;
        colSonTarih.VisibleIndex = 4;
        colSonTarih.Width = 120;
        //
        // colTahminiSure
        //
        colTahminiSure.Caption = "Tahmini Süre";
        colTahminiSure.DisplayFormat.FormatString = "0 dk";
        colTahminiSure.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colTahminiSure.FieldName = "TahminiSureDakika";
        colTahminiSure.Name = "colTahminiSure";
        colTahminiSure.Visible = true;
        colTahminiSure.VisibleIndex = 5;
        colTahminiSure.Width = 90;
        //
        // colTamamlanmaTarihi
        //
        colTamamlanmaTarihi.Caption = "Tamamlanma";
        colTamamlanmaTarihi.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        colTamamlanmaTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colTamamlanmaTarihi.FieldName = "TamamlanmaTarihi";
        colTamamlanmaTarihi.Name = "colTamamlanmaTarihi";
        colTamamlanmaTarihi.Visible = true;
        colTamamlanmaTarihi.VisibleIndex = 6;
        colTamamlanmaTarihi.Width = 120;
        //
        // GorevlerControl
        //
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(gridControl);
        Name = "GorevlerControl";
        Size = new Size(900, 500);
        ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraGrid.GridControl gridControl;
    private DevExpress.XtraGrid.Views.Grid.GridView gridView;
    private DevExpress.XtraGrid.Columns.GridColumn colBaslik;
    private DevExpress.XtraGrid.Columns.GridColumn colKategori;
    private DevExpress.XtraGrid.Columns.GridColumn colOncelik;
    private DevExpress.XtraGrid.Columns.GridColumn colDurum;
    private DevExpress.XtraGrid.Columns.GridColumn colSonTarih;
    private DevExpress.XtraGrid.Columns.GridColumn colTahminiSure;
    private DevExpress.XtraGrid.Columns.GridColumn colTamamlanmaTarihi;
}
