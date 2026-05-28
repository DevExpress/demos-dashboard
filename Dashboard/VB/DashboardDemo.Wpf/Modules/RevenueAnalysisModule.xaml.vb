Imports DashboardMainDemo

Namespace DashboardDemo

    Public Partial Class RevenueAnalysisModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(ByVal sender As Object, ByVal e As DevExpress.DashboardCommon.DataLoadingEventArgs)
            Dim dataGenerator As RevenueAnalysisDataGenerator = New RevenueAnalysisDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            e.Data = dataGenerator.Data
        End Sub
    End Class
End Namespace
