Imports DashboardMainDemo
Imports DevExpress.DashboardCommon

Namespace DashboardDemo
    Public Partial Class YTDPerformanceModule
        Inherits DashboardDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(sender As Object, e As DataLoadingEventArgs)
            Dim dataGenerator As SalesOverviewDataGenerator = New SalesOverviewDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            e.Data = dataGenerator.Data
        End Sub
    End Class
End Namespace
