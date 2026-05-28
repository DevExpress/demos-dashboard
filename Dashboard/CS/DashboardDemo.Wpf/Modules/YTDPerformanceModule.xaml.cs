using DashboardMainDemo;
using DevExpress.DashboardCommon;

namespace DashboardDemo {
    public partial class YTDPerformanceModule : DashboardDemoModule {
        public YTDPerformanceModule() {
            InitializeComponent();
        }

        void DashboardControl_DataLoading(object sender, DevExpress.DashboardCommon.DataLoadingEventArgs e) {
            SalesOverviewDataGenerator dataGenerator = new SalesOverviewDataGenerator(DemoUtils.LoadData("DashboardSales"));
            dataGenerator.Generate();
            e.Data = dataGenerator.Data;
        }
    }
}
