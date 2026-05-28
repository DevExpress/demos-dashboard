using DashboardMainDemo.Modules;
using DevExpress.DXperience.Demos;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;

namespace DashboardMainDemo {
    public class DashboardRibbonMenuManager : RibbonMenuManager {
        const string EditDashboardImageName = "DashboardMainDemo.Images.EditDashboard.svg";
        const string DashboardPageGroupName = "Dashboard";
        const string EditDashboardButtonName = "Edit";

        public DashboardRibbonMenuManager(RibbonMainForm parentForm)
            : base(parentForm) {
            CreateEditDashboardBarItem(parentForm, parentForm.RibbonControl);
        }

        void CreateEditDashboardBarItem(RibbonMainForm parentForm, RibbonControl ribbon) {
            RibbonPageGroup pageGroup = new RibbonPageGroup(DashboardPageGroupName);
            pageGroup.AllowMinimize = false;
            pageGroup.AllowTextClipping = false;
            pageGroup.ShowCaptionButton = false;
            parentForm.MainPage.Groups.Insert(0, pageGroup);
            BarButtonItem editDashboardBarItem = new BarButtonItem(ribbon.Manager, EditDashboardButtonName);
            editDashboardBarItem.ItemClick += EditDashboardItemClick;
            editDashboardBarItem.ImageOptions.SvgImage = ResourceImageHelper.CreateSvgImageFromResources(EditDashboardImageName, typeof(frmMain).Assembly);
            pageGroup.ItemLinks.Add(editDashboardBarItem);
        }
        void EditDashboardItemClick(object sender, ItemClickEventArgs e) {
            DashboardTutorialControl tutorial = DashboardDemoHelper.CurrentModule;
            if(tutorial != null)
                tutorial.PerformDashboardEdit();
        }
    }
}
