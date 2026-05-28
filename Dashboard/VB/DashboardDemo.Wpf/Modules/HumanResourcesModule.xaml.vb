Imports DashboardMainDemo

Namespace DashboardDemo

    Public Partial Class HumanResourcesModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(ByVal sender As Object, ByVal e As DevExpress.DashboardCommon.DataLoadingEventArgs)
            Dim data As HumanResourcesData = New HumanResourcesData(LoadData("DashboardEmployeesAndDepartments"))
            If Equals(e.DataSourceComponentName, "dsEmployees") Then
                e.Data = data.EmployeeData
            ElseIf Equals(e.DataSourceComponentName, "dsDepartments") Then
                e.Data = data.DepartmentData
            End If
        End Sub
    End Class
End Namespace
