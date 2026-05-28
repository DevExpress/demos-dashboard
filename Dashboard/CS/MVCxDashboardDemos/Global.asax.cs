using System;
using System.IO;
using System.Web.Routing;
using DevExpress.Data;
using DevExpress.Security.Resources;
using DevExpress.Utils;

namespace DevExpress.Web.Demos {
    // Note: For instructions on enabling IIS6 or IIS7 classic mode, 
    // visit http://go.microsoft.com/?LinkId=9394801

    public class MvcApplication : System.Web.HttpApplication {
        protected void Application_Start() {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            DashboardConfig.RegisterService(RouteTable.Routes);

            AccessSettings.DataResources.SetRules(
                DirectoryAccessRule.Allow((string)AppDomain.CurrentDomain.GetData("DataDirectory"), Server.MapPath(@"~/Content")),
                UrlAccessRule.Deny());
            AccessSettings.StaticResources.SetRules(
                DirectoryAccessRule.Allow(Server.MapPath(@"~/Content")),
                UrlAccessRule.Deny());
            AsyncDownloadPolicy.SuppressAll();

            DevExpress.Web.ASPxWebControl.CallbackError += new EventHandler(CallbackError);
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls12;
        }
        protected void Session_Start() {
            RegisterDefaultDashboard("SalesOverview");
            RegisterDefaultDashboard("CustomerSupport");
            RegisterDefaultDashboard("SalesPerformance");
            RegisterDefaultDashboard("SalesDetails");
            RegisterDefaultDashboard("Financial");
            RegisterDefaultDashboard("EnergyStatistics");
            RegisterDefaultDashboard("HumanResources");
            RegisterDefaultDashboard("ChampionsLeagueStatistics");
            RegisterDefaultDashboard("RevenueAnalysis");
            RegisterDefaultDashboard("RevenueByIndustry");
            RegisterDefaultDashboard("EnergyConsumption");
            RegisterDefaultDashboard("WebsiteStatistics");
            RegisterDefaultDashboard("EUTradeOverview");
            RegisterDefaultDashboard("YTDPerformance");
            RegisterDefaultDashboard("DateFilter");
            RegisterDefaultDashboard("DataFederation");
            RegisterDefaultDashboard("ProductDetails");
            RegisterDefaultDashboard("CustomItemExtensions");
        }
        void RegisterDefaultDashboard(string dashboardId) {
#pragma warning disable DX0025 // constant id with no traversal
            string dashboardLocalPath = Server.MapPath(string.Format(@"~/App_Data/Dashboards/{0}.xml", dashboardId));
#pragma warning restore DX0025
            using(Stream stream = new FileStream(dashboardLocalPath, FileMode.Open))
                SessionDashboardStorage.Instance.RegisterDashboard(dashboardId, SafeXml.CreateXDocument(stream));
        }
        void CallbackError(object sender, EventArgs e) {
            // Logging exceptions occur on callback events of DevExpress ASP.NET MVC controls. 
            // To learn more, see https://supportcenter.devexpress.com/ticket/details/e4588/
        }
    }
}
