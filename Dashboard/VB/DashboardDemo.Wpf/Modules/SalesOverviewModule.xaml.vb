Imports DashboardMainDemo

Namespace DashboardDemo
    Public Partial Class SalesOverviewModule
        Inherits DashboardDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(sender As Object, e As DevExpress.DashboardCommon.DataLoadingEventArgs)
            Dim dataGenerator As SalesOverviewDataGenerator = New SalesOverviewDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            e.Data = dataGenerator.Data
        End Sub
    End Class
End Namespace
