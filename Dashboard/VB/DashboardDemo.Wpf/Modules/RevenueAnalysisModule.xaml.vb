Imports DashboardMainDemo

Namespace DashboardDemo
    Public Partial Class RevenueAnalysisModule
        Inherits DashboardDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(sender As Object, e As DevExpress.DashboardCommon.DataLoadingEventArgs)
            Dim dataGenerator As RevenueAnalysisDataGenerator = New RevenueAnalysisDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            e.Data = dataGenerator.Data
        End Sub
    End Class
End Namespace
