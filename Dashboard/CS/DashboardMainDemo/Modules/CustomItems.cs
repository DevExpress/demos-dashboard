using System.IO;
using System.Reflection;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;

namespace DashboardMainDemo.Modules {
    public partial class CustomItems : DashboardTutorialControl {
        SunburstItemExtensionModule _sunburstItemModule;
        SunburstItemExtensionModule SunburstItemModule {
            get {
                if(_sunburstItemModule == null)
                    _sunburstItemModule = new SunburstItemExtensionModule();
                return _sunburstItemModule;
            }
        }
        SankeyItemExtensionModule _sankeyItemModule;
        SankeyItemExtensionModule SankeyItemModule {
            get {
                if(_sankeyItemModule == null)
                    _sankeyItemModule = new SankeyItemExtensionModule();
                return _sankeyItemModule;
            }
        }
        WaypointMapItemExtensionModule _waypointMapItemModule;
        WaypointMapItemExtensionModule WaypointMapItemModule {
            get {
                if(_waypointMapItemModule == null)
                    _waypointMapItemModule = new WaypointMapItemExtensionModule();
                return _waypointMapItemModule;
            }
        }
        public CustomItems() {
            InitializeComponent();
        }
        protected override void Initialize() {
            Dashboard.CustomItemMetadataTypes.Register<SunburstItemMetadata>();
            Dashboard.CustomItemMetadataTypes.Register<SankeyItemMetadata>();
            Dashboard.CustomItemMetadataTypes.Register<WaypointMapItemMetadata>();
            base.Initialize();
        }
        protected override void LoadDashboard() {
            string resourceName = string.Format("DashboardMainDemo.Dashboards.{0}.xml", GetType().Name);
            using(Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)) {
                if(stream != null) {
                    Dashboard dashboard = new Dashboard();
                    dashboard.LoadFromXml(stream);
                    Dashboard = dashboard;
                }
            }
        }
        protected override void AttachDashboardViewerExtensions(DashboardViewer viewer) {
            SunburstItemModule.AttachViewer(viewer);
            SankeyItemModule.AttachViewer(viewer);
            WaypointMapItemModule.AttachViewer(viewer);
        }
        protected override void DetachDashboardViewerExtensions(DashboardViewer viewer) {
            SunburstItemModule.DetachViewer();
            SankeyItemModule.DetachViewer();
            WaypointMapItemModule.DetachViewer();
        }
        protected override void AttachDashboardDesignerExtensions(DashboardDesignerForm designerForm) {
            designerForm.AttachDashboardDesignerExtension(SunburstItemModule, SankeyItemModule, WaypointMapItemModule);
        }
        protected override void DetachDashboardDesignerExtensions(DashboardDesignerForm designerForm) {
            designerForm.DetachDashboardDesignerExtension(SunburstItemModule, SankeyItemModule, WaypointMapItemModule);
        }
    }
}
