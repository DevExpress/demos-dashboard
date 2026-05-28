using DashboardMainDemo.Modules;
using DevExpress.DashboardWin;
using DevExpress.DXperience.Demos;

namespace DashboardMainDemo {
    public static class DashboardDemoHelper {
        public static DashboardTutorialControl CurrentModule {
            get {
                if(ModulesInfo.CurrentModuleInfo != null) {
                    ModuleInfo item = DemosInfo.GetItem(ModulesInfo.CurrentModuleInfo.Name);
                    return item != null ? item.TModule as DashboardTutorialControl : null;
                }
                return null;
            }
        }
    }
    public interface IExtensionModule {
        void AttachViewer(DashboardViewer viewer);
        void DetachViewer();
        void AttachDesigner(DashboardDesigner designer);
        void DetachDesigner();
    }
}
