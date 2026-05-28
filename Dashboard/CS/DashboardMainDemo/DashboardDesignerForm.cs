using System;
using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.Utils;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace DashboardMainDemo {
    public partial class DashboardDesignerForm : RibbonForm {
        public Dashboard Dashboard { get { return dashboardDesigner.Dashboard; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SaveDashboard { get; private set; }

        public DashboardDesignerForm(Dashboard dashboard) {
            InitializeComponent();
            dashboardDesigner.CreateRibbon();
            Icon = ResourceImageHelper.CreateIconFromResourcesEx("DashboardMainDemo.AppIcon.ico", typeof(frmMain).Assembly);
            dashboardDesigner.Dashboard = dashboard;
        }

        public void AttachDashboardDesignerExtension(params IExtensionModule[] extensionModules) {
            for(int i = 0; i < extensionModules.Length; i++) {
                extensionModules[i].AttachDesigner(dashboardDesigner);
            }
        }
        public void DetachDashboardDesignerExtension(params IExtensionModule[] extensionModules) {
            for(int i = 0; i < extensionModules.Length; i++) {
                extensionModules[i].DetachDesigner();
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e) {
            base.OnFormClosing(e);
            if(dashboardDesigner.IsDashboardModified) {
                DialogResult result = XtraMessageBox.Show(LookAndFeel, this, "Do you want to save changes ?", "Dashboard Designer",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if(result == DialogResult.Cancel)
                    e.Cancel = true;
                else
                    SaveDashboard = result == DialogResult.Yes;
            }
        }
        void DashboardDesignerForm_Load(object sender, EventArgs e) {
            //Comment out the following lines to enable the New, Open, Save and Save As buttons in the Ribbon, 
            //as well as the Backstage View that allows you to quickly reopen recent dashboards.
            RibbonControl ribbon = dashboardDesigner.Ribbon;
            RibbonPage homeRibbonPage = ribbon.GetDashboardRibbonPage(DashboardBarItemCategory.None, DashboardRibbonPage.Home);
            RibbonPageGroup fileRibbonPageGroup = homeRibbonPage.Groups[0];
            fileRibbonPageGroup.Enabled = false;
            ribbon.Toolbar.ItemLinks.RemoveAt(0);
            Control backstageViewControl = ribbon.ApplicationButtonDropDownControl as Control;
            if(backstageViewControl != null)
                backstageViewControl.Enabled = false;
        }
        void DashboardDesigner_AsyncDataLoading(object sender, DataLoadingEventArgs e) {
            e.Data = DashboardDemoDataGenerator.GetData(e.DataSourceComponentName);
        }
    }
}
