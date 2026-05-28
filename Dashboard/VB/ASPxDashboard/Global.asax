<%@ Application Language="vb" %>
<%@ Import Namespace="DevExpress.DashboardWeb" %>

<script runat="server">

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        DevExpress.Security.Resources.AccessSettings.DataResources.SetRules(DevExpress.Security.Resources.DirectoryAccessRule.Allow(DirectCast(AppDomain.CurrentDomain.GetData("DataDirectory"), String), Server.MapPath("~/Content")), DevExpress.Security.Resources.UrlAccessRule.Deny())
        DevExpress.Security.Resources.AccessSettings.StaticResources.SetRules(New DevExpress.Security.Resources.DirectoryAccessRule(DevExpress.Security.Resources.AccessPermission.Allow, New String() { Server.MapPath("~/Content") }), DevExpress.Security.Resources.UrlAccessRule.Deny())
        DevExpress.Data.AsyncDownloadPolicy.SuppressAll()
        AddHandler DevExpress.Web.ASPxWebControl.CallbackError, AddressOf CallbackError
    End Sub
    Sub CallbackError(ByVal sender As Object, ByVal e As EventArgs)
        ' Logging exceptions occur on callback events of DevExpress ASP.NET controls. 
        ' To learn more, see https://supportcenter.devexpress.com/ticket/details/e2398/
    End Sub

    Protected Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        Dim storage As New DevExpress.DashboardWeb.DashboardInMemoryStorage()
        RegisterDashboard(storage, "SalesOverview")
        RegisterDashboard(storage, "CustomerSupport")
        RegisterDashboard(storage, "SalesPerformance")
        RegisterDashboard(storage, "SalesDetails")
        RegisterDashboard(storage, "Financial")
        RegisterDashboard(storage, "EnergyStatistics")
        RegisterDashboard(storage, "HumanResources")
        RegisterDashboard(storage, "ChampionsLeagueStatistics")
        RegisterDashboard(storage, "RevenueAnalysis")
        RegisterDashboard(storage, "RevenueByIndustry")
        RegisterDashboard(storage, "EnergyConsumption")
        RegisterDashboard(storage, "WebsiteStatistics")
        RegisterDashboard(storage, "EUTradeOverview")
        RegisterDashboard(storage, "YTDPerformance")
        RegisterDashboard(storage, "DateFilter")
        RegisterDashboard(storage, "DataFederation")
        RegisterDashboard(storage, "ProductDetails")
        RegisterDashboard(storage, "CustomItemExtensions")
        HttpContext.Current.Session("DashboardStorage") = storage
    End Sub
    Sub RegisterDashboard(ByVal storage As DevExpress.DashboardWeb.DashboardInMemoryStorage, ByVal dashboardId As String)
        Dim dashboardLocalPath As String = Server.MapPath(String.Format("~/App_Data/Dashboards/{0}.xml", dashboardId))
        storage.RegisterDashboard(dashboardId, XDocument.Load(dashboardLocalPath))
    End Sub


</script>