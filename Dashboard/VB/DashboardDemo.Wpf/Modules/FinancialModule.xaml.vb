Imports DevExpress.DashboardCommon

Namespace DashboardDemo

    Public Partial Class FinancialModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_ConfigureDataConnection(ByVal sender As Object, ByVal e As DevExpress.DataAccess.Sql.ConfigureDataConnectionEventArgs)
            If TypeOf e.ConnectionParameters Is ExcelDataSourceConnectionParameters Then
                Dim p = TryCast(e.ConnectionParameters, ExcelDataSourceConnectionParameters)
                PatchDataSourceConnectionParameters(p)
            End If
        End Sub
    End Class
End Namespace
