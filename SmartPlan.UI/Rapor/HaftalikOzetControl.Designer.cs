namespace SmartPlan.UI.Rapor;

partial class HaftalikOzetControl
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
        layoutControl = new DevExpress.XtraLayout.LayoutControl();
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        kartTamamlanan = new SmartPlan.UI.Yardimcilar.OzetKarti();
        kartAcik = new SmartPlan.UI.Yardimcilar.OzetKarti();
        kartKacirilan = new SmartPlan.UI.Yardimcilar.OzetKarti();
        kartEklenen = new SmartPlan.UI.Yardimcilar.OzetKarti();
        kartPlan = new SmartPlan.UI.Yardimcilar.OzetKarti();
        kartAliskanlik = new SmartPlan.UI.Yardimcilar.OzetKarti();
        gridGorevler = new DevExpress.XtraGrid.GridControl();
        viewGorevler = new DevExpress.XtraGrid.Views.Grid.GridView();
        gridAliskanliklar = new DevExpress.XtraGrid.GridControl();
        viewAliskanliklar = new DevExpress.XtraGrid.Views.Grid.GridView();
        Root = new DevExpress.XtraLayout.LayoutControlGroup();
        lciBaslik = new DevExpress.XtraLayout.LayoutControlItem();
        lciTamamlanan = new DevExpress.XtraLayout.LayoutControlItem();
        lciAcik = new DevExpress.XtraLayout.LayoutControlItem();
        lciKacirilan = new DevExpress.XtraLayout.LayoutControlItem();
        lciEklenen = new DevExpress.XtraLayout.LayoutControlItem();
        lciPlan = new DevExpress.XtraLayout.LayoutControlItem();
        lciAliskanlik = new DevExpress.XtraLayout.LayoutControlItem();
        grupGorevler = new DevExpress.XtraLayout.LayoutControlGroup();
        lciGorevler = new DevExpress.XtraLayout.LayoutControlItem();
        grupAliskanliklar = new DevExpress.XtraLayout.LayoutControlGroup();
        lciAliskanliklar = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridGorevler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewGorevler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridAliskanliklar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewAliskanliklar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciTamamlanan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciAcik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciKacirilan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciEklenen).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciPlan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciAliskanlik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grupGorevler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciGorevler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grupAliskanliklar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciAliskanliklar).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(lblBaslik);
        layoutControl.Controls.Add(kartTamamlanan);
        layoutControl.Controls.Add(kartAcik);
        layoutControl.Controls.Add(kartKacirilan);
        layoutControl.Controls.Add(kartEklenen);
        layoutControl.Controls.Add(kartPlan);
        layoutControl.Controls.Add(kartAliskanlik);
        layoutControl.Controls.Add(gridGorevler);
        layoutControl.Controls.Add(gridAliskanliklar);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = Root;
        layoutControl.Size = new Size(900, 560);
        layoutControl.TabIndex = 0;
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Location = new Point(12, 12);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(876, 25);
        lblBaslik.StyleController = layoutControl;
        lblBaslik.TabIndex = 0;
        //
        // kartTamamlanan
        //
        kartTamamlanan.Location = new Point(12, 41);
        kartTamamlanan.Name = "kartTamamlanan";
        kartTamamlanan.Size = new Size(142, 92);
        kartTamamlanan.TabIndex = 1;
        //
        // kartAcik
        //
        kartAcik.Location = new Point(158, 41);
        kartAcik.Name = "kartAcik";
        kartAcik.Size = new Size(142, 92);
        kartAcik.TabIndex = 2;
        //
        // kartKacirilan
        //
        kartKacirilan.Location = new Point(304, 41);
        kartKacirilan.Name = "kartKacirilan";
        kartKacirilan.Size = new Size(142, 92);
        kartKacirilan.TabIndex = 3;
        //
        // kartEklenen
        //
        kartEklenen.Location = new Point(450, 41);
        kartEklenen.Name = "kartEklenen";
        kartEklenen.Size = new Size(142, 92);
        kartEklenen.TabIndex = 4;
        //
        // kartPlan
        //
        kartPlan.Location = new Point(596, 41);
        kartPlan.Name = "kartPlan";
        kartPlan.Size = new Size(142, 92);
        kartPlan.TabIndex = 5;
        //
        // kartAliskanlik
        //
        kartAliskanlik.Location = new Point(742, 41);
        kartAliskanlik.Name = "kartAliskanlik";
        kartAliskanlik.Size = new Size(146, 92);
        kartAliskanlik.TabIndex = 6;
        //
        // gridGorevler
        //
        gridGorevler.Location = new Point(24, 143);
        gridGorevler.MainView = viewGorevler;
        gridGorevler.Name = "gridGorevler";
        gridGorevler.Size = new Size(852, 176);
        gridGorevler.TabIndex = 7;
        gridGorevler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewGorevler });
        //
        // viewGorevler
        //
        viewGorevler.GridControl = gridGorevler;
        viewGorevler.Name = "viewGorevler";
        viewGorevler.OptionsBehavior.Editable = false;
        viewGorevler.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewGorevler.OptionsView.ShowGroupPanel = false;
        viewGorevler.OptionsView.ShowIndicator = false;
        viewGorevler.RowStyle += viewGorevler_RowStyle;
        //
        // gridAliskanliklar
        //
        gridAliskanliklar.Location = new Point(24, 367);
        gridAliskanliklar.MainView = viewAliskanliklar;
        gridAliskanliklar.Name = "gridAliskanliklar";
        gridAliskanliklar.Size = new Size(852, 169);
        gridAliskanliklar.TabIndex = 8;
        gridAliskanliklar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewAliskanliklar });
        //
        // viewAliskanliklar
        //
        viewAliskanliklar.GridControl = gridAliskanliklar;
        viewAliskanliklar.Name = "viewAliskanliklar";
        viewAliskanliklar.OptionsBehavior.Editable = false;
        viewAliskanliklar.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewAliskanliklar.OptionsView.ShowGroupPanel = false;
        viewAliskanliklar.OptionsView.ShowIndicator = false;
        viewAliskanliklar.CustomUnboundColumnData += viewAliskanliklar_CustomUnboundColumnData;
        viewAliskanliklar.CustomColumnDisplayText += viewAliskanliklar_CustomColumnDisplayText;
        //
        // Root
        //
        Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Root.GroupBordersVisible = false;
        Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciBaslik, lciTamamlanan, lciAcik, lciKacirilan, lciEklenen, lciPlan, lciAliskanlik, grupGorevler, grupAliskanliklar });
        Root.Name = "Root";
        Root.Size = new Size(900, 560);
        Root.TextVisible = false;
        //
        // lciBaslik
        //
        lciBaslik.Control = lblBaslik;
        lciBaslik.Location = new Point(0, 0);
        lciBaslik.Name = "lciBaslik";
        lciBaslik.Size = new Size(880, 29);
        lciBaslik.TextVisible = false;
        //
        // lciTamamlanan
        //
        lciTamamlanan.Control = kartTamamlanan;
        lciTamamlanan.Location = new Point(0, 29);
        lciTamamlanan.MaxSize = new Size(0, 76);
        lciTamamlanan.MinSize = new Size(60, 76);
        lciTamamlanan.Name = "lciTamamlanan";
        lciTamamlanan.Size = new Size(146, 76);
        lciTamamlanan.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciTamamlanan.TextVisible = false;
        //
        // lciAcik
        //
        lciAcik.Control = kartAcik;
        lciAcik.Location = new Point(146, 29);
        lciAcik.MaxSize = new Size(0, 76);
        lciAcik.MinSize = new Size(60, 76);
        lciAcik.Name = "lciAcik";
        lciAcik.Size = new Size(146, 76);
        lciAcik.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciAcik.TextVisible = false;
        //
        // lciKacirilan
        //
        lciKacirilan.Control = kartKacirilan;
        lciKacirilan.Location = new Point(292, 29);
        lciKacirilan.MaxSize = new Size(0, 76);
        lciKacirilan.MinSize = new Size(60, 76);
        lciKacirilan.Name = "lciKacirilan";
        lciKacirilan.Size = new Size(146, 76);
        lciKacirilan.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciKacirilan.TextVisible = false;
        //
        // lciEklenen
        //
        lciEklenen.Control = kartEklenen;
        lciEklenen.Location = new Point(438, 29);
        lciEklenen.MaxSize = new Size(0, 76);
        lciEklenen.MinSize = new Size(60, 76);
        lciEklenen.Name = "lciEklenen";
        lciEklenen.Size = new Size(146, 76);
        lciEklenen.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciEklenen.TextVisible = false;
        //
        // lciPlan
        //
        lciPlan.Control = kartPlan;
        lciPlan.Location = new Point(584, 29);
        lciPlan.MaxSize = new Size(0, 76);
        lciPlan.MinSize = new Size(60, 76);
        lciPlan.Name = "lciPlan";
        lciPlan.Size = new Size(146, 76);
        lciPlan.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciPlan.TextVisible = false;
        //
        // lciAliskanlik
        //
        lciAliskanlik.Control = kartAliskanlik;
        lciAliskanlik.Location = new Point(730, 29);
        lciAliskanlik.MaxSize = new Size(0, 76);
        lciAliskanlik.MinSize = new Size(60, 76);
        lciAliskanlik.Name = "lciAliskanlik";
        lciAliskanlik.Size = new Size(150, 76);
        lciAliskanlik.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciAliskanlik.TextVisible = false;
        //
        // grupGorevler
        //
        grupGorevler.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciGorevler });
        grupGorevler.Location = new Point(0, 99);
        grupGorevler.Name = "grupGorevler";
        grupGorevler.Size = new Size(880, 225);
        grupGorevler.Text = "Haftanın Görevleri";
        //
        // lciGorevler
        //
        lciGorevler.Control = gridGorevler;
        lciGorevler.Location = new Point(0, 0);
        lciGorevler.Name = "lciGorevler";
        lciGorevler.Size = new Size(856, 180);
        lciGorevler.TextVisible = false;
        //
        // grupAliskanliklar
        //
        grupAliskanliklar.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciAliskanliklar });
        grupAliskanliklar.Location = new Point(0, 324);
        grupAliskanliklar.Name = "grupAliskanliklar";
        grupAliskanliklar.Size = new Size(880, 216);
        grupAliskanliklar.Text = "Alışkanlıklar";
        //
        // lciAliskanliklar
        //
        lciAliskanliklar.Control = gridAliskanliklar;
        lciAliskanliklar.Location = new Point(0, 0);
        lciAliskanliklar.Name = "lciAliskanliklar";
        lciAliskanliklar.Size = new Size(856, 173);
        lciAliskanliklar.TextVisible = false;
        //
        // HaftalikOzetControl
        //
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layoutControl);
        Name = "HaftalikOzetControl";
        Size = new Size(900, 560);
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridGorevler).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewGorevler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridAliskanliklar).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewAliskanliklar).EndInit();
        ((System.ComponentModel.ISupportInitialize)Root).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciTamamlanan).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciAcik).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciKacirilan).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciEklenen).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciPlan).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciAliskanlik).EndInit();
        ((System.ComponentModel.ISupportInitialize)grupGorevler).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciGorevler).EndInit();
        ((System.ComponentModel.ISupportInitialize)grupAliskanliklar).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciAliskanliklar).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup Root;
    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private SmartPlan.UI.Yardimcilar.OzetKarti kartTamamlanan;
    private SmartPlan.UI.Yardimcilar.OzetKarti kartAcik;
    private SmartPlan.UI.Yardimcilar.OzetKarti kartKacirilan;
    private SmartPlan.UI.Yardimcilar.OzetKarti kartEklenen;
    private SmartPlan.UI.Yardimcilar.OzetKarti kartPlan;
    private SmartPlan.UI.Yardimcilar.OzetKarti kartAliskanlik;
    private DevExpress.XtraGrid.GridControl gridGorevler;
    private DevExpress.XtraGrid.Views.Grid.GridView viewGorevler;
    private DevExpress.XtraGrid.GridControl gridAliskanliklar;
    private DevExpress.XtraGrid.Views.Grid.GridView viewAliskanliklar;
    private DevExpress.XtraLayout.LayoutControlItem lciBaslik;
    private DevExpress.XtraLayout.LayoutControlItem lciTamamlanan;
    private DevExpress.XtraLayout.LayoutControlItem lciAcik;
    private DevExpress.XtraLayout.LayoutControlItem lciKacirilan;
    private DevExpress.XtraLayout.LayoutControlItem lciEklenen;
    private DevExpress.XtraLayout.LayoutControlItem lciPlan;
    private DevExpress.XtraLayout.LayoutControlItem lciAliskanlik;
    private DevExpress.XtraLayout.LayoutControlGroup grupGorevler;
    private DevExpress.XtraLayout.LayoutControlItem lciGorevler;
    private DevExpress.XtraLayout.LayoutControlGroup grupAliskanliklar;
    private DevExpress.XtraLayout.LayoutControlItem lciAliskanliklar;
}
