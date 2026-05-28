Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWeb
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls

Namespace ASPxDashboardDemo
    Partial Public Class MobileDashboard
        Inherits System.Web.UI.Page

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
            If (Not IsCallback) AndAlso (Not IsPostBack) Then
                ASPxWebDashboard1.ColorScheme = If(Request.QueryString("colorSchema"), ASPxDashboard.ColorSchemeLight)
            End If

            Dim dashboardStorage As DashboardInMemoryStorage = TryCast(Session("DashboardStorage"), DashboardInMemoryStorage)
            ' Uncomment this line to use the App_Data/Dashboards folder to store dashboards.
            'DashboardFileStorage dashboardStorage = new DashboardFileStorage(@"~/App_Data/Dashboards");
            ASPxWebDashboard1.SetDashboardStorage(dashboardStorage)
        End Sub
        Protected Sub OnDataLoading(ByVal sender As Object, ByVal e As DevExpress.DashboardWeb.DataLoadingWebEventArgs)
            DashboardMainDemo.DataLoader.LoadData(e)
        End Sub

        Protected Sub OnDashboardLoading(ByVal sender As Object, ByVal e As DashboardLoadingWebEventArgs)
            Dim httpContext As HttpContext = System.Web.HttpContext.Current
            If e.DashboardId = "ProductDetails" AndAlso httpContext IsNot Nothing Then
                Dim dashboard As New Dashboard()
                dashboard.LoadFromXDocument(e.DashboardXml)
                Dim applicationPath As String = httpContext.Request.ApplicationPath.TrimEnd("/"c) & "/"
                Dim primaryImage As BoundImageDashboardItem = TryCast(dashboard.Items("primaryImage"), BoundImageDashboardItem)
                If primaryImage IsNot Nothing Then
                    primaryImage.UriPattern = applicationPath & "Content/ProductDetailsImages/{0}.jpg"
                End If
                Dim secondaryImage As BoundImageDashboardItem = TryCast(dashboard.Items("secondaryImage"), BoundImageDashboardItem)
                If secondaryImage IsNot Nothing Then
                    secondaryImage.UriPattern = applicationPath & "Content/ProductDetailsImages/{0} Secondary.jpg"
                End If
                e.DashboardXml = dashboard.SaveToXDocument()
            End If
        End Sub

        Protected Sub OnCustomExport(ByVal sender As Object, ByVal e As CustomExportWebEventArgs)
            ChartLineOptionsExtension.UpdateExportControl(e)
        End Sub
    End Class
End Namespace
