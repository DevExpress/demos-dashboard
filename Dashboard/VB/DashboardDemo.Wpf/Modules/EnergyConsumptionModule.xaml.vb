Imports DevExpress.DashboardCommon

Namespace DashboardDemo
    Public Partial Class EnergyConsumptionModule
        Inherits DashboardDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_ConfigureDataConnection(sender As Object, e As DevExpress.DataAccess.Sql.ConfigureDataConnectionEventArgs)
            PatchDataSourceConnectionParameters(CType(e.ConnectionParameters, ExtractDataSourceConnectionParameters))
        End Sub
    End Class
End Namespace
