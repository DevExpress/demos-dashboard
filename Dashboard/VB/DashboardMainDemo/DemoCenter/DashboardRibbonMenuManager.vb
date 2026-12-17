Imports DashboardMainDemo.Modules
Imports DevExpress.DXperience.Demos
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon

Namespace DashboardMainDemo

    Public Class DashboardRibbonMenuManager
        Inherits RibbonMenuManager

        Const EditDashboardImageUri As String = "dashboards/dashboarddesigner"

        Const DashboardPageGroupName As String = "Dashboard"

        Const EditDashboardButtonName As String = "Edit"

        Public Sub New(ByVal parentForm As RibbonMainForm)
            MyBase.New(parentForm)
            CreateEditDashboardBarItem(parentForm, parentForm.RibbonControl)
        End Sub

        Private Sub CreateEditDashboardBarItem(ByVal parentForm As RibbonMainForm, ByVal ribbon As RibbonControl)
            Dim pageGroup As RibbonPageGroup = New RibbonPageGroup(DashboardPageGroupName)
            pageGroup.AllowMinimize = False
            pageGroup.AllowTextClipping = False
            pageGroup.ShowCaptionButton = False
            parentForm.MainPage.Groups.Insert(0, pageGroup)
            Dim editDashboardBarItem As BarButtonItem = New BarButtonItem(ribbon.Manager, EditDashboardButtonName)
            AddHandler editDashboardBarItem.ItemClick, AddressOf EditDashboardItemClick
            editDashboardBarItem.ImageOptions.ImageUri.Uri = EditDashboardImageUri
            pageGroup.ItemLinks.Add(editDashboardBarItem)
        End Sub

        Private Sub EditDashboardItemClick(ByVal sender As Object, ByVal e As ItemClickEventArgs)
            Dim tutorial As DashboardTutorialControl = DashboardDemoHelper.CurrentModule
            If tutorial IsNot Nothing Then tutorial.PerformDashboardEdit()
        End Sub
    End Class
End Namespace
