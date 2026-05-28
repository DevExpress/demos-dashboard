using DevExpress.Xpf.Dashboard;
using DashboardMainDemo;

namespace DashboardDemo {
    public partial class RevenueAnalysisModule : DashboardDemoModule {
        public RevenueAnalysisModule() {
            InitializeComponent();
        }

        void DashboardControl_DataLoading(object sender, DevExpress.DashboardCommon.DataLoadingEventArgs e) {
            RevenueAnalysisDataGenerator dataGenerator = new RevenueAnalysisDataGenerator(DemoUtils.LoadData("DashboardSales"));
            dataGenerator.Generate();
            e.Data = dataGenerator.Data;
        }
    }
}
