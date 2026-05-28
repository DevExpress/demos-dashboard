Imports System.Collections.Generic
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin

Namespace DashboardMainDemo.Modules

    Public Partial Class ChampionsLeagueStatistics
        Inherits DashboardTutorialControl

        Public Sub New()
            InitializeComponent()
        End Sub

        Protected Overrides Sub SubscribeDashboardEvents()
            AddHandler Viewer.SetInitialDashboardState, AddressOf OnDashboardViewerSetInitialDashboardState
        End Sub

        Private Sub OnDashboardViewerSetInitialDashboardState(ByVal sender As Object, ByVal e As SetInitialDashboardStateEventArgs)
            Dim state As DashboardState = New DashboardState()
            state.Items.Add(New DashboardItemState("scatterChartLeagueStatistics") With {.MasterFilterValues = New List(Of Object())() From {New Object() {"Spain"}}})
            e.InitialState = state
        End Sub
    End Class
End Namespace
