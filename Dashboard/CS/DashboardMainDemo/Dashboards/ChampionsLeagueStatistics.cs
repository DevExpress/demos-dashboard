using System.Collections.Generic;
using DevExpress.DashboardCommon;

namespace DashboardMainDemo.Dashboards {
    public partial class ChampionsLeagueStatistics : Dashboard {
        public ChampionsLeagueStatistics() {
            InitializeComponent();
            Parameters["Seasons"].Value = new List<object> {
                "2024-25",
                "2023-24",
                "2022-23"
            };
        }
    }
}
