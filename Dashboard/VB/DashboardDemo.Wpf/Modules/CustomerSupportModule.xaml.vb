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
        Inherits DashboardDemoModule
        Public Shared DashStylePropertyName As String = "DashStyleProperty"

        Public Sub New()
            InitializeComponent()
        End Sub
        Private Sub DashboardControl_DataLoading(sender As Object, e As DataLoadingEventArgs)
            Dim data As CustomerSupportData = New CustomerSupportData(LoadData("DashboardCustomerSupport"), LoadData("DashboardEmployeesAndDepartments"))
            e.Data = data.CustomerSupport
        End Sub
        Private Sub DashboardControl_CustomExport(sender As Object, e As CustomExportEventArgs)
            For Each keyValue In e.GetPrintableControls()
                If TypeOf keyValue.Value Is XRChart Then
                    Dim chartContext = e.GetChartContext(keyValue.Key)
                    Dim chartItem As ChartDashboardItem = TryCast(dashboardControl.Dashboard.Items(keyValue.Key), ChartDashboardItem)
                    UpdateChart(chartItem, chartContext)
                End If
            Next
        End Sub
        Private Sub UpdateChart(chartItem As ChartDashboardItem, context As ChartContext)
            Dim lineSeries As List(Of SimpleSeries) = chartItem.Panes.SelectMany(Function(p) p.Series).OfType(Of SimpleSeries)().Where(Function(s) s.SeriesType = SimpleSeriesType.Line).ToList()
            For Each series As SimpleSeries In lineSeries
                Dim customPropertyValue = series.CustomProperties(DashStylePropertyName)
                Dim dashStyle As XtraCharts.DashStyle
                If Not String.IsNullOrEmpty(customPropertyValue) AndAlso [Enum].TryParse(customPropertyValue, True, dashStyle) Then
                    For Each chartSeries In context.GetControlSeries(series)
                        Dim view As XtraCharts.LineSeriesView = TryCast(chartSeries.View, XtraCharts.LineSeriesView)
                        If view IsNot Nothing Then view.LineStyle.DashStyle = dashStyle
                    Next
                End If
            Next
        End Sub
    End Class

    Public Class LineStyleConverter
        Implements IMultiValueConverter
        Public Function Convert(values As Object(), targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IMultiValueConverter.Convert
            If Not (TypeOf values(0) Is String AndAlso TypeOf values(1) Is String AndAlso TypeOf values(2) Is String) Then Return New LineStyle(2) With {
.DashStyle = DashStyles.Solid
}
            Dim dashboardItemName = CStr(values(0))
            Dim dashboardControlProvider = CType(values(1), IDashboardControlProvider)
            Dim valueDataMember = CStr(values(2))
            Dim dashStyle = DashStyles.Solid
            Dim chart As ChartDashboardItem = TryCast(dashboardControlProvider.Dashboard.Items(dashboardItemName), ChartDashboardItem)
            Dim series As SimpleSeries = chart.Panes.SelectMany(Function(p) p.Series).OfType(Of SimpleSeries)().FirstOrDefault(Function(s) Equals(s.Value.UniqueId, valueDataMember))
            If series IsNot Nothing Then
                Dim propertyName = series.CustomProperties(CustomerSupportModule.DashStylePropertyName)
                If Not String.IsNullOrEmpty(propertyName) Then
                    Select Case propertyName.ToLower()
                        Case "dash"
                            dashStyle = DashStyles.Dash
                        Case "dot"
                            dashStyle = DashStyles.Dot
                        Case "dashdot"
                            dashStyle = DashStyles.DashDot
                        Case "dashdotdot"
                            dashStyle = DashStyles.DashDotDot
                    End Select
                End If
            End If
            Return New LineStyle(2) With {
                .DashStyle = dashStyle
            }
        End Function
        Public Function ConvertBack(value As Object, targetTypes As Type(), parameter As Object, culture As CultureInfo) As Object() Implements IMultiValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
