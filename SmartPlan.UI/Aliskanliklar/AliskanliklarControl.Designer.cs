namespace SmartPlan.UI.Aliskanliklar;

partial class AliskanliklarControl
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
        colAd = new DevExpress.XtraGrid.Columns.GridColumn();
        colSiklik = new DevExpress.XtraGrid.Columns.GridColumn();
        colHedef = new DevExpress.XtraGrid.Columns.GridColumn();
        colBugun = new DevExpress.XtraGrid.Columns.GridColumn();
        colBuHafta = new DevExpress.XtraGrid.Columns.GridColumn();
        colSeri = new DevExpress.XtraGrid.Columns.GridColumn();
        colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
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
        gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colAd, colSiklik, colHedef, colBugun, colBuHafta, colSeri, colDurum });
        gridView.GridControl = gridControl;
        gridView.Name = "gridView";
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Alışkanlıklarda ara...";
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowIndicator = false;
        gridView.RowCellClick += gridView_RowCellClick;
        gridView.RowStyle += gridView_RowStyle;
        gridView.CustomColumnDisplayText += gridView_CustomColumnDisplayText;
        gridView.DoubleClick += gridView_DoubleClick;
        //
        // colAd
        //
        colAd.Caption = "Alışkanlık";
        colAd.FieldName = "Ad";
        colAd.Name = "colAd";
        colAd.Visible = true;
        colAd.VisibleIndex = 0;
        colAd.Width = 260;
        //
        // colSiklik
        //
        colSiklik.Caption = "Sıklık";
        colSiklik.FieldName = "Siklik";
        colSiklik.Name = "colSiklik";
        colSiklik.Visible = true;
        colSiklik.VisibleIndex = 1;
        colSiklik.Width = 80;
        //
        // colHedef
        //
        colHedef.Caption = "Hedef";
        colHedef.FieldName = "HaftalikHedef";
        colHedef.Name = "colHedef";
        colHedef.Visible = true;
        colHedef.VisibleIndex = 2;
        colHedef.Width = 110;
        //
        // colBugun
        //
        colBugun.Caption = "Bugün";
        colBugun.FieldName = "BugunYapildi";
        colBugun.Name = "colBugun";
        colBugun.ToolTip = "Bugün yapıldı olarak işaretlemek ya da işareti kaldırmak için tıklayın.";
        colBugun.Visible = true;
        colBugun.VisibleIndex = 3;
        colBugun.Width = 60;
        //
        // colBuHafta
        //
        colBuHafta.Caption = "Bu Hafta";
        colBuHafta.FieldName = "BuHaftaYapilan";
        colBuHafta.Name = "colBuHafta";
        colBuHafta.Visible = true;
        colBuHafta.VisibleIndex = 4;
        colBuHafta.Width = 80;
        //
        // colSeri
        //
        colSeri.Caption = "Seri";
        colSeri.FieldName = "Seri";
        colSeri.Name = "colSeri";
        colSeri.Visible = true;
        colSeri.VisibleIndex = 5;
        colSeri.Width = 80;
        //
        // colDurum
        //
        colDurum.Caption = "Durum";
        colDurum.FieldName = "AktifMi";
        colDurum.Name = "colDurum";
        colDurum.Visible = true;
        colDurum.VisibleIndex = 6;
        colDurum.Width = 70;
        //
        // AliskanliklarControl
        //
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(gridControl);
        Name = "AliskanliklarControl";
        Size = new Size(900, 500);
        ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraGrid.GridControl gridControl;
    private DevExpress.XtraGrid.Views.Grid.GridView gridView;
    private DevExpress.XtraGrid.Columns.GridColumn colAd;
    private DevExpress.XtraGrid.Columns.GridColumn colSiklik;
    private DevExpress.XtraGrid.Columns.GridColumn colHedef;
    private DevExpress.XtraGrid.Columns.GridColumn colBugun;
    private DevExpress.XtraGrid.Columns.GridColumn colBuHafta;
    private DevExpress.XtraGrid.Columns.GridColumn colSeri;
    private DevExpress.XtraGrid.Columns.GridColumn colDurum;
}
