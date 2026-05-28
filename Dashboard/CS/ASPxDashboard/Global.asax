<%@ Application Language="C#" %>
<%@ Import Namespace="DevExpress.DashboardWeb" %>

<script runat="server">
    
    void Application_Start(object sender, EventArgs e) {
        DevExpress.Security.Resources.AccessSettings.DataResources.SetRules(
            DevExpress.Security.Resources.DirectoryAccessRule.Allow((string)AppDomain.CurrentDomain.GetData("DataDirectory"), Server.MapPath(@"~/Content")),
            DevExpress.Security.Resources.UrlAccessRule.Deny());
        DevExpress.Security.Resources.AccessSettings.StaticResources.SetRules(
            new DevExpress.Security.Resources.DirectoryAccessRule(DevExpress.Security.Resources.AccessPermission.Allow, new string[] { Server.MapPath(@"~/Content") }),
            DevExpress.Security.Resources.UrlAccessRule.Deny());
        DevExpress.Data.AsyncDownloadPolicy.SuppressAll();
        DevExpress.Web.ASPxWebControl.CallbackError += new EventHandler(CallbackError);
    }
    void CallbackError(object sender, EventArgs e) {
        // Logging exceptions occur on callback events of DevExpress ASP.NET controls. 
        // To learn more, see https://supportcenter.devexpress.com/ticket/details/e2398/
    }

    protected void Session_Start(object sender, EventArgs e) {
        DevExpress.DashboardWeb.DashboardInMemoryStorage storage = new DevExpress.DashboardWeb.DashboardInMemoryStorage();
        RegisterDashboard(storage, "SalesOverview");
        RegisterDashboard(storage, "CustomerSupport");
        RegisterDashboard(storage, "SalesPerformance");
        RegisterDashboard(storage, "SalesDetails");
        RegisterDashboard(storage, "Financial");
        RegisterDashboard(storage, "EnergyStatistics");
        RegisterDashboard(storage, "HumanResources");
        RegisterDashboard(storage, "ChampionsLeagueStatistics");
        RegisterDashboard(storage, "RevenueAnalysis");
        RegisterDashboard(storage, "RevenueByIndustry");
        RegisterDashboard(storage, "EnergyConsumption");
        RegisterDashboard(storage, "WebsiteStatistics");
        RegisterDashboard(storage, "EUTradeOverview");
        RegisterDashboard(storage, "YTDPerformance");
        RegisterDashboard(storage, "DateFilter");
        RegisterDashboard(storage, "DataFederation");
        RegisterDashboard(storage, "ProductDetails");
        RegisterDashboard(storage, "CustomItemExtensions");
        HttpContext.Current.Session["DashboardStorage"] = storage;
    }
    void RegisterDashboard(DevExpress.DashboardWeb.DashboardInMemoryStorage storage, string dashboardId) {
        string dashboardLocalPath = Server.MapPath(string.Format(@"~/App_Data/Dashboards/{0}.xml", dashboardId));
        storage.RegisterDashboard(dashboardId, XDocument.Load(dashboardLocalPath));
    }

   
</script>
