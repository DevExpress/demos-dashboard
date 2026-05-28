Imports System
Imports System.Web
Imports DevExpress.Web.Internal

Public Partial Class _Default
    Inherits UI.Page

    Const LOCAL_TOUCHBOARD_RELATIVE_PATH As String = "/DashboardViewer.aspx"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
        If RenderUtils.Browser.Platform.IsMobileUI OrElse Not String.IsNullOrEmpty(Request.Params("noredirect")) Then Response.Redirect(DemoUrl)
    End Sub

    Public ReadOnly Property DemoUrl As String
        Get
            Dim fullUrl As String = Page.Request.Url.ToString().ToLower()
            Return fullUrl.Remove(fullUrl.LastIndexOf("/")) & LOCAL_TOUCHBOARD_RELATIVE_PATH
        End Get
    End Property
End Class
