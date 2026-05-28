Imports System

Public Partial Class DashboardViewer
    Inherits Web.UI.Page

    Protected Overrides Sub OnPreInit(ByVal e As EventArgs)
        MyBase.OnPreInit(e)
        If Not Equals(Request.UserAgent, Nothing) AndAlso Request.UserAgent.IndexOf("AppleWebKit", StringComparison.CurrentCultureIgnoreCase) > -1 Then
            ClientTarget = "uplevel"
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
        ASPxDashboard1.DashboardXmlPath = Server.MapPath("~/App_Data/Financial.xml")
    End Sub
End Class
