Imports DevExpress.DashboardCommon
Imports DevExpress.DataAccess.Sql

Namespace DashboardDemo

    Public Partial Class EUTradeOverviewModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_ConfigureDataConnection(ByVal sender As Object, ByVal e As ConfigureDataConnectionEventArgs)
            PatchDataSourceConnectionParameters(CType(e.ConnectionParameters, ExtractDataSourceConnectionParameters))
        End Sub
    End Class
End Namespace
