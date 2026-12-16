namespace SmartPlan.UI.Aliskanliklar;

partial class AliskanlikForm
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
        txtAd = new DevExpress.XtraEditors.TextEdit();
        cmbSiklik = new DevExpress.XtraEditors.ImageComboBoxEdit();
        spinHedef = new DevExpress.XtraEditors.SpinEdit();
        dateBaslangic = new DevExpress.XtraEditors.DateEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        memoAciklama = new DevExpress.XtraEditors.MemoEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        Root = new DevExpress.XtraLayout.LayoutControlGroup();
        lciAd = new DevExpress.XtraLayout.LayoutControlItem();
        lciSiklik = new DevExpress.XtraLayout.LayoutControlItem();
        lciHedef = new DevExpress.XtraLayout.LayoutControlItem();
        lciBaslangic = new DevExpress.XtraLayout.LayoutControlItem();
        lciAktif = new DevExpress.XtraLayout.LayoutControlItem();
        lciAciklama = new DevExpress.XtraLayout.LayoutControlItem();
        emptySpaceButonlar = new DevExpress.XtraLayout.EmptySpaceItem();
        lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
        lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbSiklik.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinHedef.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciAd).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciSiklik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciHedef).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslangic).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciAktif).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciAciklama).BeginInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(txtAd);
        layoutControl.Controls.Add(cmbSiklik);
        layoutControl.Controls.Add(spinHedef);
        layoutControl.Controls.Add(dateBaslangic);
        layoutControl.Controls.Add(chkAktif);
        layoutControl.Controls.Add(memoAciklama);
        layoutControl.Controls.Add(btnKaydet);
        layoutControl.Controls.Add(btnIptal);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = Root;
        layoutControl.Size = new Size(520, 320);
        layoutControl.TabIndex = 0;
        //
        // txtAd
        //
        txtAd.Location = new Point(110, 12);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 100;
        txtAd.Size = new Size(398, 20);
        txtAd.StyleController = layoutControl;
        txtAd.TabIndex = 0;
        //
        // cmbSiklik
        //
        cmbSiklik.Location = new Point(110, 36);
        cmbSiklik.Name = "cmbSiklik";
        cmbSiklik.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbSiklik.Size = new Size(148, 20);
        cmbSiklik.StyleController = layoutControl;
        cmbSiklik.TabIndex = 1;
        cmbSiklik.EditValueChanged += cmbSiklik_EditValueChanged;
        //
        // spinHedef
        //
        spinHedef.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinHedef.Location = new Point(360, 36);
        spinHedef.Name = "spinHedef";
        spinHedef.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        spinHedef.Properties.IsFloatValue = false;
        spinHedef.Properties.MaxValue = new decimal(new int[] { 7, 0, 0, 0 });
        spinHedef.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinHedef.Size = new Size(148, 20);
        spinHedef.StyleController = layoutControl;
        spinHedef.TabIndex = 2;
        //
        // dateBaslangic
        //
        dateBaslangic.EditValue = null;
        dateBaslangic.Location = new Point(110, 60);
        dateBaslangic.Name = "dateBaslangic";
        dateBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBaslangic.Size = new Size(148, 20);
        dateBaslangic.StyleController = layoutControl;
        dateBaslangic.TabIndex = 3;
        //
        // chkAktif
        //
        chkAktif.Location = new Point(262, 60);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif (pasif alışkanlıklar işaretlenemez)";
        chkAktif.Size = new Size(246, 20);
        chkAktif.StyleController = layoutControl;
        chkAktif.TabIndex = 4;
        //
        // memoAciklama
        //
        memoAciklama.Location = new Point(12, 100);
        memoAciklama.Name = "memoAciklama";
        memoAciklama.Properties.MaxLength = 1000;
        memoAciklama.Size = new Size(496, 178);
        memoAciklama.StyleController = layoutControl;
        memoAciklama.TabIndex = 5;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(308, 282);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(96, 26);
        btnKaydet.StyleController = layoutControl;
        btnKaydet.TabIndex = 6;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(408, 282);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 26);
        btnIptal.StyleController = layoutControl;
        btnIptal.TabIndex = 7;
        btnIptal.Text = "İptal";
        //
        // Root
        //
        Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Root.GroupBordersVisible = false;
        Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciAd, lciSiklik, lciHedef, lciBaslangic, lciAktif, lciAciklama, emptySpaceButonlar, lciKaydet, lciIptal });
        Root.Name = "Root";
        Root.Size = new Size(520, 320);
        Root.TextVisible = false;
        //
        // lciAd
        //
        lciAd.Control = txtAd;
        lciAd.Location = new Point(0, 0);
        lciAd.Name = "lciAd";
        lciAd.Size = new Size(500, 24);
        lciAd.Text = "Ad";
        lciAd.TextSize = new Size(86, 13);
        //
        // lciSiklik
        //
        lciSiklik.Control = cmbSiklik;
        lciSiklik.Location = new Point(0, 24);
        lciSiklik.Name = "lciSiklik";
        lciSiklik.Size = new Size(250, 24);
        lciSiklik.Text = "Sıklık";
        lciSiklik.TextSize = new Size(86, 13);
        //
        // lciHedef
        //
        lciHedef.Control = spinHedef;
        lciHedef.Location = new Point(250, 24);
        lciHedef.Name = "lciHedef";
        lciHedef.Size = new Size(250, 24);
        lciHedef.Text = "Haftada kaç kez";
        lciHedef.TextSize = new Size(86, 13);
        //
        // lciBaslangic
        //
        lciBaslangic.Control = dateBaslangic;
        lciBaslangic.Location = new Point(0, 48);
        lciBaslangic.Name = "lciBaslangic";
        lciBaslangic.Size = new Size(250, 24);
        lciBaslangic.Text = "Başlangıç";
        lciBaslangic.TextSize = new Size(86, 13);
        //
        // lciAktif
        //
        lciAktif.Control = chkAktif;
        lciAktif.Location = new Point(250, 48);
        lciAktif.Name = "lciAktif";
        lciAktif.Size = new Size(250, 24);
        lciAktif.TextVisible = false;
        //
        // lciAciklama
        //
        lciAciklama.Control = memoAciklama;
        lciAciklama.Location = new Point(0, 72);
        lciAciklama.Name = "lciAciklama";
        lciAciklama.Size = new Size(500, 198);
        lciAciklama.Text = "Açıklama";
        lciAciklama.TextLocation = DevExpress.Utils.Locations.Top;
        lciAciklama.TextSize = new Size(86, 13);
        //
        // emptySpaceButonlar
        //
        emptySpaceButonlar.Location = new Point(0, 270);
        emptySpaceButonlar.Name = "emptySpaceButonlar";
        emptySpaceButonlar.Size = new Size(296, 30);
        //
        // lciKaydet
        //
        lciKaydet.Control = btnKaydet;
        lciKaydet.Location = new Point(296, 270);
        lciKaydet.Name = "lciKaydet";
        lciKaydet.Size = new Size(100, 30);
        lciKaydet.TextVisible = false;
        //
        // lciIptal
        //
        lciIptal.Control = btnIptal;
        lciIptal.Location = new Point(396, 270);
        lciIptal.Name = "lciIptal";
        lciIptal.Size = new Size(104, 30);
        lciIptal.TextVisible = false;
        //
        // AliskanlikForm
        //
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(520, 320);
        Controls.Add(layoutControl);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(460, 300);
        Name = "AliskanlikForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Alışkanlık";
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbSiklik.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinHedef.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)Root).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciAd).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciSiklik).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciHedef).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslangic).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciAktif).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciAciklama).EndInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup Root;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.ImageComboBoxEdit cmbSiklik;
    private DevExpress.XtraEditors.SpinEdit spinHedef;
    private DevExpress.XtraEditors.DateEdit dateBaslangic;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
    private DevExpress.XtraEditors.MemoEdit memoAciklama;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraLayout.LayoutControlItem lciAd;
    private DevExpress.XtraLayout.LayoutControlItem lciSiklik;
    private DevExpress.XtraLayout.LayoutControlItem lciHedef;
    private DevExpress.XtraLayout.LayoutControlItem lciBaslangic;
    private DevExpress.XtraLayout.LayoutControlItem lciAktif;
    private DevExpress.XtraLayout.LayoutControlItem lciAciklama;
    private DevExpress.XtraLayout.EmptySpaceItem emptySpaceButonlar;
    private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
    private DevExpress.XtraLayout.LayoutControlItem lciIptal;
}
