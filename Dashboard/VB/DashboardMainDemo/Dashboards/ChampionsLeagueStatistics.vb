Imports System.Collections.Generic
Imports DevExpress.DashboardCommon

Namespace DashboardMainDemo.Dashboards

    Public Partial Class ChampionsLeagueStatistics
        Inherits Dashboard

        Public Sub New()
            InitializeComponent()
            Parameters("Seasons").Value = New List(Of Object) From {"2024-25", "2023-24", "2022-23"}
        End Sub
    End Class
End Namespace
