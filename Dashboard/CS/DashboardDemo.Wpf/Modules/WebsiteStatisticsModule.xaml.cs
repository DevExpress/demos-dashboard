using DevExpress.DashboardCommon;

namespace DashboardDemo {
    public partial class WebsiteStatisticsModule : DashboardDemoModule {
        public WebsiteStatisticsModule() {
            InitializeComponent();
        }

        void DashboardControl_ConfigureDataConnection(object sender, DevExpress.DataAccess.Sql.ConfigureDataConnectionEventArgs e) {
            DemoUtils.PatchDataSourceConnectionParameters((ExtractDataSourceConnectionParameters)e.ConnectionParameters);
        }
    }
}
