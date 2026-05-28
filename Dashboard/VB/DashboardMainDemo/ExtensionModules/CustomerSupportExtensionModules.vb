Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports System.Linq
Imports System.Windows.Forms
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin
Imports DevExpress.Utils.Svg
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraCharts
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI

Namespace DashboardMainDemo.DesignerExtensionModules

    Public Class ChartSeriesLineTypeModule
        Implements IExtensionModule

#Region "Helpers"
        Public Class SeriesLineStyle

            <Display(Order:=-1)>
            Public Property Id As String

            <Editable(False)>
            Public Property Series As String

            Public Property Style As DashStyle

            Public Sub New(ByVal id As String, ByVal dashStyle As DashStyle, ByVal seriesName As String)
                Me.Id = id
                Style = dashStyle
                Series = seriesName
            End Sub
        End Class

        Public Class SeriesSelectorControl
            Inherits XtraUserControl

            Public Sub New()
                Width = 400
                Height = 200
                AutoScaleDimensions = New System.Drawing.SizeF(6F, 13F)
                AutoScaleMode = AutoScaleMode.Font
                Dock = DockStyle.Top
            End Sub

            Public Sub New(ByVal seriesLine As BindingList(Of SeriesLineStyle))
                Me.New()
                SetUpGrid(seriesLine)
            End Sub

            Private Sub SetUpGrid(ByVal chartControlSeriesNames As BindingList(Of SeriesLineStyle))
                Dim gridControl As GridControl = New GridControl()
                gridControl.DataSource = chartControlSeriesNames
                gridControl.Dock = DockStyle.Fill
                Controls.Add(gridControl)
                gridControl.ForceInitialize()
                Dim gridView As GridView = TryCast(gridControl.MainView, GridView)
                Dim styleColumn As Columns.GridColumn = gridView.Columns("Style")
                styleColumn.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
                Dim lineStyleEditor As RepositoryItemComboBox = New RepositoryItemComboBox()
                lineStyleEditor.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
                Dim targetStyles As DashStyle() = New DashStyle() {DashStyle.Solid, DashStyle.Dash, DashStyle.Dot, DashStyle.DashDot, DashStyle.DashDotDot}
                lineStyleEditor.Items.AddRange(targetStyles)
                styleColumn.ColumnEdit = lineStyleEditor
            End Sub
        End Class

        Private Shared Function GetAllTargetChartSeries(ByVal chartItem As ChartDashboardItem) As IEnumerable(Of SimpleSeries)
            Dim supportedTypes As SimpleSeriesType() = New SimpleSeriesType() {SimpleSeriesType.Line, SimpleSeriesType.StackedLine, SimpleSeriesType.FullStackedLine, SimpleSeriesType.StepLine, SimpleSeriesType.Spline}
            Return chartItem.Panes.SelectMany(Function(p) p.Series).OfType(Of SimpleSeries)().Where(Function(series) supportedTypes.Contains(series.SeriesType))
        End Function

#End Region
#Region "Common part"
        Private ReadOnly PropertyName As String = "DashStyleProperty"

        Private designer As DashboardDesigner

        Private barItem As BarItem

        Private ReadOnly Property Dashboard As Dashboard
            Get
                Return dashboardControl.Dashboard
            End Get
        End Property

        Private dashboardControl As IDashboardControl

        Private Sub AttachDashboardControl(ByVal dashboardControl As IDashboardControl)
            If dashboardControl IsNot Nothing Then
                Me.dashboardControl = dashboardControl
                AddHandler Me.dashboardControl.DashboardItemControlUpdated, AddressOf OnDashboardItemControlUpdated
                AddHandler Me.dashboardControl.CustomExport, AddressOf OnCustomExport
            End If
        End Sub

        Private Sub DetachDashboardControl()
            If dashboardControl IsNot Nothing Then
                RemoveHandler dashboardControl.DashboardItemControlUpdated, AddressOf OnDashboardItemControlUpdated
                RemoveHandler dashboardControl.CustomExport, AddressOf OnCustomExport
                dashboardControl = Nothing
            End If
        End Sub

        Private Sub OnDashboardItemControlUpdated(ByVal sender As Object, ByVal e As DashboardItemControlEventArgs)
            Dim chartItem As ChartDashboardItem = TryCast(Dashboard.Items(e.DashboardItemName), ChartDashboardItem)
            If chartItem IsNot Nothing Then UpdateChart(chartItem, e.ChartContext)
        End Sub

        Private Sub OnCustomExport(ByVal sender As Object, ByVal e As CustomExportEventArgs)
            For Each keyValue As KeyValuePair(Of String, XRControl) In e.GetPrintableControls()
                If TypeOf keyValue.Value Is XRChart Then
                    Dim chartContext As ChartContext = e.GetChartContext(keyValue.Key)
                    Dim chartItem As ChartDashboardItem = TryCast(Dashboard.Items(keyValue.Key), ChartDashboardItem)
                    UpdateChart(chartItem, chartContext)
                End If
            Next
        End Sub

        Private Sub UpdateChart(ByVal chartItem As ChartDashboardItem, ByVal context As ChartContext)
            For Each series As SimpleSeries In GetAllTargetChartSeries(chartItem).Where(Function(s) Not Equals(s.CustomProperties(PropertyName), Nothing))
                Dim customPropertyValue As String = series.CustomProperties(PropertyName)
                Dim dashStyle As DashStyle
                If [Enum].TryParse(customPropertyValue, True, dashStyle) Then
                    For Each chartSeries As Series In context.GetControlSeries(series)
                        Dim view As LineSeriesView = TryCast(chartSeries.View, LineSeriesView)
                        If view IsNot Nothing Then view.LineStyle.DashStyle = dashStyle
                    Next
                End If
            Next
        End Sub

