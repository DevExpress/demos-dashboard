using DevExpress.Xpf.Dashboard;
using DashboardMainDemo;

namespace DashboardDemo {
    public partial class SalesOverviewModule : DashboardDemoModule {
        public SalesOverviewModule() {
            InitializeComponent();
        }

        void DashboardControl_DataLoading(object sender, DevExpress.DashboardCommon.DataLoadingEventArgs e) {
            SalesOverviewDataGenerator dataGenerator = new SalesOverviewDataGenerator(DemoUtils.LoadData("DashboardSales"));
            dataGenerator.Generate();
            e.Data = dataGenerator.Data;
        }
    }
}
