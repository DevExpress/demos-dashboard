using System.Collections.Generic;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;

namespace DashboardMainDemo.Modules {
    public partial class ChampionsLeagueStatistics : DashboardTutorialControl {
        public ChampionsLeagueStatistics() {
            InitializeComponent();
        }
        protected override void SubscribeDashboardEvents() {
            Viewer.SetInitialDashboardState += OnDashboardViewerSetInitialDashboardState;
        }
        void OnDashboardViewerSetInitialDashboardState(object sender, SetInitialDashboardStateEventArgs e) {
            DashboardState state = new DashboardState();
            state.Items.Add(new DashboardItemState("scatterChartLeagueStatistics") { MasterFilterValues = new List<object[]>() { new object[] { "Spain" } } });
            e.InitialState = state;
        }
    }
}
