using DevExpress.Xpf.Dashboard;
using DashboardMainDemo;

namespace DashboardDemo {
    public partial class SalesPerformanceModule : DashboardDemoModule {
        public SalesPerformanceModule() {
            InitializeComponent();
        }

        void DashboardControl_DataLoading(object sender, DevExpress.DashboardCommon.DataLoadingEventArgs e) {
            SalesPerformanceDataGenerator dataGenerator = new SalesPerformanceDataGenerator(DemoUtils.LoadData("DashboardSales"));
            dataGenerator.Generate();
            if(e.DataSourceComponentName == "dsMonthlySales")
                e.Data = dataGenerator.MonthlySales;
            else if(e.DataSourceComponentName == "dsTotalSales")
                e.Data = dataGenerator.TotalSales;
            else if(e.DataSourceComponentName == "dsKeyMetrics")
                e.Data = dataGenerator.KeyMetrics;
        }
    }
}
