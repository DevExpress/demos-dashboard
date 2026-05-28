Imports System
Imports DevExpress.DashboardCommon

Namespace DashboardMainDemo.Dashboards

    Public Partial Class ProductDetails
        Inherits Dashboard

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub ProductDetails_DashboardLoading(ByVal sender As Object, ByVal e As EventArgs)
            Dim primaryImage As BoundImageDashboardItem = TryCast(Items("primaryImage"), BoundImageDashboardItem)
            If primaryImage IsNot Nothing Then primaryImage.UriPattern = DataLoader.GetImagesFolder() & "\{0}.jpg"
            Dim secondaryImage As BoundImageDashboardItem = TryCast(Items("secondaryImage"), BoundImageDashboardItem)
            If secondaryImage IsNot Nothing Then secondaryImage.UriPattern = DataLoader.GetImagesFolder() & "\{0} Secondary.jpg"
        End Sub
    End Class
End Namespace
