Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Data
Imports System.Windows.Media
Imports DashboardMainDemo
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWpf
Imports DevExpress.Xpf.Charts
Imports DevExpress.XtraReports.UI
Imports XtraCharts = DevExpress.XtraCharts

Namespace DashboardDemo

    Public Partial Class CustomerSupportModule
        Inherits DashboardDemo.DashboardDemoModule

        Public Shared DashStylePropertyName As String = "DashStyleProperty"

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub DashboardControl_DataLoading(ByVal sender As Object, ByVal e As DevExpress.DashboardCommon.DataLoadingEventArgs)
            Dim data As DashboardMainDemo.CustomerSupportData = New DashboardMainDemo.CustomerSupportData(DashboardDemo.DemoUtils.LoadData("DashboardCustomerSupport"), DashboardDemo.DemoUtils.LoadData("DashboardEmployeesAndDepartments"))
            e.Data = data.CustomerSupport
        End Sub

        Private Sub DashboardControl_CustomExport(ByVal sender As Object, ByVal e As DevExpress.DashboardCommon.CustomExportEventArgs)
            For Each keyValue As System.Collections.Generic.KeyValuePair(Of String, DevExpress.XtraReports.UI.XRControl) In e.GetPrintableControls()
                If TypeOf keyValue.Value Is DevExpress.XtraReports.UI.XRChart Then
                    Dim chartContext As DevExpress.DashboardCommon.ChartContext = e.GetChartContext(keyValue.Key)
                    Dim chartItem As DevExpress.DashboardCommon.ChartDashboardItem = TryCast(Me.dashboardControl.Dashboard.Items(keyValue.Key), DevExpress.DashboardCommon.ChartDashboardItem)
                    Me.UpdateChart(chartItem, chartContext)
                End If
            Next
        End Sub

        Private Sub UpdateChart(ByVal chartItem As DevExpress.DashboardCommon.ChartDashboardItem, ByVal context As DevExpress.DashboardCommon.ChartContext)
            Dim lineSeries As System.Collections.Generic.List(Of DevExpress.DashboardCommon.SimpleSeries) = chartItem.Panes.SelectMany(Function(p) p.Series).OfType(Of DevExpress.DashboardCommon.SimpleSeries)().Where(Function(s) s.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line).ToList()
            For Each series As DevExpress.DashboardCommon.SimpleSeries In lineSeries
                Dim customPropertyValue As String = series.CustomProperties(DashboardDemo.CustomerSupportModule.DashStylePropertyName)
                Dim dashStyle As DevExpress.XtraCharts.DashStyle
                If Not String.IsNullOrEmpty(customPropertyValue) AndAlso System.[Enum].TryParse(customPropertyValue, True, dashStyle) Then
                    For Each chartSeries In context.GetControlSeries(series)
                        Dim view As DevExpress.XtraCharts.LineSeriesView = TryCast(chartSeries.View, DevExpress.XtraCharts.LineSeriesView)
                        If view IsNot Nothing Then view.LineStyle.DashStyle = dashStyle
                    Next
                End If
            Next
        End Sub
    End Class

    Public Class LineStyleConverter
        Implements System.Windows.Data.IMultiValueConverter

        Public Function Convert(ByVal values As Object(), ByVal targetType As System.Type, ByVal parameter As Object, ByVal culture As System.Globalization.CultureInfo) As Object Implements Global.System.Windows.Data.IMultiValueConverter.Convert
            If Not(TypeOf values(0) Is String AndAlso TypeOf values(1) Is String AndAlso TypeOf values(2) Is String) Then Return New DevExpress.Xpf.Charts.LineStyle(2) With {.DashStyle = System.Windows.Media.DashStyles.Solid}
            Dim dashboardItemName As String = CStr(values(0))
            Dim dashboardControlProvider As DevExpress.DashboardWpf.IDashboardControlProvider = CType(values(1), DevExpress.DashboardWpf.IDashboardControlProvider)
            Dim valueDataMember As String = CStr(values(2))
            Dim dashStyle As System.Windows.Media.DashStyle = System.Windows.Media.DashStyles.Solid
            Dim chart As DevExpress.DashboardCommon.ChartDashboardItem = TryCast(dashboardControlProvider.Dashboard.Items(dashboardItemName), DevExpress.DashboardCommon.ChartDashboardItem)
            Dim series As DevExpress.DashboardCommon.SimpleSeries = chart.Panes.SelectMany(Function(p) p.Series).OfType(Of DevExpress.DashboardCommon.SimpleSeries)().FirstOrDefault(Function(s) Equals(s.Value.UniqueId, valueDataMember))
            If series IsNot Nothing Then
                Dim propertyName As String = series.CustomProperties(DashboardDemo.CustomerSupportModule.DashStylePropertyName)
                If Not System.[String].IsNullOrEmpty(propertyName) Then
                    Select Case propertyName.ToLower()
                        Case "dash"
                            dashStyle = System.Windows.Media.DashStyles.Dash
                        Case "dot"
                            dashStyle = System.Windows.Media.DashStyles.Dot
                        Case "dashdot"
                            dashStyle = System.Windows.Media.DashStyles.DashDot
                        Case "dashdotdot"
                            dashStyle = System.Windows.Media.DashStyles.DashDotDot
                    End Select
                End If
            End If

            Return New DevExpress.Xpf.Charts.LineStyle(2) With {.DashStyle = dashStyle}
        End Function

        Public Function ConvertBack(ByVal value As Object, ByVal targetTypes As System.Type(), ByVal parameter As Object, ByVal culture As System.Globalization.CultureInfo) As Object() Implements Global.System.Windows.Data.IMultiValueConverter.ConvertBack
            Throw New System.NotImplementedException()
        End Function
    End Class
End Namespace
