Imports DashboardMainDemo
Imports DevExpress.DashboardCommon

Namespace DashboardDemo

    Public Partial Class YTDPerformanceModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(ByVal sender As Object, ByVal e As DataLoadingEventArgs)
            Dim dataGenerator As SalesOverviewDataGenerator = New SalesOverviewDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            e.Data = dataGenerator.Data
        End Sub
    End Class
End Namespace
