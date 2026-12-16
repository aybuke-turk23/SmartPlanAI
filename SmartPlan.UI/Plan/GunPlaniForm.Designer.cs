namespace SmartPlan.UI.Plan;

partial class GunPlaniForm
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

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        layoutControl = new DevExpress.XtraLayout.LayoutControl();
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        gridControl = new DevExpress.XtraGrid.GridControl();
        gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
        colSecili = new DevExpress.XtraGrid.Columns.GridColumn();
        colSaat = new DevExpress.XtraGrid.Columns.GridColumn();
        colBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
        colGorev = new DevExpress.XtraGrid.Columns.GridColumn();
        colGerekce = new DevExpress.XtraGrid.Columns.GridColumn();
        memoGerekce = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
        btnTumu = new DevExpress.XtraEditors.SimpleButton();
        btnHicbiri = new DevExpress.XtraEditors.SimpleButton();
        btnEkle = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        Root = new DevExpress.XtraLayout.LayoutControlGroup();
        lciOzet = new DevExpress.XtraLayout.LayoutControlItem();
        lciGrid = new DevExpress.XtraLayout.LayoutControlItem();
        lciTumu = new DevExpress.XtraLayout.LayoutControlItem();
        lciHicbiri = new DevExpress.XtraLayout.LayoutControlItem();
        emptySpaceButonlar = new DevExpress.XtraLayout.EmptySpaceItem();
        lciEkle = new DevExpress.XtraLayout.LayoutControlItem();
        lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoGerekce).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciOzet).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciTumu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciHicbiri).BeginInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciEkle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(lblOzet);
        layoutControl.Controls.Add(gridControl);
        layoutControl.Controls.Add(btnTumu);
        layoutControl.Controls.Add(btnHicbiri);
        layoutControl.Controls.Add(btnEkle);
        layoutControl.Controls.Add(btnIptal);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = Root;
        layoutControl.Size = new Size(760, 460);
        layoutControl.TabIndex = 0;
        //
        // lblOzet
        //
        lblOzet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblOzet.Location = new Point(12, 12);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(736, 39);
        lblOzet.StyleController = layoutControl;
        lblOzet.TabIndex = 0;
        //
        // gridControl
        //
        gridControl.Location = new Point(12, 55);
        gridControl.MainView = gridView;
        gridControl.Name = "gridControl";
        gridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { memoGerekce });
        gridControl.Size = new Size(736, 359);
        gridControl.TabIndex = 1;
        gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
        //
        // gridView
        //
        gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colSecili, colSaat, colBaslik, colGorev, colGerekce });
        gridView.GridControl = gridControl;
        gridView.Name = "gridView";
        gridView.OptionsCustomization.AllowSort = false;
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsView.RowAutoHeight = true;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowIndicator = false;
        //
        // colSecili
        //
        colSecili.Caption = "Ekle";
        colSecili.FieldName = "Secili";
        colSecili.Name = "colSecili";
        colSecili.Visible = true;
        colSecili.VisibleIndex = 0;
        colSecili.Width = 45;
        //
        // colSaat
        //
        colSaat.Caption = "Saat";
        colSaat.FieldName = "Saat";
        colSaat.Name = "colSaat";
        colSaat.OptionsColumn.AllowEdit = false;
        colSaat.Visible = true;
        colSaat.VisibleIndex = 1;
        colSaat.Width = 95;
        //
        // colBaslik
        //
        colBaslik.Caption = "Başlık";
        colBaslik.FieldName = "Baslik";
        colBaslik.Name = "colBaslik";
        colBaslik.OptionsColumn.AllowEdit = false;
        colBaslik.Visible = true;
        colBaslik.VisibleIndex = 2;
        colBaslik.Width = 190;
        //
        // colGorev
        //
        colGorev.Caption = "Görev";
        colGorev.FieldName = "Gorev";
        colGorev.Name = "colGorev";
        colGorev.OptionsColumn.AllowEdit = false;
        colGorev.Visible = true;
        colGorev.VisibleIndex = 3;
        colGorev.Width = 160;
        //
        // colGerekce
        //
        colGerekce.Caption = "Gerekçe";
        colGerekce.ColumnEdit = memoGerekce;
        colGerekce.FieldName = "Gerekce";
        colGerekce.Name = "colGerekce";
        colGerekce.OptionsColumn.AllowEdit = false;
        colGerekce.Visible = true;
        colGerekce.VisibleIndex = 4;
        colGerekce.Width = 244;
        //
        // memoGerekce
        //
        memoGerekce.Name = "memoGerekce";
        //
        // btnTumu
        //
        btnTumu.Location = new Point(12, 418);
        btnTumu.Name = "btnTumu";
        btnTumu.Size = new Size(96, 26);
        btnTumu.StyleController = layoutControl;
        btnTumu.TabIndex = 2;
        btnTumu.Text = "Tümünü Seç";
        btnTumu.Click += btnTumu_Click;
        //
        // btnHicbiri
        //
        btnHicbiri.Location = new Point(112, 418);
        btnHicbiri.Name = "btnHicbiri";
        btnHicbiri.Size = new Size(96, 26);
        btnHicbiri.StyleController = layoutControl;
        btnHicbiri.TabIndex = 3;
        btnHicbiri.Text = "Hiçbirini Seçme";
        btnHicbiri.Click += btnHicbiri_Click;
        //
        // btnEkle
        //
        btnEkle.Location = new Point(528, 418);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(116, 26);
        btnEkle.StyleController = layoutControl;
        btnEkle.TabIndex = 4;
        btnEkle.Text = "Takvime Ekle";
        btnEkle.Click += btnEkle_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(648, 418);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 26);
        btnIptal.StyleController = layoutControl;
        btnIptal.TabIndex = 5;
        btnIptal.Text = "Vazgeç";
        //
        // Root
        //
        Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Root.GroupBordersVisible = false;
        Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciOzet, lciGrid, lciTumu, lciHicbiri, emptySpaceButonlar, lciEkle, lciIptal });
        Root.Name = "Root";
        Root.Size = new Size(760, 460);
        Root.TextVisible = false;
        //
        // lciOzet
        //
        lciOzet.Control = lblOzet;
        lciOzet.Location = new Point(0, 0);
        lciOzet.Name = "lciOzet";
        lciOzet.Size = new Size(740, 43);
        lciOzet.TextVisible = false;
        //
        // lciGrid
        //
        lciGrid.Control = gridControl;
        lciGrid.Location = new Point(0, 43);
        lciGrid.Name = "lciGrid";
        lciGrid.Size = new Size(740, 363);
        lciGrid.TextVisible = false;
        //
        // lciTumu
        //
        lciTumu.Control = btnTumu;
        lciTumu.Location = new Point(0, 406);
        lciTumu.Name = "lciTumu";
        lciTumu.Size = new Size(100, 30);
        lciTumu.TextVisible = false;
        //
        // lciHicbiri
        //
        lciHicbiri.Control = btnHicbiri;
        lciHicbiri.Location = new Point(100, 406);
        lciHicbiri.Name = "lciHicbiri";
        lciHicbiri.Size = new Size(100, 30);
        lciHicbiri.TextVisible = false;
        //
        // emptySpaceButonlar
        //
        emptySpaceButonlar.Location = new Point(200, 406);
        emptySpaceButonlar.Name = "emptySpaceButonlar";
        emptySpaceButonlar.Size = new Size(316, 30);
        //
        // lciEkle
        //
        lciEkle.Control = btnEkle;
        lciEkle.Location = new Point(516, 406);
        lciEkle.Name = "lciEkle";
        lciEkle.Size = new Size(120, 30);
        lciEkle.TextVisible = false;
        //
        // lciIptal
        //
        lciIptal.Control = btnIptal;
        lciIptal.Location = new Point(636, 406);
        lciIptal.Name = "lciIptal";
        lciIptal.Size = new Size(104, 30);
        lciIptal.TextVisible = false;
        //
        // GunPlaniForm
        //
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(760, 460);
        Controls.Add(layoutControl);
        MinimizeBox = false;
        MinimumSize = new Size(600, 360);
        Name = "GunPlaniForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Günümü Planla";
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoGerekce).EndInit();
        ((System.ComponentModel.ISupportInitialize)Root).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciOzet).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciTumu).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciHicbiri).EndInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciEkle).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup Root;
    private DevExpress.XtraEditors.LabelControl lblOzet;
    private DevExpress.XtraGrid.GridControl gridControl;
    private DevExpress.XtraGrid.Views.Grid.GridView gridView;
    private DevExpress.XtraGrid.Columns.GridColumn colSecili;
    private DevExpress.XtraGrid.Columns.GridColumn colSaat;
    private DevExpress.XtraGrid.Columns.GridColumn colBaslik;
    private DevExpress.XtraGrid.Columns.GridColumn colGorev;
    private DevExpress.XtraGrid.Columns.GridColumn colGerekce;
    private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit memoGerekce;
    private DevExpress.XtraEditors.SimpleButton btnTumu;
    private DevExpress.XtraEditors.SimpleButton btnHicbiri;
    private DevExpress.XtraEditors.SimpleButton btnEkle;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraLayout.LayoutControlItem lciOzet;
    private DevExpress.XtraLayout.LayoutControlItem lciGrid;
    private DevExpress.XtraLayout.LayoutControlItem lciTumu;
    private DevExpress.XtraLayout.LayoutControlItem lciHicbiri;
    private DevExpress.XtraLayout.EmptySpaceItem emptySpaceButonlar;
    private DevExpress.XtraLayout.LayoutControlItem lciEkle;
    private DevExpress.XtraLayout.LayoutControlItem lciIptal;
}
