Imports DashboardMainDemo
Imports DevExpress.DashboardCommon

Namespace DashboardDemo

    Public Partial Class DataFederationModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(ByVal sender As Object, ByVal e As DataLoadingEventArgs)
            Dim dataGenerator As SalesOverviewDataGenerator = New SalesOverviewDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            e.Data = dataGenerator.Data
        End Sub

        Private Sub DashboardControl_ConfigureDataConnection(ByVal sender As Object, ByVal e As DashboardConfigureDataConnectionEventArgs)
            If Equals(e.DataSourceName, "Excel Data Source 1") Then PatchDataSourceConnectionParameters(CType(e.ConnectionParameters, ExcelDataSourceConnectionParameters))
        End Sub
    End Class
End Namespace
