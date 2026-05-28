Imports DashboardMainDemo

Namespace DashboardDemo

    Public Partial Class SalesDetailsModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(ByVal sender As Object, ByVal e As DevExpress.DashboardCommon.DataLoadingEventArgs)
            Dim dataGenerator As SalesDetailsDataGenerator = New SalesDetailsDataGenerator(LoadData("DashboardSales"))
            dataGenerator.Generate()
            e.Data = dataGenerator.Data
        End Sub
    End Class
End Namespace
