using System.Windows.Forms;
using DashboardMainDemo.Modules;
using DevExpress.DashboardWin;
using DevExpress.Data.Utils;
using DevExpress.DXperience.Demos;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace DashboardMainDemo {
    public partial class frmMain : RibbonMainForm {
        public frmMain() {
            gcDescription.HyperlinkClick += GcDescription_HyperlinkClick;
        }
        void GcDescription_HyperlinkClick(object sender, HyperlinkClickEventArgs e) {
            SafeProcess.Start(e.Link);
        }
        protected override bool AllowSkinProgress {
            get {
                DashboardTutorialControl tutorial = DashboardDemoHelper.CurrentModule;
                return tutorial != null ? !tutorial.ModalFormShowing : true;
            }
        }
        protected override string DemoName {
            get { return string.Format("Dashboard Features Demo ({0} code)", DemoHelper.GetLanguageString(typeof(frmMain).Assembly)); }
        }
        public override bool UseEmptyRootPadding {
            get { return true; }
        }
        protected override bool IsAllowAboutModule {
            get { return false; }
        }
        protected override string ProductName {
            get { return "DashboardForWin"; }
        }
        protected override bool SupportAdvancedTitlePainting {
            get { return false; }
        }
        protected override FormWindowState CustomWindowState {
            get { return FormWindowState.Maximized; }
        }
        protected override void SetFormParam() {
            Icon = ResourceImageHelper.CreateIconFromResourcesEx("DashboardMainDemo.AppIcon.ico", typeof(frmMain).Assembly);
        }
        protected override void ShowAbout() {
            DashboardDesigner.About();
        }
        protected override void ShowModule(string name, GroupControl group, DefaultLookAndFeel lookAndFeel) {
            DemosInfo.Show(name, group, RibbonMenuManager);
        }
        protected override RibbonMenuManager CreateRibbonMenuManager() {
            return new DashboardRibbonMenuManager(this);
        }
    }
}
