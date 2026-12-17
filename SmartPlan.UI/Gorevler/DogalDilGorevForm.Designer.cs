namespace SmartPlan.UI.Gorevler;

partial class DogalDilGorevForm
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
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        memoMetin = new DevExpress.XtraEditors.MemoEdit();
        btnOlustur = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        Root = new DevExpress.XtraLayout.LayoutControlGroup();
        lciBilgi = new DevExpress.XtraLayout.LayoutControlItem();
        lciMetin = new DevExpress.XtraLayout.LayoutControlItem();
        emptySpaceButonlar = new DevExpress.XtraLayout.EmptySpaceItem();
        lciOlustur = new DevExpress.XtraLayout.LayoutControlItem();
        lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)memoMetin.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBilgi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciMetin).BeginInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciOlustur).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(lblBilgi);
        layoutControl.Controls.Add(memoMetin);
        layoutControl.Controls.Add(btnOlustur);
        layoutControl.Controls.Add(btnIptal);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = Root;
        layoutControl.Size = new Size(520, 260);
        layoutControl.TabIndex = 0;
        //
        // lblBilgi
        //
        lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblBilgi.Location = new Point(12, 12);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(496, 39);
        lblBilgi.StyleController = layoutControl;
        lblBilgi.TabIndex = 0;
        lblBilgi.Text = "Görevi kendi cümlelerinizle yazın; yapay zeka başlığı, tarihi, önceliği ve süreyi çıkarsın.\r\nÖrnek: \"Cuma 17:00'ye kadar fizik raporunu bitir, yaklaşık 2 saat sürer, önemli\"\r\nKaydetmeden önce görev formunda kontrol edebilirsiniz.";
        //
        // memoMetin
        //
        memoMetin.Location = new Point(12, 55);
        memoMetin.Name = "memoMetin";
        memoMetin.Properties.MaxLength = 1000;
        memoMetin.Size = new Size(496, 159);
        memoMetin.StyleController = layoutControl;
        memoMetin.TabIndex = 1;
        memoMetin.KeyDown += memoMetin_KeyDown;
        //
        // btnOlustur
        //
        btnOlustur.Location = new Point(288, 218);
        btnOlustur.Name = "btnOlustur";
        btnOlustur.Size = new Size(116, 26);
        btnOlustur.StyleController = layoutControl;
        btnOlustur.TabIndex = 2;
        btnOlustur.Text = "Görev Oluştur";
        btnOlustur.ToolTip = "Ctrl+Enter";
        btnOlustur.Click += btnOlustur_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(408, 218);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 26);
        btnIptal.StyleController = layoutControl;
        btnIptal.TabIndex = 3;
        btnIptal.Text = "Vazgeç";
        //
        // Root
        //
        Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Root.GroupBordersVisible = false;
        Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciBilgi, lciMetin, emptySpaceButonlar, lciOlustur, lciIptal });
        Root.Name = "Root";
        Root.Size = new Size(520, 260);
        Root.TextVisible = false;
        //
        // lciBilgi
        //
        lciBilgi.Control = lblBilgi;
        lciBilgi.Location = new Point(0, 0);
        lciBilgi.Name = "lciBilgi";
        lciBilgi.Size = new Size(500, 43);
        lciBilgi.TextVisible = false;
        //
        // lciMetin
        //
        lciMetin.Control = memoMetin;
        lciMetin.Location = new Point(0, 43);
        lciMetin.Name = "lciMetin";
        lciMetin.Size = new Size(500, 163);
        lciMetin.TextVisible = false;
        //
        // emptySpaceButonlar
        //
        emptySpaceButonlar.Location = new Point(0, 206);
        emptySpaceButonlar.Name = "emptySpaceButonlar";
        emptySpaceButonlar.Size = new Size(276, 30);
        //
        // lciOlustur
        //
        lciOlustur.Control = btnOlustur;
        lciOlustur.Location = new Point(276, 206);
        lciOlustur.Name = "lciOlustur";
        lciOlustur.Size = new Size(120, 30);
        lciOlustur.TextVisible = false;
        //
        // lciIptal
        //
        lciIptal.Control = btnIptal;
        lciIptal.Location = new Point(396, 206);
        lciIptal.Name = "lciIptal";
        lciIptal.Size = new Size(104, 30);
        lciIptal.TextVisible = false;
        //
        // DogalDilGorevForm
        //
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(520, 260);
        Controls.Add(layoutControl);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(420, 240);
        Name = "DogalDilGorevForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Doğal Dille Görev Ekle";
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)memoMetin.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)Root).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBilgi).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciMetin).EndInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciOlustur).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup Root;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.MemoEdit memoMetin;
    private DevExpress.XtraEditors.SimpleButton btnOlustur;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraLayout.LayoutControlItem lciBilgi;
    private DevExpress.XtraLayout.LayoutControlItem lciMetin;
    private DevExpress.XtraLayout.EmptySpaceItem emptySpaceButonlar;
    private DevExpress.XtraLayout.LayoutControlItem lciOlustur;
    private DevExpress.XtraLayout.LayoutControlItem lciIptal;
}
