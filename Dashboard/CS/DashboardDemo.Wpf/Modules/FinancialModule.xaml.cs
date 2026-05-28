using DevExpress.DashboardCommon;

namespace DashboardDemo {
    public partial class FinancialModule : DashboardDemoModule {
        public FinancialModule() {
            InitializeComponent();
        }

        void DashboardControl_ConfigureDataConnection(object sender, DevExpress.DataAccess.Sql.ConfigureDataConnectionEventArgs e) {
            if (e.ConnectionParameters is ExcelDataSourceConnectionParameters) {
                var p = e.ConnectionParameters as ExcelDataSourceConnectionParameters;
                DemoUtils.PatchDataSourceConnectionParameters(p);
            }
        }
    }
}
