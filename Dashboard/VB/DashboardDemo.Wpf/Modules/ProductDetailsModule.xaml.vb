Imports DevExpress.DashboardCommon
Imports DevExpress.Internal

Namespace DashboardDemo

    Public Partial Class ProductDetailsModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_ConfigureDataConnection(ByVal sender As Object, ByVal e As DevExpress.DataAccess.Sql.ConfigureDataConnectionEventArgs)
            PatchDataSourceConnectionParameters(CType(e.ConnectionParameters, ExtractDataSourceConnectionParameters))
        End Sub

        Private Sub DashboardControl_DashboardLoaded(ByVal sender As Object, ByVal e As DevExpress.DashboardWpf.DashboardLoadedEventArgs)
            Dim imageFolderPath As String = DataDirectoryHelper.GetDirectory("Data\ProductDetailsImages")
            Dim primaryImage As BoundImageDashboardItem = TryCast(e.Dashboard.Items("primaryImage"), BoundImageDashboardItem)
            If primaryImage IsNot Nothing Then primaryImage.UriPattern = imageFolderPath & "\{0}.jpg"
            Dim secondaryImage As BoundImageDashboardItem = TryCast(e.Dashboard.Items("secondaryImage"), BoundImageDashboardItem)
            If secondaryImage IsNot Nothing Then secondaryImage.UriPattern = imageFolderPath & "\{0} Secondary.jpg"
        End Sub
    End Class
End Namespace
