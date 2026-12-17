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
        btnPlanYeni = new DevExpress.XtraBars.BarButtonItem();
        btnPlanDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnPlanSil = new DevExpress.XtraBars.BarButtonItem();
        btnPlanBugun = new DevExpress.XtraBars.BarButtonItem();
        btnPlanGun = new DevExpress.XtraBars.BarButtonItem();
        btnPlanHafta = new DevExpress.XtraBars.BarButtonItem();
        btnPlanAy = new DevExpress.XtraBars.BarButtonItem();
        btnPlanYenile = new DevExpress.XtraBars.BarButtonItem();
        btnPlanGunumuPlanla = new DevExpress.XtraBars.BarButtonItem();
        btnGorevDogalDil = new DevExpress.XtraBars.BarButtonItem();
        btnGorevExcel = new DevExpress.XtraBars.BarButtonItem();
        btnGorevPdf = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikExcel = new DevExpress.XtraBars.BarButtonItem();
        btnAliskanlikPdf = new DevExpress.XtraBars.BarButtonItem();
        btnRaporOnceki = new DevExpress.XtraBars.BarButtonItem();
        btnRaporBuHafta = new DevExpress.XtraBars.BarButtonItem();
        btnRaporSonraki = new DevExpress.XtraBars.BarButtonItem();
        btnRaporYenile = new DevExpress.XtraBars.BarButtonItem();
        btnRaporExcel = new DevExpress.XtraBars.BarButtonItem();
        btnRaporPdf = new DevExpress.XtraBars.BarButtonItem();
        ribbonPageGorevler = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupGorevler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupGorevGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupGorevYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupGorevDisaAktar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupAliskanlikDisaAktar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupRaporDisaAktar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageAliskanliklar = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupAliskanliklar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupAliskanlikGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPagePlan = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupPlan = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupPlanGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupPlanYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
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
        ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnGorevYeni, btnGorevDuzenle, btnGorevSil, btnGorevTamamla, btnGorevYenile, btnAliskanlikYeni, btnAliskanlikDuzenle, btnAliskanlikSil, btnAliskanlikIsaretle, btnAliskanlikIsaretiKaldir, btnAliskanlikYenile, btnPlanYeni, btnPlanDuzenle, btnPlanSil, btnPlanBugun, btnPlanGun, btnPlanHafta, btnPlanAy, btnPlanYenile, btnPlanGunumuPlanla, btnGorevDogalDil, btnGorevExcel, btnGorevPdf, btnAliskanlikExcel, btnAliskanlikPdf, btnRaporOnceki, btnRaporBuHafta, btnRaporSonraki, btnRaporYenile, btnRaporExcel, btnRaporPdf });
        ribbonControl.Location = new Point(0, 0);
        ribbonControl.MaxItemId = 32;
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
        // btnPlanYeni
        //
        btnPlanYeni.Caption = "Yeni Plan";
        btnPlanYeni.Id = 12;
        btnPlanYeni.ImageOptions.ImageUri.Uri = "Add";
        btnPlanYeni.Name = "btnPlanYeni";
        btnPlanYeni.ItemClick += btnPlanYeni_ItemClick;
        //
        // btnPlanDuzenle
        //
        btnPlanDuzenle.Caption = "Düzenle";
        btnPlanDuzenle.Id = 13;
        btnPlanDuzenle.ImageOptions.ImageUri.Uri = "Edit";
        btnPlanDuzenle.Name = "btnPlanDuzenle";
        btnPlanDuzenle.ItemClick += btnPlanDuzenle_ItemClick;
        //
        // btnPlanSil
        //
        btnPlanSil.Caption = "Sil";
        btnPlanSil.Id = 14;
        btnPlanSil.ImageOptions.ImageUri.Uri = "Delete";
        btnPlanSil.Name = "btnPlanSil";
        btnPlanSil.ItemClick += btnPlanSil_ItemClick;
        //
        // btnPlanBugun
        //
        btnPlanBugun.Caption = "Bugün";
        btnPlanBugun.Id = 15;
        btnPlanBugun.ImageOptions.ImageUri.Uri = "Today";
        btnPlanBugun.Name = "btnPlanBugun";
        btnPlanBugun.ItemClick += btnPlanBugun_ItemClick;
        //
        // btnPlanGun
        //
        btnPlanGun.Caption = "Gün";
        btnPlanGun.Id = 16;
        btnPlanGun.ImageOptions.ImageUri.Uri = "DayView";
        btnPlanGun.Name = "btnPlanGun";
        btnPlanGun.ItemClick += btnPlanGun_ItemClick;
        //
        // btnPlanHafta
        //
        btnPlanHafta.Caption = "Hafta";
        btnPlanHafta.Id = 17;
        btnPlanHafta.ImageOptions.ImageUri.Uri = "FullWeekView";
        btnPlanHafta.Name = "btnPlanHafta";
        btnPlanHafta.ItemClick += btnPlanHafta_ItemClick;
        //
        // btnPlanAy
        //
        btnPlanAy.Caption = "Ay";
        btnPlanAy.Id = 18;
        btnPlanAy.ImageOptions.ImageUri.Uri = "MonthView";
        btnPlanAy.Name = "btnPlanAy";
        btnPlanAy.ItemClick += btnPlanAy_ItemClick;
        //
        // btnPlanYenile
        //
        btnPlanYenile.Caption = "Yenile";
        btnPlanYenile.Id = 19;
        btnPlanYenile.ImageOptions.ImageUri.Uri = "Refresh";
        btnPlanYenile.Name = "btnPlanYenile";
        btnPlanYenile.ItemClick += btnPlanYenile_ItemClick;
        //
        // btnPlanGunumuPlanla
        //
        btnPlanGunumuPlanla.Caption = "Günümü Planla";
        btnPlanGunumuPlanla.Id = 20;
        btnPlanGunumuPlanla.ImageOptions.ImageUri.Uri = "Task";
        btnPlanGunumuPlanla.Name = "btnPlanGunumuPlanla";
        btnPlanGunumuPlanla.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnPlanGunumuPlanla.Hint = "Takvimde seçili gün için açık görevlerinizden yapay zekayla plan önerisi alın.";
        btnPlanGunumuPlanla.ItemClick += btnPlanGunumuPlanla_ItemClick;
        //
        // btnGorevDogalDil
        //
        btnGorevDogalDil.Caption = "Doğal Dille Ekle";
        btnGorevDogalDil.Id = 21;
        btnGorevDogalDil.ImageOptions.ImageUri.Uri = "AddItem";
        btnGorevDogalDil.Name = "btnGorevDogalDil";
        btnGorevDogalDil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnGorevDogalDil.Hint = "Görevi kendi cümlelerinizle yazın; yapay zeka başlık, tarih, öncelik ve süreyi doldursun.";
        btnGorevDogalDil.ItemClick += btnGorevDogalDil_ItemClick;
        //
        // btnGorevExcel
        //
        btnGorevExcel.Caption = "Excel'e Aktar";
        btnGorevExcel.Id = 22;
        btnGorevExcel.ImageOptions.ImageUri.Uri = "ExportToXLSX";
        btnGorevExcel.Name = "btnGorevExcel";
        btnGorevExcel.Hint = "Görev listesini Excel dosyası olarak kaydedin.";
        btnGorevExcel.ItemClick += btnGorevExcel_ItemClick;
        //
        // btnGorevPdf
        //
        btnGorevPdf.Caption = "PDF'e Aktar";
        btnGorevPdf.Id = 23;
        btnGorevPdf.ImageOptions.ImageUri.Uri = "ExportToPDF";
        btnGorevPdf.Name = "btnGorevPdf";
        btnGorevPdf.Hint = "Görev listesini PDF dosyası olarak kaydedin.";
        btnGorevPdf.ItemClick += btnGorevPdf_ItemClick;
        //
        // btnAliskanlikExcel
        //
        btnAliskanlikExcel.Caption = "Excel'e Aktar";
        btnAliskanlikExcel.Id = 24;
        btnAliskanlikExcel.ImageOptions.ImageUri.Uri = "ExportToXLSX";
        btnAliskanlikExcel.Name = "btnAliskanlikExcel";
        btnAliskanlikExcel.Hint = "Alışkanlık listesini Excel dosyası olarak kaydedin.";
        btnAliskanlikExcel.ItemClick += btnAliskanlikExcel_ItemClick;
        //
        // btnAliskanlikPdf
        //
        btnAliskanlikPdf.Caption = "PDF'e Aktar";
        btnAliskanlikPdf.Id = 25;
        btnAliskanlikPdf.ImageOptions.ImageUri.Uri = "ExportToPDF";
        btnAliskanlikPdf.Name = "btnAliskanlikPdf";
        btnAliskanlikPdf.Hint = "Alışkanlık listesini PDF dosyası olarak kaydedin.";
        btnAliskanlikPdf.ItemClick += btnAliskanlikPdf_ItemClick;
        //
        // btnRaporOnceki
        //
        btnRaporOnceki.Caption = "Önceki Hafta";
        btnRaporOnceki.Id = 26;
        btnRaporOnceki.ImageOptions.ImageUri.Uri = "Prev";
        btnRaporOnceki.Name = "btnRaporOnceki";
        btnRaporOnceki.ItemClick += btnRaporOnceki_ItemClick;
        //
        // btnRaporBuHafta
        //
        btnRaporBuHafta.Caption = "Bu Hafta";
        btnRaporBuHafta.Id = 27;
        btnRaporBuHafta.ImageOptions.ImageUri.Uri = "Today";
        btnRaporBuHafta.Name = "btnRaporBuHafta";
        btnRaporBuHafta.ItemClick += btnRaporBuHafta_ItemClick;
        //
        // btnRaporSonraki
        //
        btnRaporSonraki.Caption = "Sonraki Hafta";
        btnRaporSonraki.Id = 28;
        btnRaporSonraki.ImageOptions.ImageUri.Uri = "Next";
        btnRaporSonraki.Name = "btnRaporSonraki";
        btnRaporSonraki.ItemClick += btnRaporSonraki_ItemClick;
        //
        // btnRaporYenile
        //
        btnRaporYenile.Caption = "Yenile";
        btnRaporYenile.Id = 29;
        btnRaporYenile.ImageOptions.ImageUri.Uri = "Refresh";
        btnRaporYenile.Name = "btnRaporYenile";
        btnRaporYenile.ItemClick += btnRaporYenile_ItemClick;
        //
        // btnRaporExcel
        //
        btnRaporExcel.Caption = "Excel'e Aktar";
        btnRaporExcel.Id = 30;
        btnRaporExcel.ImageOptions.ImageUri.Uri = "ExportToXLSX";
        btnRaporExcel.Name = "btnRaporExcel";
        btnRaporExcel.Hint = "Haftalık özeti Excel dosyası olarak kaydedin.";
        btnRaporExcel.ItemClick += btnRaporExcel_ItemClick;
        //
        // btnRaporPdf
        //
        btnRaporPdf.Caption = "PDF'e Aktar";
        btnRaporPdf.Id = 31;
        btnRaporPdf.ImageOptions.ImageUri.Uri = "ExportToPDF";
        btnRaporPdf.Name = "btnRaporPdf";
        btnRaporPdf.Hint = "Haftalık özeti PDF dosyası olarak kaydedin.";
        btnRaporPdf.ItemClick += btnRaporPdf_ItemClick;
        //
        // ribbonPageGorevler
        //
        ribbonPageGorevler.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupGorevler, ribbonPageGroupGorevGorunum, ribbonPageGroupGorevYapayZeka, ribbonPageGroupGorevDisaAktar });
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
        // ribbonPageGroupGorevYapayZeka
        //
        ribbonPageGroupGorevYapayZeka.ItemLinks.Add(btnGorevDogalDil);
        ribbonPageGroupGorevYapayZeka.AllowTextClipping = false;
        ribbonPageGroupGorevYapayZeka.Name = "ribbonPageGroupGorevYapayZeka";
        ribbonPageGroupGorevYapayZeka.Text = "Yapay Zeka";
        //
        // ribbonPageGroupGorevDisaAktar
        //
        ribbonPageGroupGorevDisaAktar.ItemLinks.Add(btnGorevExcel);
        ribbonPageGroupGorevDisaAktar.ItemLinks.Add(btnGorevPdf);
        ribbonPageGroupGorevDisaAktar.Name = "ribbonPageGroupGorevDisaAktar";
        ribbonPageGroupGorevDisaAktar.Text = "Dışa Aktar";
        //
        // ribbonPageAliskanliklar
        //
        ribbonPageAliskanliklar.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupAliskanliklar, ribbonPageGroupAliskanlikGorunum, ribbonPageGroupAliskanlikDisaAktar });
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
        // ribbonPageGroupAliskanlikDisaAktar
        //
        ribbonPageGroupAliskanlikDisaAktar.ItemLinks.Add(btnAliskanlikExcel);
        ribbonPageGroupAliskanlikDisaAktar.ItemLinks.Add(btnAliskanlikPdf);
        ribbonPageGroupAliskanlikDisaAktar.Name = "ribbonPageGroupAliskanlikDisaAktar";
        ribbonPageGroupAliskanlikDisaAktar.Text = "Dışa Aktar";
        //
        // ribbonPagePlan
        //
        ribbonPagePlan.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupPlan, ribbonPageGroupPlanGorunum, ribbonPageGroupPlanYapayZeka });
        ribbonPagePlan.Name = "ribbonPagePlan";
        ribbonPagePlan.Text = "Plan";
        //
        // ribbonPageGroupPlan
        //
        ribbonPageGroupPlan.ItemLinks.Add(btnPlanYeni);
        ribbonPageGroupPlan.ItemLinks.Add(btnPlanDuzenle);
        ribbonPageGroupPlan.ItemLinks.Add(btnPlanSil);
        ribbonPageGroupPlan.Name = "ribbonPageGroupPlan";
        ribbonPageGroupPlan.Text = "Plan İşlemleri";
        //
        // ribbonPageGroupPlanGorunum
        //
        ribbonPageGroupPlanGorunum.ItemLinks.Add(btnPlanBugun);
        ribbonPageGroupPlanGorunum.ItemLinks.Add(btnPlanGun, true);
        ribbonPageGroupPlanGorunum.ItemLinks.Add(btnPlanHafta);
        ribbonPageGroupPlanGorunum.ItemLinks.Add(btnPlanAy);
        ribbonPageGroupPlanGorunum.ItemLinks.Add(btnPlanYenile, true);
        ribbonPageGroupPlanGorunum.Name = "ribbonPageGroupPlanGorunum";
        ribbonPageGroupPlanGorunum.Text = "Görünüm";
        //
        // ribbonPageGroupPlanYapayZeka
        //
        ribbonPageGroupPlanYapayZeka.ItemLinks.Add(btnPlanGunumuPlanla);
        ribbonPageGroupPlanYapayZeka.AllowTextClipping = false;
        ribbonPageGroupPlanYapayZeka.Name = "ribbonPageGroupPlanYapayZeka";
        ribbonPageGroupPlanYapayZeka.Text = "Yapay Zeka";
        //
        // ribbonPageRapor
        //
        ribbonPageRapor.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupRapor, ribbonPageGroupRaporDisaAktar });
        ribbonPageRapor.Name = "ribbonPageRapor";
        ribbonPageRapor.Text = "Rapor";
        //
        // ribbonPageGroupRapor
        //
        ribbonPageGroupRapor.ItemLinks.Add(btnRaporOnceki);
        ribbonPageGroupRapor.ItemLinks.Add(btnRaporBuHafta);
        ribbonPageGroupRapor.ItemLinks.Add(btnRaporSonraki);
        ribbonPageGroupRapor.ItemLinks.Add(btnRaporYenile, true);
        ribbonPageGroupRapor.Name = "ribbonPageGroupRapor";
        ribbonPageGroupRapor.Text = "Haftalık Özet";
        //
        // ribbonPageGroupRaporDisaAktar
        //
        ribbonPageGroupRaporDisaAktar.ItemLinks.Add(btnRaporExcel);
        ribbonPageGroupRaporDisaAktar.ItemLinks.Add(btnRaporPdf);
        ribbonPageGroupRaporDisaAktar.Name = "ribbonPageGroupRaporDisaAktar";
        ribbonPageGroupRaporDisaAktar.Text = "Dışa Aktar";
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
    private DevExpress.XtraBars.BarButtonItem btnPlanYeni;
    private DevExpress.XtraBars.BarButtonItem btnPlanDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnPlanSil;
    private DevExpress.XtraBars.BarButtonItem btnPlanBugun;
    private DevExpress.XtraBars.BarButtonItem btnPlanGun;
    private DevExpress.XtraBars.BarButtonItem btnPlanHafta;
    private DevExpress.XtraBars.BarButtonItem btnPlanAy;
    private DevExpress.XtraBars.BarButtonItem btnPlanYenile;
    private DevExpress.XtraBars.BarButtonItem btnPlanGunumuPlanla;
    private DevExpress.XtraBars.BarButtonItem btnGorevDogalDil;
    private DevExpress.XtraBars.BarButtonItem btnGorevExcel;
    private DevExpress.XtraBars.BarButtonItem btnGorevPdf;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikExcel;
    private DevExpress.XtraBars.BarButtonItem btnAliskanlikPdf;
    private DevExpress.XtraBars.BarButtonItem btnRaporOnceki;
    private DevExpress.XtraBars.BarButtonItem btnRaporBuHafta;
    private DevExpress.XtraBars.BarButtonItem btnRaporSonraki;
    private DevExpress.XtraBars.BarButtonItem btnRaporYenile;
    private DevExpress.XtraBars.BarButtonItem btnRaporExcel;
    private DevExpress.XtraBars.BarButtonItem btnRaporPdf;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageGorevler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGorevler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGorevGorunum;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGorevYapayZeka;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGorevDisaAktar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupAliskanlikDisaAktar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupRaporDisaAktar;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageAliskanliklar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupAliskanliklar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupAliskanlikGorunum;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPagePlan;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupPlan;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupPlanGorunum;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupPlanYapayZeka;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageRapor;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupRapor;
    private DevExpress.XtraEditors.PanelControl panelIcerik;
}
