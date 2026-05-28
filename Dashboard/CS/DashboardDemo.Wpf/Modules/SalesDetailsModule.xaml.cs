using DashboardMainDemo;
using DevExpress.Xpf.Dashboard;

namespace DashboardDemo {
    public partial class SalesDetailsModule : DashboardDemoModule {
        public SalesDetailsModule() {
            InitializeComponent();
        }

        void DashboardControl_DataLoading(object sender, DevExpress.DashboardCommon.DataLoadingEventArgs e) {
            SalesDetailsDataGenerator dataGenerator = new SalesDetailsDataGenerator(DemoUtils.LoadData("DashboardSales"));
            dataGenerator.Generate();
            e.Data = dataGenerator.Data;
        }
    }
}
