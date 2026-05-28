Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWeb
Imports DevExpress.XtraCharts
Imports DevExpress.XtraReports.UI
Imports System
Imports System.Collections.Generic
Imports System.Linq

Public Class ChartLineOptionsExtension
    Private ReadOnly Shared PropertyName As String = "DashStyleProperty"

    Public Shared Sub UpdateExportControl(ByVal e As CustomExportWebEventArgs)
        For Each keyValue In e.GetPrintableControls()
            Dim chartItem As ChartDashboardItem = TryCast(e.GetDashboardItem(keyValue.Key), ChartDashboardItem)
            If TypeOf keyValue.Value Is XRChart AndAlso chartItem IsNot Nothing Then
                Dim chartContext As ChartContext = e.GetChartContext(keyValue.Key)
                UpdateChart(chartItem, chartContext)
            End If
        Next keyValue
    End Sub
    Private Shared Sub UpdateChart(ByVal chartItem As ChartDashboardItem, ByVal context As ChartContext)
        For Each series In GetAllTargetChartSeries(chartItem).Where(Function(s) s.CustomProperties(PropertyName) IsNot Nothing)
            Dim customPropertyValue = series.CustomProperties(PropertyName)
            Dim dashStyle As DashStyle = Nothing
            If System.Enum.TryParse(customPropertyValue, True, dashStyle) Then
                For Each chartSeries In context.GetControlSeries(series)
                    Dim view As LineSeriesView = TryCast(chartSeries.View, LineSeriesView)
                    If view IsNot Nothing Then
                        view.LineStyle.DashStyle = dashStyle
                    End If
                Next chartSeries
            End If
        Next series
    End Sub
    Private Shared Function GetAllTargetChartSeries(ByVal chartItem As ChartDashboardItem) As IEnumerable(Of SimpleSeries)
        Dim supportedTypes() As SimpleSeriesType = { SimpleSeriesType.Line, SimpleSeriesType.StackedLine, SimpleSeriesType.FullStackedLine, SimpleSeriesType.StepLine, SimpleSeriesType.Spline }
        Return chartItem.Panes.SelectMany(Function(p) p.Series).OfType(Of SimpleSeries)().Where(Function(series) supportedTypes.Contains(series.SeriesType))
    End Function
End Class
