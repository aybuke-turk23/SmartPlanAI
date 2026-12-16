namespace SmartPlan.UI.Gorevler;

partial class GorevForm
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
        txtBaslik = new DevExpress.XtraEditors.TextEdit();
        lookUpKategori = new DevExpress.XtraEditors.LookUpEdit();
        cmbOncelik = new DevExpress.XtraEditors.ImageComboBoxEdit();
        cmbDurum = new DevExpress.XtraEditors.ImageComboBoxEdit();
        dateSonTarih = new DevExpress.XtraEditors.DateEdit();
        spinSure = new DevExpress.XtraEditors.SpinEdit();
        memoAciklama = new DevExpress.XtraEditors.MemoEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        Root = new DevExpress.XtraLayout.LayoutControlGroup();
        lciBaslik = new DevExpress.XtraLayout.LayoutControlItem();
        lciKategori = new DevExpress.XtraLayout.LayoutControlItem();
        lciOncelik = new DevExpress.XtraLayout.LayoutControlItem();
        lciDurum = new DevExpress.XtraLayout.LayoutControlItem();
        lciSonTarih = new DevExpress.XtraLayout.LayoutControlItem();
        lciSure = new DevExpress.XtraLayout.LayoutControlItem();
        lciAciklama = new DevExpress.XtraLayout.LayoutControlItem();
        emptySpaceButonlar = new DevExpress.XtraLayout.EmptySpaceItem();
        lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
        lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lookUpKategori.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbOncelik.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateSonTarih.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateSonTarih.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinSure.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciKategori).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciOncelik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciDurum).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciSonTarih).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciSure).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciAciklama).BeginInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(txtBaslik);
        layoutControl.Controls.Add(lookUpKategori);
        layoutControl.Controls.Add(cmbOncelik);
        layoutControl.Controls.Add(cmbDurum);
        layoutControl.Controls.Add(dateSonTarih);
        layoutControl.Controls.Add(spinSure);
        layoutControl.Controls.Add(memoAciklama);
        layoutControl.Controls.Add(btnKaydet);
        layoutControl.Controls.Add(btnIptal);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = Root;
        layoutControl.Size = new Size(520, 360);
        layoutControl.TabIndex = 0;
        //
        // txtBaslik
        //
        txtBaslik.Location = new Point(110, 12);
        txtBaslik.Name = "txtBaslik";
        txtBaslik.Properties.MaxLength = 200;
        txtBaslik.Size = new Size(398, 20);
        txtBaslik.StyleController = layoutControl;
        txtBaslik.TabIndex = 0;
        //
        // lookUpKategori
        //
        lookUpKategori.Location = new Point(110, 36);
        lookUpKategori.Name = "lookUpKategori";
        lookUpKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
        lookUpKategori.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Kategori") });
        lookUpKategori.Properties.DisplayMember = "Ad";
        lookUpKategori.Properties.NullText = "(Kategorisiz)";
        lookUpKategori.Properties.ShowHeader = false;
        lookUpKategori.Properties.ValueMember = "Id";
        lookUpKategori.Size = new Size(398, 20);
        lookUpKategori.StyleController = layoutControl;
        lookUpKategori.TabIndex = 1;
        lookUpKategori.ButtonClick += lookUpKategori_ButtonClick;
        //
        // cmbOncelik
        //
        cmbOncelik.Location = new Point(110, 60);
        cmbOncelik.Name = "cmbOncelik";
        cmbOncelik.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbOncelik.Size = new Size(148, 20);
        cmbOncelik.StyleController = layoutControl;
        cmbOncelik.TabIndex = 2;
        //
        // cmbDurum
        //
        cmbDurum.Location = new Point(360, 60);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbDurum.Size = new Size(148, 20);
        cmbDurum.StyleController = layoutControl;
        cmbDurum.TabIndex = 3;
        //
        // dateSonTarih
        //
        dateSonTarih.EditValue = null;
        dateSonTarih.Location = new Point(110, 84);
        dateSonTarih.Name = "dateSonTarih";
        dateSonTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateSonTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateSonTarih.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
        dateSonTarih.Size = new Size(148, 20);
        dateSonTarih.StyleController = layoutControl;
        dateSonTarih.TabIndex = 4;
        //
        // spinSure
        //
        spinSure.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spinSure.Location = new Point(360, 84);
        spinSure.Name = "spinSure";
        spinSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
        spinSure.Properties.Increment = new decimal(new int[] { 15, 0, 0, 0 });
        spinSure.Properties.IsFloatValue = false;
        spinSure.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
        spinSure.Size = new Size(148, 20);
        spinSure.StyleController = layoutControl;
        spinSure.TabIndex = 5;
        //
        // memoAciklama
        //
        memoAciklama.Location = new Point(12, 124);
        memoAciklama.Name = "memoAciklama";
        memoAciklama.Properties.MaxLength = 2000;
        memoAciklama.Size = new Size(496, 194);
        memoAciklama.StyleController = layoutControl;
        memoAciklama.TabIndex = 6;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(308, 322);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(96, 26);
        btnKaydet.StyleController = layoutControl;
        btnKaydet.TabIndex = 7;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(408, 322);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 26);
        btnIptal.StyleController = layoutControl;
        btnIptal.TabIndex = 8;
        btnIptal.Text = "İptal";
        //
        // Root
        //
        Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Root.GroupBordersVisible = false;
        Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciBaslik, lciKategori, lciOncelik, lciDurum, lciSonTarih, lciSure, lciAciklama, emptySpaceButonlar, lciKaydet, lciIptal });
        Root.Name = "Root";
        Root.Size = new Size(520, 360);
        Root.TextVisible = false;
        //
        // lciBaslik
        //
        lciBaslik.Control = txtBaslik;
        lciBaslik.Location = new Point(0, 0);
        lciBaslik.Name = "lciBaslik";
        lciBaslik.Size = new Size(500, 24);
        lciBaslik.Text = "Başlık";
        lciBaslik.TextSize = new Size(86, 13);
        //
        // lciKategori
        //
        lciKategori.Control = lookUpKategori;
        lciKategori.Location = new Point(0, 24);
        lciKategori.Name = "lciKategori";
        lciKategori.Size = new Size(500, 24);
        lciKategori.Text = "Kategori";
        lciKategori.TextSize = new Size(86, 13);
        //
        // lciOncelik
        //
        lciOncelik.Control = cmbOncelik;
        lciOncelik.Location = new Point(0, 48);
        lciOncelik.Name = "lciOncelik";
        lciOncelik.Size = new Size(250, 24);
        lciOncelik.Text = "Öncelik";
        lciOncelik.TextSize = new Size(86, 13);
        //
        // lciDurum
        //
        lciDurum.Control = cmbDurum;
        lciDurum.Location = new Point(250, 48);
        lciDurum.Name = "lciDurum";
        lciDurum.Size = new Size(250, 24);
        lciDurum.Text = "Durum";
        lciDurum.TextSize = new Size(86, 13);
        //
        // lciSonTarih
        //
        lciSonTarih.Control = dateSonTarih;
        lciSonTarih.Location = new Point(0, 72);
        lciSonTarih.Name = "lciSonTarih";
        lciSonTarih.Size = new Size(250, 24);
        lciSonTarih.Text = "Son tarih";
        lciSonTarih.TextSize = new Size(86, 13);
        //
        // lciSure
        //
        lciSure.Control = spinSure;
        lciSure.Location = new Point(250, 72);
        lciSure.Name = "lciSure";
        lciSure.Size = new Size(250, 24);
        lciSure.Text = "Tahmini süre (dk)";
        lciSure.TextSize = new Size(86, 13);
        //
        // lciAciklama
        //
        lciAciklama.Control = memoAciklama;
        lciAciklama.Location = new Point(0, 96);
        lciAciklama.Name = "lciAciklama";
        lciAciklama.Size = new Size(500, 214);
        lciAciklama.Text = "Açıklama";
        lciAciklama.TextLocation = DevExpress.Utils.Locations.Top;
        lciAciklama.TextSize = new Size(86, 13);
        //
        // emptySpaceButonlar
        //
        emptySpaceButonlar.Location = new Point(0, 310);
        emptySpaceButonlar.Name = "emptySpaceButonlar";
        emptySpaceButonlar.Size = new Size(296, 30);
        //
        // lciKaydet
        //
        lciKaydet.Control = btnKaydet;
        lciKaydet.Location = new Point(296, 310);
        lciKaydet.Name = "lciKaydet";
        lciKaydet.Size = new Size(100, 30);
        lciKaydet.TextVisible = false;
        //
        // lciIptal
        //
        lciIptal.Control = btnIptal;
        lciIptal.Location = new Point(396, 310);
        lciIptal.Name = "lciIptal";
        lciIptal.Size = new Size(104, 30);
        lciIptal.TextVisible = false;
        //
        // GorevForm
        //
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(520, 360);
        Controls.Add(layoutControl);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(460, 340);
        Name = "GorevForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Görev";
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lookUpKategori.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbOncelik.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateSonTarih.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateSonTarih.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinSure.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)Root).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciKategori).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciOncelik).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciDurum).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciSonTarih).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciSure).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciAciklama).EndInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup Root;
    private DevExpress.XtraEditors.TextEdit txtBaslik;
    private DevExpress.XtraEditors.LookUpEdit lookUpKategori;
    private DevExpress.XtraEditors.ImageComboBoxEdit cmbOncelik;
    private DevExpress.XtraEditors.ImageComboBoxEdit cmbDurum;
    private DevExpress.XtraEditors.DateEdit dateSonTarih;
    private DevExpress.XtraEditors.SpinEdit spinSure;
    private DevExpress.XtraEditors.MemoEdit memoAciklama;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraLayout.LayoutControlItem lciBaslik;
    private DevExpress.XtraLayout.LayoutControlItem lciKategori;
    private DevExpress.XtraLayout.LayoutControlItem lciOncelik;
    private DevExpress.XtraLayout.LayoutControlItem lciDurum;
    private DevExpress.XtraLayout.LayoutControlItem lciSonTarih;
    private DevExpress.XtraLayout.LayoutControlItem lciSure;
    private DevExpress.XtraLayout.LayoutControlItem lciAciklama;
    private DevExpress.XtraLayout.EmptySpaceItem emptySpaceButonlar;
    private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
    private DevExpress.XtraLayout.LayoutControlItem lciIptal;
}
