namespace SmartPlan.UI.Plan;

partial class PlanForm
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
        lookUpGorev = new DevExpress.XtraEditors.LookUpEdit();
        dateBaslangic = new DevExpress.XtraEditors.DateEdit();
        dateBitis = new DevExpress.XtraEditors.DateEdit();
        memoNotlar = new DevExpress.XtraEditors.MemoEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        Root = new DevExpress.XtraLayout.LayoutControlGroup();
        lciBaslik = new DevExpress.XtraLayout.LayoutControlItem();
        lciGorev = new DevExpress.XtraLayout.LayoutControlItem();
        lciBaslangic = new DevExpress.XtraLayout.LayoutControlItem();
        lciBitis = new DevExpress.XtraLayout.LayoutControlItem();
        lciNotlar = new DevExpress.XtraLayout.LayoutControlItem();
        emptySpaceButonlar = new DevExpress.XtraLayout.EmptySpaceItem();
        lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
        lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lookUpGorev.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoNotlar.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciGorev).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslangic).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciBitis).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciNotlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(txtBaslik);
        layoutControl.Controls.Add(lookUpGorev);
        layoutControl.Controls.Add(dateBaslangic);
        layoutControl.Controls.Add(dateBitis);
        layoutControl.Controls.Add(memoNotlar);
        layoutControl.Controls.Add(btnKaydet);
        layoutControl.Controls.Add(btnIptal);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = Root;
        layoutControl.Size = new Size(520, 300);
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
        // lookUpGorev
        //
        lookUpGorev.Location = new Point(110, 36);
        lookUpGorev.Name = "lookUpGorev";
        lookUpGorev.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
        lookUpGorev.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Baslik", "Görev") });
        lookUpGorev.Properties.DisplayMember = "Baslik";
        lookUpGorev.Properties.NullText = "(Göreve bağlı değil)";
        lookUpGorev.Properties.ShowHeader = false;
        lookUpGorev.Properties.ValueMember = "Id";
        lookUpGorev.Size = new Size(398, 20);
        lookUpGorev.StyleController = layoutControl;
        lookUpGorev.TabIndex = 1;
        lookUpGorev.ButtonClick += lookUpGorev_ButtonClick;
        lookUpGorev.EditValueChanged += lookUpGorev_EditValueChanged;
        //
        // dateBaslangic
        //
        dateBaslangic.EditValue = null;
        dateBaslangic.Location = new Point(110, 60);
        dateBaslangic.Name = "dateBaslangic";
        dateBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBaslangic.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
        dateBaslangic.Size = new Size(148, 20);
        dateBaslangic.StyleController = layoutControl;
        dateBaslangic.TabIndex = 2;
        dateBaslangic.EditValueChanging += dateBaslangic_EditValueChanging;
        //
        // dateBitis
        //
        dateBitis.EditValue = null;
        dateBitis.Location = new Point(360, 60);
        dateBitis.Name = "dateBitis";
        dateBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBitis.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
        dateBitis.Size = new Size(148, 20);
        dateBitis.StyleController = layoutControl;
        dateBitis.TabIndex = 3;
        //
        // memoNotlar
        //
        memoNotlar.Location = new Point(12, 100);
        memoNotlar.Name = "memoNotlar";
        memoNotlar.Properties.MaxLength = 1000;
        memoNotlar.Size = new Size(496, 158);
        memoNotlar.StyleController = layoutControl;
        memoNotlar.TabIndex = 4;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(308, 262);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(96, 26);
        btnKaydet.StyleController = layoutControl;
        btnKaydet.TabIndex = 5;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(408, 262);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 26);
        btnIptal.StyleController = layoutControl;
        btnIptal.TabIndex = 6;
        btnIptal.Text = "İptal";
        //
        // Root
        //
        Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        Root.GroupBordersVisible = false;
        Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciBaslik, lciGorev, lciBaslangic, lciBitis, lciNotlar, emptySpaceButonlar, lciKaydet, lciIptal });
        Root.Name = "Root";
        Root.Size = new Size(520, 300);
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
        // lciGorev
        //
        lciGorev.Control = lookUpGorev;
        lciGorev.Location = new Point(0, 24);
        lciGorev.Name = "lciGorev";
        lciGorev.Size = new Size(500, 24);
        lciGorev.Text = "Görev";
        lciGorev.TextSize = new Size(86, 13);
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
        // lciBitis
        //
        lciBitis.Control = dateBitis;
        lciBitis.Location = new Point(250, 48);
        lciBitis.Name = "lciBitis";
        lciBitis.Size = new Size(250, 24);
        lciBitis.Text = "Bitiş";
        lciBitis.TextSize = new Size(86, 13);
        //
        // lciNotlar
        //
        lciNotlar.Control = memoNotlar;
        lciNotlar.Location = new Point(0, 72);
        lciNotlar.Name = "lciNotlar";
        lciNotlar.Size = new Size(500, 178);
        lciNotlar.Text = "Notlar";
        lciNotlar.TextLocation = DevExpress.Utils.Locations.Top;
        lciNotlar.TextSize = new Size(86, 13);
        //
        // emptySpaceButonlar
        //
        emptySpaceButonlar.Location = new Point(0, 250);
        emptySpaceButonlar.Name = "emptySpaceButonlar";
        emptySpaceButonlar.Size = new Size(296, 30);
        //
        // lciKaydet
        //
        lciKaydet.Control = btnKaydet;
        lciKaydet.Location = new Point(296, 250);
        lciKaydet.Name = "lciKaydet";
        lciKaydet.Size = new Size(100, 30);
        lciKaydet.TextVisible = false;
        //
        // lciIptal
        //
        lciIptal.Control = btnIptal;
        lciIptal.Location = new Point(396, 250);
        lciIptal.Name = "lciIptal";
        lciIptal.Size = new Size(104, 30);
        lciIptal.TextVisible = false;
        //
        // PlanForm
        //
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(520, 300);
        Controls.Add(layoutControl);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(460, 280);
        Name = "PlanForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Plan";
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lookUpGorev.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoNotlar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)Root).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciGorev).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBaslangic).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciBitis).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciNotlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)emptySpaceButonlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
        ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup Root;
    private DevExpress.XtraEditors.TextEdit txtBaslik;
    private DevExpress.XtraEditors.LookUpEdit lookUpGorev;
    private DevExpress.XtraEditors.DateEdit dateBaslangic;
    private DevExpress.XtraEditors.DateEdit dateBitis;
    private DevExpress.XtraEditors.MemoEdit memoNotlar;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraLayout.LayoutControlItem lciBaslik;
    private DevExpress.XtraLayout.LayoutControlItem lciGorev;
    private DevExpress.XtraLayout.LayoutControlItem lciBaslangic;
    private DevExpress.XtraLayout.LayoutControlItem lciBitis;
    private DevExpress.XtraLayout.LayoutControlItem lciNotlar;
    private DevExpress.XtraLayout.EmptySpaceItem emptySpaceButonlar;
    private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
    private DevExpress.XtraLayout.LayoutControlItem lciIptal;
}
