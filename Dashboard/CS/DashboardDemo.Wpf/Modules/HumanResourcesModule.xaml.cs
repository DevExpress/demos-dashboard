using DevExpress.Xpf.Dashboard;
using DashboardMainDemo;

namespace DashboardDemo {
    public partial class HumanResourcesModule : DashboardDemoModule {
        public HumanResourcesModule() {
            InitializeComponent();
        }

        void DashboardControl_DataLoading(object sender, DevExpress.DashboardCommon.DataLoadingEventArgs e) {
            HumanResourcesData data = new HumanResourcesData(DemoUtils.LoadData("DashboardEmployeesAndDepartments"));
            if(e.DataSourceComponentName == "dsEmployees")
                e.Data = data.EmployeeData;
            else if(e.DataSourceComponentName == "dsDepartments")
                e.Data = data.DepartmentData;
        }
    }
}
