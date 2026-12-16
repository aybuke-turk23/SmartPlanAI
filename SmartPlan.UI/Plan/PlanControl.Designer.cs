namespace SmartPlan.UI.Plan;

partial class PlanControl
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
        components = new System.ComponentModel.Container();
        schedulerControl = new DevExpress.XtraScheduler.SchedulerControl();
        schedulerDataStorage = new DevExpress.XtraScheduler.SchedulerDataStorage(components);
        timeRulerGun = new DevExpress.XtraScheduler.TimeRuler();
        timeRulerIsHaftasi = new DevExpress.XtraScheduler.TimeRuler();
        timeRulerHafta = new DevExpress.XtraScheduler.TimeRuler();
        ((System.ComponentModel.ISupportInitialize)schedulerControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)schedulerDataStorage).BeginInit();
        SuspendLayout();
        //
        // schedulerControl
        //
        schedulerControl.ActiveViewType = DevExpress.XtraScheduler.SchedulerViewType.FullWeek;
        schedulerControl.DataStorage = schedulerDataStorage;
        schedulerControl.Views.DayView.TimeRulers.Add(timeRulerGun);
        schedulerControl.Views.WorkWeekView.TimeRulers.Add(timeRulerIsHaftasi);
        schedulerControl.Views.FullWeekView.TimeRulers.Add(timeRulerHafta);
        schedulerControl.Dock = DockStyle.Fill;
        schedulerControl.Location = new Point(0, 0);
        schedulerControl.Name = "schedulerControl";
        schedulerControl.Size = new Size(900, 500);
        schedulerControl.TabIndex = 0;
        schedulerControl.EditAppointmentFormShowing += schedulerControl_EditAppointmentFormShowing;
        schedulerControl.PopupMenuShowing += schedulerControl_PopupMenuShowing;
        schedulerControl.VisibleIntervalChanged += schedulerControl_VisibleIntervalChanged;
        //
        // schedulerDataStorage
        //
        schedulerDataStorage.AppointmentInserting += schedulerDataStorage_AppointmentInserting;
        schedulerDataStorage.AppointmentDeleting += schedulerDataStorage_AppointmentDeleting;
        schedulerDataStorage.AppointmentsChanged += schedulerDataStorage_AppointmentsChanged;
        //
        // PlanControl
        //
        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(schedulerControl);
        Name = "PlanControl";
        Size = new Size(900, 500);
        ((System.ComponentModel.ISupportInitialize)schedulerControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)schedulerDataStorage).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraScheduler.SchedulerControl schedulerControl;
    private DevExpress.XtraScheduler.SchedulerDataStorage schedulerDataStorage;
    private DevExpress.XtraScheduler.TimeRuler timeRulerGun;
    private DevExpress.XtraScheduler.TimeRuler timeRulerIsHaftasi;
    private DevExpress.XtraScheduler.TimeRuler timeRulerHafta;
}
