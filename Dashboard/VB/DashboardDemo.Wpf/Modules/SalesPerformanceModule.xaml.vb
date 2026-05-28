Imports DashboardMainDemo

Namespace DashboardDemo

    Public Partial Class SalesPerformanceModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(ByVal sender As Object, ByVal e As DevExpress.DashboardCommon.DataLoadingEventArgs)
            Dim dataGenerator As SalesPerformanceDataGenerator = New SalesPerformanceDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            If Equals(e.DataSourceComponentName, "dsMonthlySales") Then
                e.Data = dataGenerator.MonthlySales
            ElseIf Equals(e.DataSourceComponentName, "dsTotalSales") Then
                e.Data = dataGenerator.TotalSales
            ElseIf Equals(e.DataSourceComponentName, "dsKeyMetrics") Then
                e.Data = dataGenerator.KeyMetrics
            End If
        End Sub
    End Class
End Namespace
