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
        ribbonPageGorevler = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupGorevler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageAliskanliklar = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupAliskanliklar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPagePlan = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupPlan = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageRapor = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupRapor = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
        SuspendLayout();
        //
        // ribbonControl
        //
        ribbonControl.ExpandCollapseItem.Id = 0;
        ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem });
        ribbonControl.Location = new Point(0, 0);
        ribbonControl.MaxItemId = 1;
        ribbonControl.Name = "ribbonControl";
        ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageGorevler, ribbonPageAliskanliklar, ribbonPagePlan, ribbonPageRapor });
        ribbonControl.Size = new Size(1000, 158);
        //
        // ribbonPageGorevler
        //
        ribbonPageGorevler.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupGorevler });
        ribbonPageGorevler.Name = "ribbonPageGorevler";
        ribbonPageGorevler.Text = "Görevler";
        //
        // ribbonPageGroupGorevler
        //
        ribbonPageGroupGorevler.Name = "ribbonPageGroupGorevler";
        ribbonPageGroupGorevler.Text = "Görev İşlemleri";
        //
        // ribbonPageAliskanliklar
        //
        ribbonPageAliskanliklar.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupAliskanliklar });
        ribbonPageAliskanliklar.Name = "ribbonPageAliskanliklar";
        ribbonPageAliskanliklar.Text = "Alışkanlıklar";
        //
        // ribbonPageGroupAliskanliklar
        //
        ribbonPageGroupAliskanliklar.Name = "ribbonPageGroupAliskanliklar";
        ribbonPageGroupAliskanliklar.Text = "Alışkanlık İşlemleri";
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
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(ribbonControl);
        Name = "MainForm";
        Ribbon = ribbonControl;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SmartPlan AI";
        ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageGorevler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGorevler;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageAliskanliklar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupAliskanliklar;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPagePlan;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupPlan;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageRapor;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupRapor;
}
