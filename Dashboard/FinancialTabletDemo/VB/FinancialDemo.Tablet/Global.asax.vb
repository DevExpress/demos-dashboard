Imports System
Imports DevExpress.Data
Imports DevExpress.Security.Resources

Namespace FinancialDemo.Tablet

    Public Class [Global]
        Inherits Web.HttpApplication

        Protected Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
            Call AccessSettings.DataResources.SetRules(New DirectoryAccessRule(AccessPermission.Allow, New String() {Server.MapPath("~/App_Data")}), UrlAccessRule.Deny())
            Call AccessSettings.StaticResources.SetRules(DirectoryAccessRule.Deny(), UrlAccessRule.Deny())
            Call AsyncDownloadPolicy.SuppressAll()
        End Sub
    End Class
End Namespace