#End Region
#Region "Viewer part"
        Public Sub AttachViewer(ByVal viewer As DashboardViewer) Implements IExtensionModule.AttachViewer
            AttachDashboardControl(viewer)
        End Sub

        Public Sub DetachViewer() Implements IExtensionModule.DetachViewer
            DetachDashboardControl()
        End Sub

#End Region
#Region "Designer part"
        Public Sub AttachDesigner(ByVal designer As DashboardDesigner) Implements IExtensionModule.AttachDesigner
            If designer IsNot Nothing Then
                AttachDashboardControl(designer)
                Me.designer = designer
                Dim barIcon As SvgImage = SvgImage.FromResources("DashboardMainDemo.Images.LineType.svg", GetType(frmMain).Assembly)
                barItem = AddBarItem("Line Style", barIcon)
                AddHandler barItem.ItemClick, AddressOf EditCustomPropertyValue
                AddHandler Me.designer.DashboardItemSelected, AddressOf OnDashboardItemSelected
                AddHandler Me.designer.DashboardOptionsChanged, AddressOf OnDashboardOptionsChanged
            End If
        End Sub

        Public Sub DetachDesigner() Implements IExtensionModule.DetachDesigner
            If designer IsNot Nothing Then
                RemoveHandler barItem.ItemClick, AddressOf EditCustomPropertyValue
                RemoveBarItem()
                RemoveHandler designer.DashboardItemSelected, AddressOf OnDashboardItemSelected
                RemoveHandler designer.DashboardOptionsChanged, AddressOf OnDashboardOptionsChanged
                DetachDashboardControl()
                designer = Nothing
            End If
        End Sub

        Private Sub OnDashboardOptionsChanged(ByVal sender As Object, ByVal e As EventArgs)
            UpdateBarItem()
        End Sub

        Private Sub OnDashboardItemSelected(ByVal sender As Object, ByVal e As DashboardItemSelectedEventArgs)
            UpdateBarItem()
        End Sub

        Private Function AddBarItem(ByVal caption As String, ByVal barImage As SvgImage) As BarButtonItem
            Dim page As RibbonPage = designer.Ribbon.GetDashboardRibbonPage(DashboardBarItemCategory.ChartTools, DashboardRibbonPage.Design)
            Dim groupName As String = "Line style"
            Dim group As RibbonPageGroup = page.GetGroupByName(groupName)
            If group Is Nothing Then
                group = New RibbonPageGroup(groupName) With {.Name = groupName}
                page.Groups.Add(group)
            End If

            group.AllowTextClipping = False
            Dim barItem As BarButtonItem = New BarButtonItem(designer.BarManager, caption)
            barItem.ImageOptions.SvgImage = barImage
            group.ItemLinks.Add(barItem)
            Return barItem
        End Function

        Private Sub RemoveBarItem()
            If designer.BarManager IsNot Nothing Then designer.BarManager.Items.Remove(barItem)
        End Sub

        Private Sub UpdateBarItem()
            Dim chartItem As ChartDashboardItem = TryCast(designer.SelectedDashboardItem, ChartDashboardItem)
            If chartItem IsNot Nothing AndAlso barItem IsNot Nothing Then barItem.Enabled = GetAllTargetChartSeries(chartItem).Count() > 0
        End Sub

        Private Sub EditCustomPropertyValue(ByVal sender As Object, ByVal e As ItemClickEventArgs)
            Dim chartItem As ChartDashboardItem = TryCast(designer.SelectedDashboardItem, ChartDashboardItem)
            If chartItem IsNot Nothing Then
                Dim chartSeries As IEnumerable(Of SimpleSeries) = GetAllTargetChartSeries(chartItem)
                Dim lineStyles As BindingList(Of SeriesLineStyle) = PrepareDataFromCustomProperties(chartSeries)
                Using selector As SeriesSelectorControl = New SeriesSelectorControl(lineStyles)
                    If XtraDialog.Show(selector, "Line Style", MessageBoxButtons.OKCancel) = DialogResult.OK Then WriteCustomProperties(chartSeries, lineStyles)
                End Using
            End If
        End Sub

        Private Function PrepareDataFromCustomProperties(ByVal chartSeries As IEnumerable(Of SimpleSeries)) As BindingList(Of SeriesLineStyle)
            Dim lineStyles As BindingList(Of SeriesLineStyle) = New BindingList(Of SeriesLineStyle)()
            For Each series As SimpleSeries In chartSeries
                Dim propertyValue As String = series.CustomProperties(PropertyName)
                Dim style As DashStyle
                If Not [Enum].TryParse(propertyValue, True, style) Then style = DashStyle.Solid
                lineStyles.Add(New SeriesLineStyle(series.Value.UniqueId, style, series.GetDisplayName()))
            Next

            Return lineStyles
        End Function

        Private Sub WriteCustomProperties(ByVal chartSeries As IEnumerable(Of SimpleSeries), ByVal lineStyles As BindingList(Of SeriesLineStyle))
            For Each style As SeriesLineStyle In lineStyles
                Dim cpProvider As ICustomPropertyProvider = chartSeries.First(Function(x) Equals(x.Value.UniqueId, style.Id))
                Dim prevCustomPropertyValue As String = cpProvider.CustomProperties(PropertyName)
                Dim newCustomPropertyValue As String = style.Style.ToString().ToLower()
                If Not Equals(prevCustomPropertyValue, newCustomPropertyValue) Then designer.AddToHistory(New CustomPropertyHistoryItem(cpProvider, PropertyName, newCustomPropertyValue, "Line Style is changed"))
            Next
        End Sub
#End Region
    End Class
End Namespace
