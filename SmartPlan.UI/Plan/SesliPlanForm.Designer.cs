namespace SmartPlan.UI.Plan;

partial class SesliPlanForm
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
        if (disposing)
        {
            _kaydedici.Dispose();
            components?.Dispose();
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
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        btnKayit = new DevExpress.XtraEditors.SimpleButton();
        lblSure = new DevExpress.XtraEditors.LabelControl();
        progressSeviye = new DevExpress.XtraEditors.ProgressBarControl();
        dateGun = new DevExpress.XtraEditors.DateEdit();
        memoMetin = new DevExpress.XtraEditors.MemoEdit();
        btnPlanla = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        Root = new DevExpress.XtraLayout.LayoutControlGroup();
        lciBilgi = new DevExpress.XtraLayout.LayoutControlItem();
        lciKayit = new DevExpress.XtraLayout.LayoutControlItem();
        lciSure = new DevExpress.XtraLayout.LayoutControlItem();
        lciSeviye = new DevExpress.XtraLayout.LayoutControlItem();
        lciGun = new DevExpress.XtraLayout.LayoutControlItem();
        lciMetin = new DevExpress.XtraLayout.LayoutControlItem();
        emptySpaceButonlar = new DevExpress.XtraLayout.EmptySpaceItem();
        lciPlanla = new DevExpress.XtraLayout.LayoutControlItem();
        lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)progressSeviye.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateGun.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateGun.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoMetin.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBilgi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciKayit).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciSure).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciSeviye).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciGun).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciMetin).BeginInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciPlanla).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(lblBilgi);
        layoutControl.Controls.Add(btnKayit);
        layoutControl.Controls.Add(lblSure);
        layoutControl.Controls.Add(progressSeviye);
        layoutControl.Controls.Add(dateGun);
        layoutControl.Controls.Add(memoMetin);
        layoutControl.Controls.Add(btnPlanla);
        layoutControl.Controls.Add(btnIptal);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = Root;
        layoutControl.Size = new Size(560, 380);
        layoutControl.TabIndex = 0;
        //
        // lblBilgi
        //
        lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblBilgi.Location = new Point(12, 12);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(536, 52);
        lblBilgi.StyleController = layoutControl;
        lblBilgi.TabIndex = 0;
        lblBilgi.Text = "Gününüzü anlatın: neler yapacaksınız, hangi saatlerde nerede olacaksınız?\r\nÖrnek: \"Sabah 9'da dersim var, öğlen annemle yemek yiyeceğim, öğleden sonra raporu bitirmem lazım, akşam 7'de spora gideceğim.\"\r\nKayıt yazıya döküldükten sonra metni kontrol edip düzeltebilirsiniz.";
        //
        // btnKayit
        //
        btnKayit.Location = new Point(12, 68);
        btnKayit.Name = "btnKayit";
        btnKayit.Size = new Size(150, 36);
        btnKayit.StyleController = layoutControl;
        btnKayit.TabIndex = 1;
        btnKayit.Text = "Kaydı Başlat";
        btnKayit.ToolTip = "Mikrofonla konuşarak gününüzü anlatın (en fazla 3 dakika).";
        btnKayit.Click += btnKayit_Click;
        //
        // lblSure
        //
        lblSure.Appearance.Options.UseTextOptions = true;
        lblSure.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblSure.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblSure.Location = new Point(166, 68);
        lblSure.Name = "lblSure";
        lblSure.Size = new Size(90, 36);
        lblSure.StyleController = layoutControl;
        lblSure.TabIndex = 2;
        lblSure.Text = "00:00 / 03:00";
        //
        // progressSeviye
        //
        progressSeviye.Location = new Point(260, 78);
        progressSeviye.Name = "progressSeviye";
        progressSeviye.Properties.ShowTitle = false;
        progressSeviye.Size = new Size(110, 16);
        progressSeviye.StyleController = layoutControl;
        progressSeviye.TabIndex = 3;
        progressSeviye.ToolTip = "Mikrofon ses seviyesi";
        //
        // dateGun
        //
        dateGun.EditValue = null;
        dateGun.Location = new Point(410, 74);
        dateGun.Name = "dateGun";
        dateGun.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateGun.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateGun.Properties.DisplayFormat.FormatString = "d MMMM yyyy, dddd";
        dateGun.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dateGun.Properties.EditFormat.FormatString = "dd.MM.yyyy";
        dateGun.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        dateGun.Properties.MaskSettings.Set("mask", "dd.MM.yyyy");
        dateGun.Size = new Size(138, 20);
        dateGun.StyleController = layoutControl;
        dateGun.TabIndex = 4;
        //
        // memoMetin
        //
        memoMetin.Location = new Point(12, 108);
        memoMetin.Name = "memoMetin";
        memoMetin.Properties.MaxLength = 4000;
        memoMetin.Properties.NullValuePrompt = "Kaydınız burada yazıya dökülür. İsterseniz gününüzü doğrudan buraya da yazabilirsiniz.";
        memoMetin.Size = new Size(536, 216);
        memoMetin.StyleController = layoutControl;
        memoMetin.TabIndex = 5;
        //
        // btnPlanla
        //
        btnPlanla.Location = new Point(328, 338);
        btnPlanla.Name = "btnPlanla";
        btnPlanla.Size = new Size(116, 26);
        btnPlanla.StyleController = layoutControl;
        btnPlanla.TabIndex = 6;
        btnPlanla.Text = "Günü Planla";
        btnPlanla.Click += btnPlanla_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(448, 338);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 26);
        btnIptal.StyleController = layoutControl;
        btnIptal.TabIndex = 7;
        btnIptal.Text = "Vazgeç";
        //
        // Root
        //
        Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Root.GroupBordersVisible = false;
        Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciBilgi, lciKayit, lciSure, lciSeviye, lciGun, lciMetin, emptySpaceButonlar, lciPlanla, lciIptal });
        Root.Name = "Root";
        Root.Size = new Size(560, 380);
        Root.TextVisible = false;
        //
        // lciBilgi
        //
        lciBilgi.Control = lblBilgi;
        lciBilgi.Location = new Point(0, 0);
        lciBilgi.Name = "lciBilgi";
        lciBilgi.Size = new Size(540, 56);
        lciBilgi.TextVisible = false;
        //
        // lciKayit
        //
        lciKayit.Control = btnKayit;
        lciKayit.Location = new Point(0, 56);
        lciKayit.MaxSize = new Size(154, 40);
        lciKayit.MinSize = new Size(154, 40);
        lciKayit.Name = "lciKayit";
        lciKayit.Size = new Size(154, 40);
        lciKayit.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciKayit.TextVisible = false;
        //
        // lciSure
        //
        lciSure.Control = lblSure;
        lciSure.Location = new Point(154, 56);
        lciSure.MaxSize = new Size(94, 40);
        lciSure.MinSize = new Size(94, 40);
        lciSure.Name = "lciSure";
        lciSure.Size = new Size(94, 40);
        lciSure.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciSure.TextVisible = false;
        //
        // lciSeviye
        //
        lciSeviye.Control = progressSeviye;
        lciSeviye.ContentVertAlignment = DevExpress.Utils.VertAlignment.Center;
        lciSeviye.Location = new Point(248, 56);
        lciSeviye.Name = "lciSeviye";
        lciSeviye.Size = new Size(114, 40);
        lciSeviye.TextVisible = false;
        //
        // lciGun
        //
        lciGun.Control = dateGun;
        lciGun.ContentVertAlignment = DevExpress.Utils.VertAlignment.Center;
        lciGun.Location = new Point(362, 56);
        lciGun.MaxSize = new Size(178, 40);
        lciGun.MinSize = new Size(178, 40);
        lciGun.Name = "lciGun";
        lciGun.Size = new Size(178, 40);
        lciGun.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        lciGun.Text = "Gün";
        lciGun.TextSize = new Size(30, 13);
        //
        // lciMetin
        //
        lciMetin.Control = memoMetin;
        lciMetin.Location = new Point(0, 96);
        lciMetin.Name = "lciMetin";
        lciMetin.Size = new Size(540, 220);
        lciMetin.TextVisible = false;
        //
        // emptySpaceButonlar
        //
        emptySpaceButonlar.Location = new Point(0, 316);
        emptySpaceButonlar.Name = "emptySpaceButonlar";
        emptySpaceButonlar.Size = new Size(316, 44);
        //
        // lciPlanla
        //
        lciPlanla.Control = btnPlanla;
        lciPlanla.Location = new Point(316, 316);
        lciPlanla.Name = "lciPlanla";
        lciPlanla.Size = new Size(120, 44);
        lciPlanla.TextVisible = false;
        //
        // lciIptal
        //
        lciIptal.Control = btnIptal;
        lciIptal.Location = new Point(436, 316);
        lciIptal.Name = "lciIptal";
        lciIptal.Size = new Size(104, 44);
        lciIptal.TextVisible = false;
        //
        // SesliPlanForm
        //
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(560, 380);
        Controls.Add(layoutControl);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(500, 340);
        Name = "SesliPlanForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sesle Planla";
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)progressSeviye.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateGun.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateGun.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoMetin.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)Root).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBilgi).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciKayit).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciSure).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciSeviye).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciGun).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciMetin).EndInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciPlanla).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup Root;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.SimpleButton btnKayit;
    private DevExpress.XtraEditors.LabelControl lblSure;
    private DevExpress.XtraEditors.ProgressBarControl progressSeviye;
    private DevExpress.XtraEditors.DateEdit dateGun;
    private DevExpress.XtraEditors.MemoEdit memoMetin;
    private DevExpress.XtraEditors.SimpleButton btnPlanla;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraLayout.LayoutControlItem lciBilgi;
    private DevExpress.XtraLayout.LayoutControlItem lciKayit;
    private DevExpress.XtraLayout.LayoutControlItem lciSure;
    private DevExpress.XtraLayout.LayoutControlItem lciSeviye;
    private DevExpress.XtraLayout.LayoutControlItem lciGun;
    private DevExpress.XtraLayout.LayoutControlItem lciMetin;
    private DevExpress.XtraLayout.EmptySpaceItem emptySpaceButonlar;
    private DevExpress.XtraLayout.LayoutControlItem lciPlanla;
    private DevExpress.XtraLayout.LayoutControlItem lciIptal;
}
