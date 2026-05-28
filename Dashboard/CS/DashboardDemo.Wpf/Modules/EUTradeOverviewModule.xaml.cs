using DevExpress.DashboardCommon;
using DevExpress.DashboardWpf;
using DevExpress.DataAccess.Sql;

namespace DashboardDemo {
    public partial class EUTradeOverviewModule : DashboardDemoModule {
        public EUTradeOverviewModule() {
            InitializeComponent();
        }

        void DashboardControl_ConfigureDataConnection(object sender, ConfigureDataConnectionEventArgs e) {
            DemoUtils.PatchDataSourceConnectionParameters((ExtractDataSourceConnectionParameters)e.ConnectionParameters);
        }
    }
}
