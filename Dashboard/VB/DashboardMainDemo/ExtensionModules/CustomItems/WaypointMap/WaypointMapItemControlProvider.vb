Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports System.Windows.Forms
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin
Imports DevExpress.XtraMap
Imports DevExpress.XtraReports.UI

Namespace DashboardMainDemo

    Public Class WaypointMapItemControlProvider
        Inherits DevExpress.DashboardWin.CustomControlProviderBase

        Public Shared ReadOnly Property AzureCopyright As String
            Get
                Return "Copyright © " & System.DateTime.Now.Year & " Microsoft and its suppliers. All rights reserved."
            End Get
        End Property

        Private ReadOnly defaultLineColor As System.Drawing.Color = System.Drawing.Color.FromArgb(125, 40, 67, 119)

        Private ReadOnly highlightLineColor As System.Drawing.Color = System.Drawing.Color.FromArgb(200, 40, 67, 119)

        Private ReadOnly SelectionLineColor As System.Drawing.Color = System.Drawing.Color.FromArgb(255, 40, 67, 119)

        Private ReadOnly dashboardItem As DevExpress.DashboardCommon.CustomDashboardItem(Of DashboardMainDemo.WaypointMapItemMetadata)

        Private ReadOnly map As DevExpress.XtraMap.MapControl

        Private ReadOnly vectorLayer As DevExpress.XtraMap.VectorItemsLayer

        Private ReadOnly mapItemStorage As DevExpress.XtraMap.MapItemStorage

        Private validationInfoItem As DevExpress.XtraMap.MapOverlayTextItem

        Private flatData As DevExpress.DashboardCommon.DashboardFlatDataSource

        Private skipSelectionEvent As Boolean = False

        Protected Overrides ReadOnly Property Control As Control
            Get
                Return Me.map
            End Get
        End Property

        Public Sub New(ByVal dashboardItem As DevExpress.DashboardCommon.CustomDashboardItem(Of DashboardMainDemo.WaypointMapItemMetadata), ByVal azureKey As String)
            Me.dashboardItem = dashboardItem
            Me.map = New DevExpress.XtraMap.MapControl()
            Me.map.PrintOptions.ImageFormat = DevExpress.XtraMap.Printing.PrintImageFormat.Svg
            AddHandler Me.map.MapItemClick, AddressOf Me.MapItemClickHandler
            Me.map.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            Me.map.NavigationPanelOptions.Visible = False
            Dim imageLayer As DevExpress.XtraMap.ImageLayer = New DevExpress.XtraMap.ImageLayer() With {.Transparency = 1}
            Me.mapItemStorage = New DevExpress.XtraMap.MapItemStorage()
            Me.vectorLayer = New DevExpress.XtraMap.VectorItemsLayer()
            Me.vectorLayer.Data = Me.mapItemStorage
            Me.map.Layers.Add(imageLayer)
            Me.map.Layers.Add(Me.vectorLayer)
            imageLayer.DataProvider = New DevExpress.XtraMap.AzureMapDataProvider() With {.AzureKey = azureKey, .Tileset = DevExpress.XtraMap.AzureTileset.BaseRoad}
            Me.SetupMapOverlays()
            AddHandler Me.map.SelectionChanged, AddressOf Me.Map_SelectionChanged
        End Sub

        Protected Overrides Sub UpdateControl(ByVal customItemData As DevExpress.DashboardCommon.CustomItemData)
            Me.flatData = customItemData.GetFlatData()
            Me.mapItemStorage.Items.BeginUpdate()
            Me.mapItemStorage.Items.Clear()
            If Me.ValidateBindings() Then Me.PopulateMapItems(Me.flatData)
            Me.mapItemStorage.Items.EndUpdate()
            Me.map.ZoomToFitLayerItems()
            Me.SetSelectionMode()
        End Sub

        Protected Overrides Sub SetSelection(ByVal selection As DevExpress.DashboardCommon.CustomItemSelection)
            Me.skipSelectionEvent = True
            Me.vectorLayer.SelectedItems.Clear()
            Dim selectedRows As System.Collections.Generic.IList(Of DevExpress.DashboardCommon.DashboardFlatDataSourceRow) = selection.GetDashboardFlatDataSourceRows(Me.flatData)
            Dim selectedLines As System.Collections.Generic.IEnumerable(Of DevExpress.XtraMap.MapItem) = Me.mapItemStorage.Items.Where(Function(item) selectedRows.Contains(TryCast(item.Tag, DevExpress.DashboardCommon.DashboardFlatDataSourceRow)))
            Me.vectorLayer.SelectedItems.AddRange(selectedLines.ToList())
            Me.skipSelectionEvent = False
        End Sub

        Protected Overrides Function GetPrintableControl(ByVal customItemData As DevExpress.DashboardCommon.CustomItemData, ByVal exportInfo As DevExpress.DashboardCommon.CustomItemExportInfo) As XRControl
            Dim container As DevExpress.XtraReports.UI.PrintableComponentContainer = New DevExpress.XtraReports.UI.PrintableComponentContainer()
            container.PrintableComponent = Me.map
            Return container
        End Function

        Private Sub Map_SelectionChanged(ByVal sender As Object, ByVal e As DevExpress.XtraMap.MapSelectionChangedEventArgs)
            If Me.skipSelectionEvent Then Return
            Dim selectedRows As System.Collections.Generic.IEnumerable(Of DevExpress.DashboardCommon.DashboardFlatDataSourceRow) = e.Selection.OfType(Of DevExpress.XtraMap.MapPolyline)().[Select](Function(polyline) polyline.Tag).OfType(Of DevExpress.DashboardCommon.DashboardFlatDataSourceRow)()
            If selectedRows.Count() > 0 AndAlso Me.Interactivity.CanSetMasterFilter Then
                Me.Interactivity.SetMasterFilter(selectedRows)
            ElseIf Me.Interactivity.CanClearMasterFilter Then
                Me.Interactivity.ClearMasterFilter()
            End If
        End Sub

        Private Sub MapItemClickHandler(ByVal sender As Object, ByVal e As DevExpress.XtraMap.MapItemClickEventArgs)
            e.Handled = e.MouseArgs.Button = System.Windows.Forms.MouseButtons.Right
        End Sub

        Private Function ValidateBindings() As Boolean
            If Me.Interactivity.IsDrillDownEnabled Then
                Me.validationInfoItem.Text = "Waypoint Map Item does not support Drill-Down"
                Me.validationInfoItem.Visible = True
                Return False
            Else
                Me.validationInfoItem.Visible = False
            End If

            Return Me.dashboardItem.Metadata.SourceLatitude IsNot Nothing AndAlso Me.dashboardItem.Metadata.SourceLongitude IsNot Nothing AndAlso Me.dashboardItem.Metadata.TargetLatitude IsNot Nothing AndAlso Me.dashboardItem.Metadata.TargetLongitude IsNot Nothing
        End Function

        Private Sub PopulateMapItems(ByVal flatData As DevExpress.DashboardCommon.DashboardFlatDataSource)
            For Each dataRow As DevExpress.DashboardCommon.DashboardFlatDataSourceRow In flatData
                Dim startPoint As DevExpress.XtraMap.CartesianPoint = New DevExpress.XtraMap.CartesianPoint(System.Convert.ToDouble(flatData.GetValue(Me.dashboardItem.Metadata.SourceLongitude.UniqueId, dataRow)), System.Convert.ToDouble(flatData.GetValue(Me.dashboardItem.Metadata.SourceLatitude.UniqueId, dataRow)))
                Dim endPoint As DevExpress.XtraMap.CartesianPoint = New DevExpress.XtraMap.CartesianPoint(System.Convert.ToDouble(flatData.GetValue(Me.dashboardItem.Metadata.TargetLongitude.UniqueId, dataRow)), System.Convert.ToDouble(flatData.GetValue(Me.dashboardItem.Metadata.TargetLatitude.UniqueId, dataRow)))
                Dim polyline As DevExpress.XtraMap.MapPolyline = New DevExpress.XtraMap.MapPolyline() With {.Tag = dataRow}
                polyline.Points.AddRange(New DevExpress.XtraMap.CartesianPoint() {startPoint, endPoint})
                Me.SetPolylineDrawOptions(polyline)
                Me.mapItemStorage.Items.Add(polyline)
            Next
        End Sub

        Private Sub SetSelectionMode()
            Select Case Me.Interactivity.MasterFilterMode
                Case DevExpress.DashboardCommon.DashboardItemMasterFilterMode.None
                    Me.map.SelectionMode = DevExpress.XtraMap.ElementSelectionMode.None
                    Me.vectorLayer.EnableHighlighting = False
                    Return
                Case DevExpress.DashboardCommon.DashboardItemMasterFilterMode.Multiple
                    Me.map.SelectionMode = DevExpress.XtraMap.ElementSelectionMode.Extended
                    Me.vectorLayer.EnableHighlighting = True
                Case DevExpress.DashboardCommon.DashboardItemMasterFilterMode.[Single]
                    Me.map.SelectionMode = DevExpress.XtraMap.ElementSelectionMode.[Single]
                    Me.vectorLayer.EnableHighlighting = True
            End Select
        End Sub

        Private Sub SetPolylineDrawOptions(ByVal shape As DevExpress.XtraMap.MapPolyline)
            shape.IsGeodesic = True
            shape.Stroke = Me.defaultLineColor
            shape.StrokeWidth = 3
            shape.SelectedStroke = Me.SelectionLineColor
            shape.SelectedStrokeWidth = 4
            shape.HighlightedStroke = Me.highlightLineColor
            shape.HighlightedStrokeWidth = 4
        End Sub

        Private Sub SetupMapOverlays()
            Dim validationOverlay As DevExpress.XtraMap.MapOverlay = New DevExpress.XtraMap.MapOverlay() With {.Alignment = System.Drawing.ContentAlignment.MiddleCenter}
            Me.validationInfoItem = New DevExpress.XtraMap.MapOverlayTextItem() With {.Visible = False}
            validationOverlay.Items.Add(Me.validationInfoItem)
            Me.map.Overlays.Add(validationOverlay)
            Dim copyrightOverlay As DevExpress.XtraMap.MapOverlay = New DevExpress.XtraMap.MapOverlay() With {.Alignment = System.Drawing.ContentAlignment.BottomRight}
            Using stream As System.IO.Stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("DashboardMainDemo.Images.AzureMapLogo.png")
                If stream IsNot Nothing Then
                    Dim copyrightImageItem As DevExpress.XtraMap.MapOverlayImageItem = New DevExpress.XtraMap.MapOverlayImageItem()
                    copyrightImageItem.Image = System.Drawing.Image.FromStream(stream)
                    copyrightImageItem.Alignment = System.Drawing.ContentAlignment.MiddleLeft
                    copyrightOverlay.Items.Add(copyrightImageItem)
                End If
            End Using

            Dim copyrightLabelItem As DevExpress.XtraMap.MapOverlayTextItem = New DevExpress.XtraMap.MapOverlayTextItem()
            copyrightLabelItem.Text = DashboardMainDemo.WaypointMapItemControlProvider.AzureCopyright
            copyrightLabelItem.Alignment = System.Drawing.ContentAlignment.MiddleRight
            copyrightOverlay.Items.Add(copyrightLabelItem)
            Me.map.Overlays.Add(copyrightOverlay)
        End Sub
    End Class
End Namespace
