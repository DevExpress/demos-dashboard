Imports DevExpress.DashboardCommon

Namespace DashboardMainDemo.Dashboards

    Partial Class DataFederation

        ''' <summary>
        ''' Required designer variable.
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

        ''' <summary> 
        ''' Clean up any resources being used.
        ''' </summary>
        ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing AndAlso (Me.components IsNot Nothing) Then
                Me.components.Dispose()
            End If

            MyBase.Dispose(disposing)
        End Sub

#Region "Component Designer generated code"
        ''' <summary>
        ''' Required method for Designer support - do not modify
        ''' the contents of this method with the code editor.
        ''' </summary>
        Private Sub InitializeComponent()
            Dim fieldInfo1 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo2 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim excelWorksheetSettings1 As DevExpress.DataAccess.Excel.ExcelWorksheetSettings = New DevExpress.DataAccess.Excel.ExcelWorksheetSettings()
            Dim excelSourceOptions1 As DevExpress.DataAccess.Excel.ExcelSourceOptions = New DevExpress.DataAccess.Excel.ExcelSourceOptions(excelWorksheetSettings1)
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DashboardMainDemo.Dashboards.DataFederation))
            Dim dimension1 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim gridDimensionColumn1 As DevExpress.DashboardCommon.GridDimensionColumn = New DevExpress.DashboardCommon.GridDimensionColumn()
            Dim measure1 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim gridMeasureColumn1 As DevExpress.DashboardCommon.GridMeasureColumn = New DevExpress.DashboardCommon.GridMeasureColumn()
            Dim dimension2 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim gridDimensionColumn2 As DevExpress.DashboardCommon.GridDimensionColumn = New DevExpress.DashboardCommon.GridDimensionColumn()
            Dim dimension3 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim gridDimensionColumn3 As DevExpress.DashboardCommon.GridDimensionColumn = New DevExpress.DashboardCommon.GridDimensionColumn()
            Dim dimension4 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim gridDimensionColumn4 As DevExpress.DashboardCommon.GridDimensionColumn = New DevExpress.DashboardCommon.GridDimensionColumn()
            Dim measure2 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure3 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim gridDeltaColumn1 As DevExpress.DashboardCommon.GridDeltaColumn = New DevExpress.DashboardCommon.GridDeltaColumn()
            Dim selectNode1 As DevExpress.DataAccess.DataFederation.SelectNode = New DevExpress.DataAccess.DataFederation.SelectNode()
            Dim sourceNode1 As DevExpress.DataAccess.DataFederation.SourceNode = New DevExpress.DataAccess.DataFederation.SourceNode()
            Dim source1 As DevExpress.DataAccess.DataFederation.Source = New DevExpress.DataAccess.DataFederation.Source()
            Dim sourceNode2 As DevExpress.DataAccess.DataFederation.SourceNode = New DevExpress.DataAccess.DataFederation.SourceNode()
            Dim source2 As DevExpress.DataAccess.DataFederation.Source = New DevExpress.DataAccess.DataFederation.Source()
            Dim joinElement1 As DevExpress.DataAccess.DataFederation.JoinElement = New DevExpress.DataAccess.DataFederation.JoinElement()
            Dim dimension5 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure4 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartPane1 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries1 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim dashboardLayoutGroup1 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup2 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup3 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem1 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem2 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutGroup4 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem3 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem4 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Me.dashboardExcelDataSource1 = New DevExpress.DashboardCommon.DashboardExcelDataSource()
            Me.dsSales = New DevExpress.DashboardCommon.DashboardObjectDataSource()
            Me.gridDashboardItem1 = New DevExpress.DashboardCommon.GridDashboardItem()
            Me.gridDashboardItem2 = New DevExpress.DashboardCommon.GridDashboardItem()
            Me.gridDashboardItem3 = New DevExpress.DashboardCommon.GridDashboardItem()
            Me.dashboardFederationDataSource1 = New DevExpress.DashboardCommon.DashboardFederationDataSource()
            Me.groupDashboardItem1 = New DevExpress.DashboardCommon.DashboardItemGroup()
            Me.chartDashboardItem2 = New DevExpress.DashboardCommon.ChartDashboardItem()
            CType((Me.dashboardExcelDataSource1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dsSales), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.gridDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.gridDashboardItem2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.gridDashboardItem3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dashboardFederationDataSource1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.groupDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartDashboardItem2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me), System.ComponentModel.ISupportInitialize).BeginInit()
            ' 
            ' dashboardExcelDataSource1
            ' 
            Me.dashboardExcelDataSource1.ComponentName = "dashboardExcelDataSource1"
            Me.dashboardExcelDataSource1.FileName = "|DataDirectory|\Data\SalesOverviewSensitiveData.xlsx"
            Me.dashboardExcelDataSource1.Name = "Excel Data Source 1"
            Me.dashboardExcelDataSource1.ResultSchemaSerializable = "PFZpZXc+PEZpZWxkIE5hbWU9IkNhdGVnb3J5IiBUeXBlPSJTdHJpbmciIC8+PEZpZWxkIE5hbWU9Ik1hb" & "mFnZXIiIFR5cGU9IlN0cmluZyIgLz48L1ZpZXc+"
            fieldInfo1.Name = "Category"
            fieldInfo1.Type = GetType(String)
            fieldInfo2.Name = "Manager"
            fieldInfo2.Type = GetType(String)
            Me.dashboardExcelDataSource1.Schema.AddRange(New DevExpress.DataAccess.Excel.FieldInfo() {fieldInfo1, fieldInfo2})
            excelWorksheetSettings1.CellRange = Nothing
            excelWorksheetSettings1.WorksheetName = "Sheet1"
            excelSourceOptions1.ImportSettings = excelWorksheetSettings1
            Me.dashboardExcelDataSource1.SourceOptions = excelSourceOptions1
            ' 
            ' dsSales
            ' 
            Me.dsSales.ComponentName = "dsSales"
            Me.dsSales.DataMember = "DataItem"
            Me.dsSales.DataSchema = resources.GetString("dsSales.DataSchema")
            Me.dsSales.Name = "Sales"
            ' 
            ' gridDashboardItem1
            ' 
            dimension1.DataMember = "Category"
            gridDimensionColumn1.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDimensionColumn1.AddDataItem("Dimension", dimension1)
            measure1.DataMember = "Sales"
            gridMeasureColumn1.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridMeasureColumn1.AddDataItem("Measure", measure1)
            Me.gridDashboardItem1.Columns.AddRange(New DevExpress.DashboardCommon.GridColumnBase() {gridDimensionColumn1, gridMeasureColumn1})
            Me.gridDashboardItem1.ComponentName = "gridDashboardItem1"
            Me.gridDashboardItem1.DataItemRepository.Clear()
            Me.gridDashboardItem1.DataItemRepository.Add(dimension1, "DataItem0")
            Me.gridDashboardItem1.DataItemRepository.Add(measure1, "DataItem1")
            Me.gridDashboardItem1.DataSource = Me.dsSales
            Me.gridDashboardItem1.InteractivityOptions.IgnoreMasterFilters = False
            Me.gridDashboardItem1.Name = "Sales Data - Object Data Source "
            Me.gridDashboardItem1.ShowCaption = True
            ' 
            ' gridDashboardItem2
            ' 
            dimension2.DataMember = "Category"
            gridDimensionColumn2.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDimensionColumn2.AddDataItem("Dimension", dimension2)
            dimension3.DataMember = "Manager"
            gridDimensionColumn3.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDimensionColumn3.AddDataItem("Dimension", dimension3)
            Me.gridDashboardItem2.Columns.AddRange(New DevExpress.DashboardCommon.GridColumnBase() {gridDimensionColumn2, gridDimensionColumn3})
            Me.gridDashboardItem2.ComponentName = "gridDashboardItem2"
            Me.gridDashboardItem2.DataItemRepository.Clear()
            Me.gridDashboardItem2.DataItemRepository.Add(dimension2, "DataItem0")
            Me.gridDashboardItem2.DataItemRepository.Add(dimension3, "DataItem1")
            Me.gridDashboardItem2.DataSource = Me.dashboardExcelDataSource1
            Me.gridDashboardItem2.InteractivityOptions.IgnoreMasterFilters = False
            Me.gridDashboardItem2.Name = "Human Resources Data - Excel Data Source"
            Me.gridDashboardItem2.ShowCaption = True
            ' 
            ' gridDashboardItem3
            ' 
            dimension4.DataMember = "Manager"
            gridDimensionColumn4.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDimensionColumn4.AddDataItem("Dimension", dimension4)
            measure2.DataMember = "Sales"
            measure3.DataMember = "SalesTarget"
            gridDeltaColumn1.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDeltaColumn1.AddDataItem("ActualValue", measure2)
            gridDeltaColumn1.AddDataItem("TargetValue", measure3)
            Me.gridDashboardItem3.Columns.AddRange(New DevExpress.DashboardCommon.GridColumnBase() {gridDimensionColumn4, gridDeltaColumn1})
            Me.gridDashboardItem3.ComponentName = "gridDashboardItem3"
            Me.gridDashboardItem3.DataItemRepository.Clear()
            Me.gridDashboardItem3.DataItemRepository.Add(dimension4, "DataItem0")
            Me.gridDashboardItem3.DataItemRepository.Add(measure2, "DataItem1")
            Me.gridDashboardItem3.DataItemRepository.Add(measure3, "DataItem2")
            Me.gridDashboardItem3.DataMember = "FederatedQuery"
            Me.gridDashboardItem3.DataSource = Me.dashboardFederationDataSource1
            Me.gridDashboardItem3.InteractivityOptions.IgnoreMasterFilters = False
            Me.gridDashboardItem3.Name = "Grid 1"
            Me.gridDashboardItem3.ParentContainer = Me.groupDashboardItem1
            Me.gridDashboardItem3.ShowCaption = False
            ' 
            ' dashboardFederationDataSource1
            ' 
            Me.dashboardFederationDataSource1.ComponentName = "dashboardFederationDataSource1"
            Me.dashboardFederationDataSource1.Name = "Federation Data Source 1"
            selectNode1.[Alias] = "FederatedQuery"
            sourceNode1.[Alias] = "Excel Data Source 1"
            source1.DataMember = ""
            source1.DataSource = Me.dashboardExcelDataSource1
            source1.Name = "Excel Data Source 1"
            sourceNode1.Source = source1
            sourceNode2.[Alias] = "Sales"
            source2.DataMember = ""
            source2.DataSource = Me.dsSales
            source2.Name = "Sales"
            sourceNode2.Source = source2
            selectNode1.Expressions.AddRange(New DevExpress.DataAccess.DataFederation.ISelectExpression() {New DevExpress.DataAccess.DataFederation.SelectColumnExpression(sourceNode1, "Manager"), New DevExpress.DataAccess.DataFederation.SelectColumnExpression(sourceNode2, "Category"), New DevExpress.DataAccess.DataFederation.SelectColumnExpression(sourceNode2, "CurrentDate"), New DevExpress.DataAccess.DataFederation.SelectColumnExpression(sourceNode2, "Sales"), New DevExpress.DataAccess.DataFederation.SelectColumnExpression(sourceNode2, "SalesTarget"), New DevExpress.DataAccess.DataFederation.SelectColumnExpression(sourceNode2, "State")})
            selectNode1.Root = sourceNode1
            joinElement1.Condition = "[Sales.Category] = [Excel Data Source 1.Category]"
            joinElement1.Node = sourceNode2
            selectNode1.SubNodes.AddRange(New DevExpress.DataAccess.DataFederation.JoinElement() {joinElement1})
            Me.dashboardFederationDataSource1.Queries.AddRange(New DevExpress.DataAccess.DataFederation.QueryNode() {selectNode1})
            ' 
            ' groupDashboardItem1
            ' 
            Me.groupDashboardItem1.ComponentName = "groupDashboardItem1"
            Me.groupDashboardItem1.InteractivityOptions.IgnoreMasterFilters = True
            Me.groupDashboardItem1.InteractivityOptions.IsMasterFilter = False
            Me.groupDashboardItem1.Name = "Data Federation"
            Me.groupDashboardItem1.ShowCaption = True
            ' 
            ' chartDashboardItem2
            ' 
            dimension5.DataMember = "Manager"
            Me.chartDashboardItem2.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension5})
            Me.chartDashboardItem2.AxisX.TitleVisible = False
            Me.chartDashboardItem2.ComponentName = "chartDashboardItem2"
            measure4.DataMember = "Sales"
            Me.chartDashboardItem2.DataItemRepository.Clear()
            Me.chartDashboardItem2.DataItemRepository.Add(measure4, "DataItem0")
            Me.chartDashboardItem2.DataItemRepository.Add(dimension5, "DataItem1")
            Me.chartDashboardItem2.DataMember = "FederatedQuery"
            Me.chartDashboardItem2.DataSource = Me.dashboardFederationDataSource1
            Me.chartDashboardItem2.InteractivityOptions.IgnoreMasterFilters = False
            Me.chartDashboardItem2.Name = "Chart 2"
            chartPane1.Name = "Pane 1"
            chartPane1.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.PrimaryAxisY.ShowGridLines = True
            chartPane1.PrimaryAxisY.TitleVisible = True
            chartPane1.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.SecondaryAxisY.ShowGridLines = False
            chartPane1.SecondaryAxisY.TitleVisible = True
            simpleSeries1.AddDataItem("Value", measure4)
            chartPane1.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries1})
            Me.chartDashboardItem2.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane1})
            Me.chartDashboardItem2.ParentContainer = Me.groupDashboardItem1
            Me.chartDashboardItem2.ShowCaption = False
            ' 
            ' DataFederation
            ' 
            Me.DataSources.AddRange(New DevExpress.DashboardCommon.IDashboardDataSource() {Me.dashboardExcelDataSource1, Me.dsSales, Me.dashboardFederationDataSource1})
            Me.Groups.AddRange(New DevExpress.DashboardCommon.DashboardItemGroup() {Me.groupDashboardItem1})
            Me.Items.AddRange(New DevExpress.DashboardCommon.DashboardItem() {Me.gridDashboardItem1, Me.gridDashboardItem3, Me.gridDashboardItem2, Me.chartDashboardItem2})
            dashboardLayoutItem1.DashboardItem = Me.gridDashboardItem1
            dashboardLayoutItem2.DashboardItem = Me.gridDashboardItem2
            dashboardLayoutGroup3.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem1, dashboardLayoutItem2})
            dashboardLayoutGroup3.DashboardItem = Nothing
            dashboardLayoutGroup3.Weight = 0.56419316843345113R
            dashboardLayoutItem3.DashboardItem = Me.gridDashboardItem3
            dashboardLayoutItem4.DashboardItem = Me.chartDashboardItem2
            dashboardLayoutGroup4.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem3, dashboardLayoutItem4})
            dashboardLayoutGroup4.DashboardItem = Me.groupDashboardItem1
            dashboardLayoutGroup4.Weight = 1.4358068315665489R
            dashboardLayoutGroup2.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup3, dashboardLayoutGroup4})
            dashboardLayoutGroup2.DashboardItem = Nothing
            dashboardLayoutGroup2.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutGroup1.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup2})
            dashboardLayoutGroup1.DashboardItem = Nothing
            Me.LayoutRoot = dashboardLayoutGroup1
            Me.Title.Alignment = DevExpress.DashboardCommon.DashboardTitleAlignment.Left
            Me.Title.Text = "Data Federation"
            CType((Me.dashboardExcelDataSource1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dsSales), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.gridDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.gridDashboardItem2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.gridDashboardItem3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dashboardFederationDataSource1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.groupDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartDashboardItem2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me), System.ComponentModel.ISupportInitialize).EndInit()
        End Sub

        Private gridDashboardItem1 As DevExpress.DashboardCommon.GridDashboardItem

        Private dsSales As DevExpress.DashboardCommon.DashboardObjectDataSource

        Private gridDashboardItem3 As DevExpress.DashboardCommon.GridDashboardItem

        Private dashboardFederationDataSource1 As DevExpress.DashboardCommon.DashboardFederationDataSource

        Private dashboardExcelDataSource1 As DevExpress.DashboardCommon.DashboardExcelDataSource

        Private groupDashboardItem1 As DevExpress.DashboardCommon.DashboardItemGroup

        Private gridDashboardItem2 As DevExpress.DashboardCommon.GridDashboardItem

        Private chartDashboardItem2 As DevExpress.DashboardCommon.ChartDashboardItem
#End Region
    End Class
End Namespace
