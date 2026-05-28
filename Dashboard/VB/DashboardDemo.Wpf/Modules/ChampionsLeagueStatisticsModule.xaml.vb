Imports System.Collections.Generic
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWpf
Imports DevExpress.DataAccess.Sql

Namespace DashboardDemo

    Public Partial Class ChampionsLeagueStatisticsModule
        Inherits DashboardDemoModule

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DashboardControl_ConfigureDataConnection(ByVal sender As Object, ByVal e As ConfigureDataConnectionEventArgs)
            PatchDataSourceConnectionParameters(CType(e.ConnectionParameters, ExtractDataSourceConnectionParameters))
        End Sub

        Private Sub DashboardControl_SetInitialDashboardState(ByVal sender As Object, ByVal e As SetInitialDashboardStateWpfEventArgs)
            Dim state As DashboardState = New DashboardState()
            state.Items.Add(New DashboardItemState("scatterChartLeagueStatistics") With {.MasterFilterValues = New List(Of Object())() From {New Object() {"Spain"}}})
            e.InitialState = state
        End Sub
    End Class
End Namespace
