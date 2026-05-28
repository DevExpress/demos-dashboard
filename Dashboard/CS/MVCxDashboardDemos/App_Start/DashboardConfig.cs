using System.Web.Routing;
using DevExpress.DashboardWeb.Mvc;
using DevExpress.DashboardWeb;

namespace DevExpress.Web.Demos {
    public class DashboardConfig {
        public static void RegisterService(RouteCollection routes) {
            routes.MapDashboardRoute("api/dashboard", "DefaultDashboard");

            DashboardConfigurator.Default.SetDashboardStorage(SessionDashboardStorage.Instance);
            DataSourceInMemoryStorage dataSourceStorage = new DataSourceInMemoryStorage();
            dataSourceStorage.RegisterDataSource(DataSourceGenerator.CreateNWindDataSource().SaveToXml());
            DashboardConfigurator.Default.SetDataSourceStorage(dataSourceStorage);
            DashboardConfigurator.Default.SetConnectionStringsProvider(SessionConnectionStringsStorage.Instance);
            DashboardConfigurator.Default.CustomExport += (s, e) => {
                ChartLineOptionsExtension.UpdateExportControl(e);
            };
            DashboardConfigurator.Default.DataLoading += (s, e) => {
                DashboardMainDemo.DataLoader.LoadData(e);
            };
        }
    } 
}
