namespace SmartPlan.UI;

partial class MainForm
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
        ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
        btnGorevYeni = new DevExpress.XtraBars.BarButtonItem();
        btnGorevDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnGorevSil = new DevExpress.XtraBars.BarButtonItem();
        btnGorevTamamla = new DevExpress.XtraBars.BarButtonItem();
        btnGorevYenile = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikYeni = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikSil = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikIsaretle = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikIsaretiKaldir = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikYenile = new DevExpress.XtraBars.BarButtonItem();
        ribbonPageGorevler = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupGorevler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupGorevGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageAliskanliklar = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupAliskanliklar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupAliskanlikGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPagePlan = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupPlan = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageRapor = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupRapor = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        panelIcerik = new DevExpress.XtraEditors.PanelControl();
        ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)panelIcerik).BeginInit();
        SuspendLayout();
        //
        // ribbonControl
        //
        ribbonControl.ExpandCollapseItem.Id = 0;
        ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnGorevYeni, btnGorevDuzenle, btnGorevSil, btnGorevTamamla, btnGorevYenile, btnAliskanlikYeni, btnAliskanlikDuzenle, btnAliskanlikSil, btnAliskanlikIsaretle, btnAliskanlikIsaretiKaldir, btnAliskanlikYenile });
        ribbonControl.Location = new Point(0, 0);
        ribbonControl.MaxItemId = 12;
        ribbonControl.Name = "ribbonControl";
        ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageGorevler, ribbonPageAliskanliklar, ribbonPagePlan, ribbonPageRapor });
        ribbonControl.Size = new Size(1000, 158);
        ribbonControl.SelectedPageChanged += ribbonControl_SelectedPageChanged;
        //
        // btnGorevYeni
        //
        btnGorevYeni.Caption = "Yeni Görev";
        btnGorevYeni.Id = 1;
        btnGorevYeni.ImageOptions.ImageUri.Uri = "Add";
        btnGorevYeni.Name = "btnGorevYeni";
        btnGorevYeni.ItemClick += btnGorevYeni_ItemClick;
        //
        // btnGorevDuzenle
        //
        btnGorevDuzenle.Caption = "Düzenle";
        btnGorevDuzenle.Id = 2;
        btnGorevDuzenle.ImageOptions.ImageUri.Uri = "Edit";
        btnGorevDuzenle.Name = "btnGorevDuzenle";
        btnGorevDuzenle.ItemClick += btnGorevDuzenle_ItemClick;
        //
        // btnGorevSil
        //
        btnGorevSil.Caption = "Sil";
        btnGorevSil.Id = 3;
        btnGorevSil.ImageOptions.ImageUri.Uri = "Delete";
        btnGorevSil.Name = "btnGorevSil";
        btnGorevSil.ItemClick += btnGorevSil_ItemClick;
        //
        // btnGorevTamamla
        //
        btnGorevTamamla.Caption = "Tamamla";
        btnGorevTamamla.Id = 4;
        btnGorevTamamla.ImageOptions.ImageUri.Uri = "Apply";
        btnGorevTamamla.Name = "btnGorevTamamla";
        btnGorevTamamla.ItemClick += btnGorevTamamla_ItemClick;
        //
        // btnGorevYenile
        //
        btnGorevYenile.Caption = "Yenile";
        btnGorevYenile.Id = 5;
        btnGorevYenile.ImageOptions.ImageUri.Uri = "Refresh";
        btnGorevYenile.Name = "btnGorevYenile";
        btnGorevYenile.ItemClick += btnGorevYenile_ItemClick;
        //
        // btnAliskanlikYeni
        //
        btnAliskanlikYeni.Caption = "Yeni Alışkanlık";
        btnAliskanlikYeni.Id = 6;
        btnAliskanlikYeni.ImageOptions.ImageUri.Uri = "Add";
        btnAliskanlikYeni.Name = "btnAliskanlikYeni";
        btnAliskanlikYeni.ItemClick += btnAliskanlikYeni_ItemClick;
        //
        // btnAliskanlikDuzenle
        //
        btnAliskanlikDuzenle.Caption = "Düzenle";
        btnAliskanlikDuzenle.Id = 7;
        btnAliskanlikDuzenle.ImageOptions.ImageUri.Uri = "Edit";
        btnAliskanlikDuzenle.Name = "btnAliskanlikDuzenle";
        btnAliskanlikDuzenle.ItemClick += btnAliskanlikDuzenle_ItemClick;
        //
        // btnAliskanlikSil
        //
        btnAliskanlikSil.Caption = "Sil";
        btnAliskanlikSil.Id = 8;
        btnAliskanlikSil.ImageOptions.ImageUri.Uri = "Delete";
        btnAliskanlikSil.Name = "btnAliskanlikSil";
        btnAliskanlikSil.ItemClick += btnAliskanlikSil_ItemClick;
        //
        // btnAliskanlikIsaretle
        //
        btnAliskanlikIsaretle.Caption = "Bugün Yapıldı";
        btnAliskanlikIsaretle.Id = 9;
        btnAliskanlikIsaretle.ImageOptions.ImageUri.Uri = "Apply";
        btnAliskanlikIsaretle.Name = "btnAliskanlikIsaretle";
        btnAliskanlikIsaretle.ItemClick += btnAliskanlikIsaretle_ItemClick;
        //
        // btnAliskanlikIsaretiKaldir
        //
        btnAliskanlikIsaretiKaldir.Caption = "İşareti Kaldır";
        btnAliskanlikIsaretiKaldir.Id = 10;
        btnAliskanlikIsaretiKaldir.ImageOptions.ImageUri.Uri = "Undo";
        btnAliskanlikIsaretiKaldir.Name = "btnAliskanlikIsaretiKaldir";
        btnAliskanlikIsaretiKaldir.ItemClick += btnAliskanlikIsaretiKaldir_ItemClick;
        //
        // btnAliskanlikYenile
        //
        btnAliskanlikYenile.Caption = "Yenile";
        btnAliskanlikYenile.Id = 11;
        btnAliskanlikYenile.ImageOptions.ImageUri.Uri = "Refresh";
        btnAliskanlikYenile.Name = "btnAliskanlikYenile";
        btnAliskanlikYenile.ItemClick += btnAliskanlikYenile_ItemClick;
        //
        // ribbonPageGorevler
        //
        ribbonPageGorevler.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupGorevler, ribbonPageGroupGorevGorunum });
        ribbonPageGorevler.Name = "ribbonPageGorevler";
        ribbonPageGorevler.Text = "Görevler";
        //
        // ribbonPageGroupGorevler
        //
        ribbonPageGroupGorevler.ItemLinks.Add(btnGorevYeni);
        ribbonPageGroupGorevler.ItemLinks.Add(btnGorevDuzenle);
        ribbonPageGroupGorevler.ItemLinks.Add(btnGorevSil);
        ribbonPageGroupGorevler.ItemLinks.Add(btnGorevTamamla);
        ribbonPageGroupGorevler.Name = "ribbonPageGroupGorevler";
        ribbonPageGroupGorevler.Text = "Görev İşlemleri";
        //
        // ribbonPageGroupGorevGorunum
        //
        ribbonPageGroupGorevGorunum.ItemLinks.Add(btnGorevYenile);
        ribbonPageGroupGorevGorunum.Name = "ribbonPageGroupGorevGorunum";
        ribbonPageGroupGorevGorunum.Text = "Liste";
        //
        // ribbonPageAliskanliklar
        //
        ribbonPageAliskanliklar.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupAliskanliklar, ribbonPageGroupAliskanlikGorunum });
        ribbonPageAliskanliklar.Name = "ribbonPageAliskanliklar";
        ribbonPageAliskanliklar.Text = "Alışkanlıklar";
        //
        // ribbonPageGroupAliskanliklar
        //
        ribbonPageGroupAliskanliklar.ItemLinks.Add(btnAliskanlikYeni);
        ribbonPageGroupAliskanliklar.ItemLinks.Add(btnAliskanlikDuzenle);
        ribbonPageGroupAliskanliklar.ItemLinks.Add(btnAliskanlikSil);
        ribbonPageGroupAliskanliklar.ItemLinks.Add(btnAliskanlikIsaretle, true);
        ribbonPageGroupAliskanliklar.ItemLinks.Add(btnAliskanlikIsaretiKaldir);
        ribbonPageGroupAliskanliklar.Name = "ribbonPageGroupAliskanliklar";
        ribbonPageGroupAliskanliklar.Text = "Alışkanlık İşlemleri";
        //
        // ribbonPageGroupAliskanlikGorunum
        //
        ribbonPageGroupAliskanlikGorunum.ItemLinks.Add(btnAliskanlikYenile);
        ribbonPageGroupAliskanlikGorunum.Name = "ribbonPageGroupAliskanlikGorunum";
        ribbonPageGroupAliskanlikGorunum.Text = "Liste";
        //
        // ribbonPagePlan
        //
        ribbonPagePlan.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupPlan });
        ribbonPagePlan.Name = "ribbonPagePlan";
        ribbonPagePlan.Text = "Plan";
        //
        // ribbonPageGroupPlan
        //
        ribbonPageGroupPlan.Name = "ribbonPageGroupPlan";
        ribbonPageGroupPlan.Text = "Plan İşlemleri";
        //
        // ribbonPageRapor
        //
        ribbonPageRapor.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupRapor });
        ribbonPageRapor.Name = "ribbonPageRapor";
        ribbonPageRapor.Text = "Rapor";
        //
        // ribbonPageGroupRapor
        //
        ribbonPageGroupRapor.Name = "ribbonPageGroupRapor";
        ribbonPageGroupRapor.Text = "Rapor İşlemleri";
        //
        // panelIcerik
        //
        panelIcerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        panelIcerik.Dock = DockStyle.Fill;
        panelIcerik.Location = new Point(0, 158);
        panelIcerik.Name = "panelIcerik";
        panelIcerik.Size = new Size(1000, 442);
        panelIcerik.TabIndex = 1;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(panelIcerik);
        Controls.Add(ribbonControl);
        Name = "MainForm";
        Ribbon = ribbonControl;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SmartPlan AI";
        ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)panelIcerik).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
    private DevExpress.XtraBars.BarButtonItem btnGorevYeni;
    private DevExpress.XtraBars.BarButtonItem btnGorevDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnGorevSil;
    private DevExpress.XtraBars.BarButtonItem btnGorevTamamla;
    private DevExpress.XtraBars.BarButtonItem btnGorevYenile;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikYeni;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikSil;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikIsaretle;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikIsaretiKaldir;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikYenile;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageGorevler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGorevler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGorevGorunum;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageAliskanliklar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupAliskanliklar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupAliskanlikGorunum;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPagePlan;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupPlan;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageRapor;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupRapor;
    private DevExpress.XtraEditors.PanelControl panelIcerik;
}
