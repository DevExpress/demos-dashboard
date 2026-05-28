using DashboardMainDemo.DesignerExtensionModules;
using DevExpress.DashboardWin;

namespace DashboardMainDemo.Modules {
    public partial class CustomerSupport : DashboardTutorialControl {
        ChartSeriesLineTypeModule _chartSeriesLineTypeModule;
        ChartSeriesLineTypeModule ChartSeriesLineTypeModule {
            get {
                if(_chartSeriesLineTypeModule == null)
                    _chartSeriesLineTypeModule = new ChartSeriesLineTypeModule();
                return _chartSeriesLineTypeModule;
            }
        }
        public CustomerSupport() {
            InitializeComponent();
        }
        protected override void AttachDashboardViewerExtensions(DashboardViewer viewer) {
            ChartSeriesLineTypeModule.AttachViewer(viewer);
        }
        protected override void DetachDashboardViewerExtensions(DashboardViewer viewer) {
            ChartSeriesLineTypeModule.DetachViewer();
        }
        protected override void AttachDashboardDesignerExtensions(DashboardDesignerForm designerForm) {
            designerForm.AttachDashboardDesignerExtension(ChartSeriesLineTypeModule);
        }
        protected override void DetachDashboardDesignerExtensions(DashboardDesignerForm designerForm) {
            designerForm.DetachDashboardDesignerExtension(ChartSeriesLineTypeModule);
        }
    }
}
