using DashboardMainDemo;
using DevExpress.DashboardCommon;

namespace DashboardDemo {
    public partial class DataFederationModule : DashboardDemoModule {
        public DataFederationModule() {
            InitializeComponent();
        }
        void DashboardControl_DataLoading(object sender, DataLoadingEventArgs e) {
            SalesOverviewDataGenerator dataGenerator = new SalesOverviewDataGenerator(DemoUtils.LoadData("DashboardSales"));
            dataGenerator.Generate();
            e.Data = dataGenerator.Data;
        }
        void DashboardControl_ConfigureDataConnection(object sender, DashboardConfigureDataConnectionEventArgs e) {
            if(e.DataSourceName == "Excel Data Source 1")
                DemoUtils.PatchDataSourceConnectionParameters((ExcelDataSourceConnectionParameters)e.ConnectionParameters);
        }
    }
}
