using System;
using System.ComponentModel;
using System.Reflection;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.Data.Internal;
using DevExpress.DataAccess;
using DevExpress.DXperience.Demos;
using DevExpress.Utils;

namespace DashboardMainDemo.Modules {
    public partial class DashboardTutorialControl : TutorialControlBase {
        static Dashboard CreateCopy(Dashboard dashboard) {
            Dashboard copy = dashboard.Clone();
            for(int i = 0; i < dashboard.DataSources.Count; i++) {
                DashboardExtractDataSource extractDataSource = dashboard.DataSources[i] as DashboardExtractDataSource;
                if(extractDataSource != null)
                    ((DashboardExtractDataSource)copy.DataSources[i]).FileName = extractDataSource.FileName;
            }
            return copy;
        }

        bool _dashboardModified = false;
        Dashboard _dashboard;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ModalFormShowing { get; private set; }
        protected Dashboard Dashboard {
            get { return _dashboard; }
            set {
                if(value != _dashboard) {
                    DisposeDashboard();
                    _dashboard = value;
                    OnDashboardChanged();
                }
            }
        }
        protected virtual bool ShowFooterPanel { get { return false; } }
        protected virtual bool CalculateHiddenTotals { get { return false; } }
        protected override bool? UseRoundedPanel { get { return false; } }
        protected DashboardViewer Viewer { get { return dashboardViewer; } }
        protected bool DashboardModified { get { return _dashboardModified; } }

        public DashboardTutorialControl() {
            InitializeComponent();
            Initialize();
        }
        public void PerformDashboardEdit() {
            EditDashboard();
        }
        protected virtual void EditDashboard() {
            using(Dashboard dashboard = CreateCopy(Dashboard)) {
                using(DashboardDesignerForm designerForm = new DashboardDesignerForm(dashboard)) {
                    designerForm.AllowFormGlass = DevExpress.Skins.SkinManager.AllowFormSkins ? DefaultBoolean.False : DefaultBoolean.True;
                    ModalFormShowing = true;
                    try {
                        DetachDashboardViewerExtensions(Viewer);
                        AttachDashboardDesignerExtensions(designerForm);
                        designerForm.ShowDialog();
                    }
                    finally {
                        ModalFormShowing = false;
                        DetachDashboardDesignerExtensions(designerForm);
                        AttachDashboardViewerExtensions(Viewer);
                    }
                    if(designerForm.SaveDashboard) {
                        Dashboard = CreateCopy(designerForm.Dashboard);
                        _dashboardModified = true;
                    }
                }
            }
        }
        protected virtual void SubscribeDashboardEvents() { }
        protected virtual void AttachDashboardViewerExtensions(DashboardViewer viewer) { }
        protected virtual void DetachDashboardViewerExtensions(DashboardViewer viewer) { }
        protected virtual void AttachDashboardDesignerExtensions(DashboardDesignerForm designerForm) { }
        protected virtual void DetachDashboardDesignerExtensions(DashboardDesignerForm designerForm) { }
        void OnDashboardChanged() {
            dashboardViewer.CreateControl();
            dashboardViewer.Dashboard = _dashboard;
        }
        protected virtual void Initialize() {
            panelFooter.Visible = ShowFooterPanel;
            dashboardViewer.CalculateHiddenTotals = CalculateHiddenTotals;
            dashboardViewer.DataSourceOptions.ObjectDataSourceLoadingBehavior = DocumentLoadingBehavior.LoadAsIs;
            SubscribeDashboardEvents();
            AttachDashboardViewerExtensions(Viewer);
            LoadDashboard();
        }
        protected virtual void LoadDashboard() {
            Assembly asm = Assembly.GetExecutingAssembly();
            Type dashboardType = SafeTypeResolver.GetKnownType(asm, string.Format("DashboardMainDemo.Dashboards.{0}", GetType().Name));
            if(dashboardType != null)
                Dashboard = (Dashboard)Activator.CreateInstance(dashboardType);
            else
                Dashboard = null;
        }
        void DisposeDashboard() {
            if(_dashboard != null)
                _dashboard.Dispose();
        }
        void DashboardViewer_AsyncDataLoading(object sender, DataLoadingEventArgs e) {
            e.Data = DashboardDemoDataGenerator.GetData(e.DataSourceComponentName);
        }
    }
}
