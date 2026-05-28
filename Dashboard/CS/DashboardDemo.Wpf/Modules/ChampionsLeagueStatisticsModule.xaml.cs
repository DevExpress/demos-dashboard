using System.Collections.Generic;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWpf;
using DevExpress.DataAccess.Sql;

namespace DashboardDemo {
    public partial class ChampionsLeagueStatisticsModule : DashboardDemoModule {
        public ChampionsLeagueStatisticsModule() {
            InitializeComponent();
        }

        void DashboardControl_ConfigureDataConnection(object sender, ConfigureDataConnectionEventArgs e) {
            DemoUtils.PatchDataSourceConnectionParameters((ExtractDataSourceConnectionParameters)e.ConnectionParameters);
        }
        void DashboardControl_SetInitialDashboardState(object sender, SetInitialDashboardStateWpfEventArgs e) {
            DashboardState state = new DashboardState();
            state.Items.Add(new DashboardItemState("scatterChartLeagueStatistics") { MasterFilterValues = new List<object[]>() { new object[] { "Spain" } } });
            e.InitialState = state;
        }
    }
}
