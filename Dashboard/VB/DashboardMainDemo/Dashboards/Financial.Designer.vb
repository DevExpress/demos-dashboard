Imports DevExpress.DataAccess
Imports DevExpress.DashboardCommon

Namespace DashboardMainDemo.Dashboards

    Partial Class Financial

        Private Sub InitializeComponent()
            Dim fieldInfo1 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo2 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim excelWorksheetSettings1 As DevExpress.DataAccess.Excel.ExcelWorksheetSettings = New DevExpress.DataAccess.Excel.ExcelWorksheetSettings()
            Dim excelSourceOptions1 As DevExpress.DataAccess.Excel.ExcelSourceOptions = New DevExpress.DataAccess.Excel.ExcelSourceOptions(excelWorksheetSettings1)
            Dim measure1 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure2 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim card1 As DevExpress.DashboardCommon.Card = New DevExpress.DashboardCommon.Card()
            Dim cardCompactLayoutTemplate1 As DevExpress.DashboardCommon.CardCompactLayoutTemplate = New DevExpress.DashboardCommon.CardCompactLayoutTemplate()
            Dim dimension1 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension2 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DashboardMainDemo.Dashboards.Financial))
            Dim fieldInfo3 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo4 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo5 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo6 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo7 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo8 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo9 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo10 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim excelWorksheetSettings2 As DevExpress.DataAccess.Excel.ExcelWorksheetSettings = New DevExpress.DataAccess.Excel.ExcelWorksheetSettings()
            Dim excelSourceOptions2 As DevExpress.DataAccess.Excel.ExcelSourceOptions = New DevExpress.DataAccess.Excel.ExcelSourceOptions(excelWorksheetSettings2)
            Dim dimension3 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure3 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure4 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure5 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure6 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartRegressionLine1 As DevExpress.DashboardCommon.ChartRegressionLine = New DevExpress.DashboardCommon.ChartRegressionLine()
            Dim chartPane1 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim openHighLowCloseSeries1 As DevExpress.DashboardCommon.OpenHighLowCloseSeries = New DevExpress.DashboardCommon.OpenHighLowCloseSeries()
            Dim fieldInfo11 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo12 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo13 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo14 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo15 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo16 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo17 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo18 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim excelWorksheetSettings3 As DevExpress.DataAccess.Excel.ExcelWorksheetSettings = New DevExpress.DataAccess.Excel.ExcelWorksheetSettings()
            Dim excelSourceOptions3 As DevExpress.DataAccess.Excel.ExcelSourceOptions = New DevExpress.DataAccess.Excel.ExcelSourceOptions(excelWorksheetSettings3)
            Dim dimension4 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim colorSchemeEntry1 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeEntry2 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim measure7 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure8 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartPane2 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries1 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim simpleSeries2 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim chartPane3 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim fieldInfo19 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo20 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo21 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo22 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo23 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo24 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim excelWorksheetSettings4 As DevExpress.DataAccess.Excel.ExcelWorksheetSettings = New DevExpress.DataAccess.Excel.ExcelWorksheetSettings()
            Dim excelSourceOptions4 As DevExpress.DataAccess.Excel.ExcelSourceOptions = New DevExpress.DataAccess.Excel.ExcelSourceOptions(excelWorksheetSettings4)
            Dim dimension5 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim colorSchemeEntry3 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim dimensionDefinition1 As DevExpress.DashboardCommon.DimensionDefinition = New DevExpress.DashboardCommon.DimensionDefinition("Category")
            Dim colorSchemeDimensionKey1 As DevExpress.DashboardCommon.ColorSchemeDimensionKey = New DevExpress.DashboardCommon.ColorSchemeDimensionKey(dimensionDefinition1, "Loss")
            Dim colorSchemeEntry4 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim dimensionDefinition2 As DevExpress.DashboardCommon.DimensionDefinition = New DevExpress.DashboardCommon.DimensionDefinition("Category")
            Dim colorSchemeDimensionKey2 As DevExpress.DashboardCommon.ColorSchemeDimensionKey = New DevExpress.DashboardCommon.ColorSchemeDimensionKey(dimensionDefinition2, "Profit")
            Dim measure9 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartPane4 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries3 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim dimension6 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim gridDimensionColumn1 As DevExpress.DashboardCommon.GridDimensionColumn = New DevExpress.DashboardCommon.GridDimensionColumn()
            Dim measure10 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim gridMeasureColumn1 As DevExpress.DashboardCommon.GridMeasureColumn = New DevExpress.DashboardCommon.GridMeasureColumn()
            Dim gridItemFormatRule1 As DevExpress.DashboardCommon.GridItemFormatRule = New DevExpress.DashboardCommon.GridItemFormatRule()
            Dim formatConditionRangeSet1 As DevExpress.DashboardCommon.FormatConditionRangeSet = New DevExpress.DashboardCommon.FormatConditionRangeSet()
            Dim rangeInfo1 As DevExpress.DashboardCommon.RangeInfo = New DevExpress.DashboardCommon.RangeInfo()
            Dim iconSettings1 As DevExpress.DashboardCommon.IconSettings = New DevExpress.DashboardCommon.IconSettings()
            Dim rangeInfo2 As DevExpress.DashboardCommon.RangeInfo = New DevExpress.DashboardCommon.RangeInfo()
            Dim iconSettings2 As DevExpress.DashboardCommon.IconSettings = New DevExpress.DashboardCommon.IconSettings()
            Dim gridItemFormatRule2 As DevExpress.DashboardCommon.GridItemFormatRule = New DevExpress.DashboardCommon.GridItemFormatRule()
            Dim formatConditionValue1 As DevExpress.DashboardCommon.FormatConditionValue = New DevExpress.DashboardCommon.FormatConditionValue()
            Dim appearanceSettings1 As DevExpress.DashboardCommon.AppearanceSettings = New DevExpress.DashboardCommon.AppearanceSettings()
            Dim calculatedField1 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim fieldInfo25 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo26 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo27 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo28 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo29 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim fieldInfo30 As DevExpress.DataAccess.Excel.FieldInfo = New DevExpress.DataAccess.Excel.FieldInfo()
            Dim excelWorksheetSettings5 As DevExpress.DataAccess.Excel.ExcelWorksheetSettings = New DevExpress.DataAccess.Excel.ExcelWorksheetSettings()
            Dim excelSourceOptions5 As DevExpress.DataAccess.Excel.ExcelSourceOptions = New DevExpress.DataAccess.Excel.ExcelSourceOptions(excelWorksheetSettings5)
            Dim colorSchemeEntry5 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim dimensionDefinition3 As DevExpress.DashboardCommon.DimensionDefinition = New DevExpress.DashboardCommon.DimensionDefinition("Category")
            Dim colorSchemeDimensionKey3 As DevExpress.DashboardCommon.ColorSchemeDimensionKey = New DevExpress.DashboardCommon.ColorSchemeDimensionKey(dimensionDefinition3, "Profit")
            Dim colorSchemeEntry6 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim dimensionDefinition4 As DevExpress.DashboardCommon.DimensionDefinition = New DevExpress.DashboardCommon.DimensionDefinition("Category")
            Dim colorSchemeDimensionKey4 As DevExpress.DashboardCommon.ColorSchemeDimensionKey = New DevExpress.DashboardCommon.ColorSchemeDimensionKey(dimensionDefinition4, "Loss")
            Dim dashboardLayoutGroup1 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem1 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutGroup2 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup3 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem2 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutGroup4 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem3 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem4 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem5 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardParameter1 As DevExpress.DashboardCommon.DashboardParameter = New DevExpress.DashboardCommon.DashboardParameter()
            Dim dashboardParameter2 As DevExpress.DashboardCommon.DashboardParameter = New DevExpress.DashboardCommon.DashboardParameter()
            Me.dashboardExcelDataSource1 = New DevExpress.DashboardCommon.DashboardExcelDataSource()
            Me.cardPortfolio = New DevExpress.DashboardCommon.CardDashboardItem()
            Me.dashboardExcelDataSource2 = New DevExpress.DashboardCommon.DashboardExcelDataSource()
            Me.chartStocks = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.dashboardExcelDataSource3 = New DevExpress.DashboardCommon.DashboardExcelDataSource()
            Me.chartProfit = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.dashboardExcelDataSource4 = New DevExpress.DashboardCommon.DashboardExcelDataSource()
            Me.chartDashboardItem1 = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.gridCurrentAssets = New DevExpress.DashboardCommon.GridDashboardItem()
            Me.dashboardExcelDataSource5 = New DevExpress.DashboardCommon.DashboardExcelDataSource()
            CType((Me.dashboardExcelDataSource1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.cardPortfolio), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dashboardExcelDataSource2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartStocks), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure6), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dashboardExcelDataSource3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartProfit), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure7), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure8), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dashboardExcelDataSource4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure9), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.gridCurrentAssets), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure10), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dashboardExcelDataSource5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me), System.ComponentModel.ISupportInitialize).BeginInit()
            ' 
            ' dashboardExcelDataSource1
            ' 
            Me.dashboardExcelDataSource1.ComponentName = "dashboardExcelDataSource1"
            Me.dashboardExcelDataSource1.FileName = "|DataDirectory|\Data\Financial.xlsx"
            Me.dashboardExcelDataSource1.Name = "Assets Structure"
            Me.dashboardExcelDataSource1.ResultSchemaSerializable = "PFZpZXc+PEZpZWxkIE5hbWU9IkNhdGVnb3J5IiBUeXBlPSJTdHJpbmciIC8+PEZpZWxkIE5hbWU9IlZhb" & "HVlIiBUeXBlPSJEb3VibGUiIC8+PC9WaWV3Pg=="
            fieldInfo1.Name = "Category"
            fieldInfo1.Type = GetType(String)
            fieldInfo2.Name = "Value"
            fieldInfo2.Type = GetType(Double)
            Me.dashboardExcelDataSource1.Schema.AddRange(New DevExpress.DataAccess.Excel.FieldInfo() {fieldInfo1, fieldInfo2})
            excelWorksheetSettings1.CellRange = Nothing
            excelWorksheetSettings1.WorksheetName = "AssetsStructure"
            excelSourceOptions1.ImportSettings = excelWorksheetSettings1
            Me.dashboardExcelDataSource1.SourceOptions = excelSourceOptions1
            ' 
            ' cardPortfolio
            ' 
            measure1.DataMember = "Close"
            measure1.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Currency
            measure1.SummaryType = DevExpress.DashboardCommon.SummaryType.Average
            measure2.DataMember = "Open"
            measure2.SummaryType = DevExpress.DashboardCommon.SummaryType.Average
            cardCompactLayoutTemplate1.BottomSubValue1.DimensionIndex = 0
            cardCompactLayoutTemplate1.BottomSubValue1.ValueType = DevExpress.DashboardCommon.CardRowDataElementType.AbsoluteVariation
            cardCompactLayoutTemplate1.BottomSubValue1.Visible = True
            cardCompactLayoutTemplate1.BottomSubValue2.DimensionIndex = 0
            cardCompactLayoutTemplate1.BottomSubValue2.ValueType = DevExpress.DashboardCommon.CardRowDataElementType.PercentVariation
            cardCompactLayoutTemplate1.BottomSubValue2.Visible = True
            cardCompactLayoutTemplate1.BottomValue.DimensionIndex = 0
            cardCompactLayoutTemplate1.BottomValue.ValueType = DevExpress.DashboardCommon.CardRowDataElementType.ActualValue
            cardCompactLayoutTemplate1.BottomValue.Visible = True
            cardCompactLayoutTemplate1.DeltaIndicator.Visible = True
            cardCompactLayoutTemplate1.MainValue.DimensionIndex = 0
            cardCompactLayoutTemplate1.MainValue.ValueType = DevExpress.DashboardCommon.CardRowDataElementType.Title
            cardCompactLayoutTemplate1.MainValue.Visible = True
            cardCompactLayoutTemplate1.MaxWidth = 270
            cardCompactLayoutTemplate1.MinWidth = 125
            cardCompactLayoutTemplate1.Sparkline.Visible = True
            cardCompactLayoutTemplate1.SubValue.DimensionIndex = 0
            cardCompactLayoutTemplate1.SubValue.ValueType = DevExpress.DashboardCommon.CardRowDataElementType.Subtitle
            cardCompactLayoutTemplate1.SubValue.Visible = True
            card1.LayoutTemplate = cardCompactLayoutTemplate1
            card1.AddDataItem("ActualValue", measure1)
            card1.AddDataItem("TargetValue", measure2)
            Me.cardPortfolio.Cards.AddRange(New DevExpress.DashboardCommon.Card() {card1})
            Me.cardPortfolio.ComponentName = "cardPortfolio"
            Me.cardPortfolio.ContentLineCount = 2
            dimension1.DataMember = "Ticker"
            dimension2.DataMember = "Description"
            Me.cardPortfolio.DataItemRepository.Clear()
            Me.cardPortfolio.DataItemRepository.Add(measure2, "DataItem2")
            Me.cardPortfolio.DataItemRepository.Add(dimension1, "DataItem3")
            Me.cardPortfolio.DataItemRepository.Add(measure1, "DataItem1")
            Me.cardPortfolio.DataItemRepository.Add(dimension2, "DataItem0")
            Me.cardPortfolio.DataSource = Me.dashboardExcelDataSource2
            Me.cardPortfolio.InteractivityOptions.IgnoreMasterFilters = False
            Me.cardPortfolio.InteractivityOptions.MasterFilterMode = DevExpress.DashboardCommon.DashboardItemMasterFilterMode.[Single]
            Me.cardPortfolio.IsMasterFilterCrossDataSource = True
            Me.cardPortfolio.Name = "Portfolio"
            Me.cardPortfolio.SeriesDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension2, dimension1})
            Me.cardPortfolio.ShowCaption = False
            ' 
            ' dashboardExcelDataSource2
            ' 
            Me.dashboardExcelDataSource2.ComponentName = "dashboardExcelDataSource2"
            Me.dashboardExcelDataSource2.FileName = "|DataDirectory|\Data\Financial.xlsx"
            Me.dashboardExcelDataSource2.Name = "Current Stocks"
            Me.dashboardExcelDataSource2.ResultSchemaSerializable = resources.GetString("dashboardExcelDataSource2.ResultSchemaSerializable")
            fieldInfo3.Name = "Date"
            fieldInfo3.Type = GetType(System.DateTime)
            fieldInfo4.Name = "Open"
            fieldInfo4.Type = GetType(Double)
            fieldInfo5.Name = "High"
            fieldInfo5.Type = GetType(Double)
            fieldInfo6.Name = "Low"
            fieldInfo6.Type = GetType(Double)
            fieldInfo7.Name = "Close"
            fieldInfo7.Type = GetType(Double)
            fieldInfo8.Name = "Ticker"
            fieldInfo8.Type = GetType(String)
            fieldInfo9.Name = "Category"
            fieldInfo9.Type = GetType(String)
            fieldInfo10.Name = "Description"
            fieldInfo10.Type = GetType(String)
            Me.dashboardExcelDataSource2.Schema.AddRange(New DevExpress.DataAccess.Excel.FieldInfo() {fieldInfo3, fieldInfo4, fieldInfo5, fieldInfo6, fieldInfo7, fieldInfo8, fieldInfo9, fieldInfo10})
            excelWorksheetSettings2.CellRange = Nothing
            excelWorksheetSettings2.WorksheetName = "Current_Stocks"
            excelSourceOptions2.ImportSettings = excelWorksheetSettings2
            Me.dashboardExcelDataSource2.SourceOptions = excelSourceOptions2
            ' 
            ' chartStocks
            ' 
            dimension3.DataMember = "Date"
            dimension3.DateTimeFormat.DateFormat = DevExpress.DashboardCommon.DateFormat.[Long]
            dimension3.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear
            Me.chartStocks.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension3})
            Me.chartStocks.AxisX.DateTimeFormat.DateFormat = DevExpress.DashboardCommon.DateFormat.[Short]
            Me.chartStocks.AxisX.EnableZooming = True
            Me.chartStocks.AxisX.Title = "Date"
            Me.chartStocks.AxisX.TitleVisible = False
            Me.chartStocks.ComponentName = "chartStocks"
            measure3.DataMember = "Open"
            measure4.DataMember = "High"
            measure5.DataMember = "Low"
            measure6.DataMember = "Close"
            Me.chartStocks.DataItemRepository.Clear()
            Me.chartStocks.DataItemRepository.Add(measure3, "DataItem0")
            Me.chartStocks.DataItemRepository.Add(measure4, "DataItem1")
            Me.chartStocks.DataItemRepository.Add(measure5, "DataItem2")
            Me.chartStocks.DataItemRepository.Add(measure6, "DataItem3")
            Me.chartStocks.DataItemRepository.Add(dimension3, "DataItem6")
            Me.chartStocks.DataSource = Me.dashboardExcelDataSource3
            chartRegressionLine1.Color = System.Drawing.Color.FromArgb((CInt(((CByte((83)))))), (CInt(((CByte((110)))))), (CInt(((CByte((190)))))))
            chartRegressionLine1.LegendText = "Price Regression_Open"
            chartRegressionLine1.Name = "RegressionLine1"
            chartRegressionLine1.Thickness = 2
            chartRegressionLine1.Value = "DataItem0"
            chartRegressionLine1.ValueLevel = DevExpress.XtraCharts.ValueLevel.Open
            Me.chartStocks.Indicators.AddRange(New DevExpress.DashboardCommon.ChartIndicatorBase() {chartRegressionLine1})
            Me.chartStocks.InteractivityOptions.IgnoreMasterFilters = False
            Me.chartStocks.Legend.Visible = False
            Me.chartStocks.Name = "Stocks"
            chartPane1.Name = "Pane 1"
            chartPane1.PrimaryAxisY.AlwaysShowZeroLevel = False
            chartPane1.PrimaryAxisY.ShowGridLines = True
            chartPane1.PrimaryAxisY.Title = "Values"
            chartPane1.PrimaryAxisY.TitleVisible = True
            chartPane1.PrimaryAxisY.Visible = False
            chartPane1.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.SecondaryAxisY.ShowGridLines = False
            chartPane1.SecondaryAxisY.TitleVisible = True
            openHighLowCloseSeries1.Name = "Price"
            openHighLowCloseSeries1.SeriesType = DevExpress.DashboardCommon.OpenHighLowCloseSeriesType.Stock
            openHighLowCloseSeries1.AddDataItem("Open", measure3)
            openHighLowCloseSeries1.AddDataItem("High", measure4)
            openHighLowCloseSeries1.AddDataItem("Low", measure5)
            openHighLowCloseSeries1.AddDataItem("Close", measure6)
            chartPane1.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {openHighLowCloseSeries1})
            Me.chartStocks.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane1})
            Me.chartStocks.ShowCaption = True
            ' 
            ' dashboardExcelDataSource3
            ' 
            Me.dashboardExcelDataSource3.ComponentName = "dashboardExcelDataSource3"
            Me.dashboardExcelDataSource3.FileName = "|DataDirectory|\Data\Financial.xlsx"
            Me.dashboardExcelDataSource3.Filter = "[Date] Between(?startTime, ?endTime)"
            Me.dashboardExcelDataSource3.Name = "Daily Data"
            Me.dashboardExcelDataSource3.ResultSchemaSerializable = resources.GetString("dashboardExcelDataSource3.ResultSchemaSerializable")
            fieldInfo11.Name = "id"
            fieldInfo11.Selected = False
            fieldInfo11.Type = GetType(Double)
            fieldInfo12.Name = "Date"
            fieldInfo12.Type = GetType(System.DateTime)
            fieldInfo13.Name = "Open"
            fieldInfo13.Type = GetType(Double)
            fieldInfo14.Name = "High"
            fieldInfo14.Type = GetType(Double)
            fieldInfo15.Name = "Low"
            fieldInfo15.Type = GetType(Double)
            fieldInfo16.Name = "Close"
            fieldInfo16.Type = GetType(Double)
            fieldInfo17.Name = "Volume"
            fieldInfo17.Type = GetType(Double)
            fieldInfo18.Name = "Ticker"
            fieldInfo18.Type = GetType(String)
            Me.dashboardExcelDataSource3.Schema.AddRange(New DevExpress.DataAccess.Excel.FieldInfo() {fieldInfo11, fieldInfo12, fieldInfo13, fieldInfo14, fieldInfo15, fieldInfo16, fieldInfo17, fieldInfo18})
            excelWorksheetSettings3.CellRange = Nothing
            excelWorksheetSettings3.WorksheetName = "DailyData"
            excelSourceOptions3.ImportSettings = excelWorksheetSettings3
            Me.dashboardExcelDataSource3.SourceOptions = excelSourceOptions3
            ' 
            ' chartProfit
            ' 
            dimension4.DataMember = "Date"
            dimension4.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear
            Me.chartProfit.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension4})
            Me.chartProfit.AxisX.Title = "Date (Day-Month-Year)"
            Me.chartProfit.AxisX.TitleVisible = False
            Me.chartProfit.AxisX.Visible = False
            colorSchemeEntry1.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(2)
            colorSchemeEntry1.DataMember = "Profits"
            colorSchemeEntry1.MeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey(New DevExpress.DashboardCommon.MeasureDefinition() {New DevExpress.DashboardCommon.MeasureDefinition("FixedProfit")})
            colorSchemeEntry2.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(3)
            colorSchemeEntry2.DataMember = "Profits"
            colorSchemeEntry2.MeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey(New DevExpress.DashboardCommon.MeasureDefinition() {New DevExpress.DashboardCommon.MeasureDefinition("PotentialProfit")})
            Me.chartProfit.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry1, colorSchemeEntry2})
            Me.chartProfit.ComponentName = "chartProfit"
            measure7.DataMember = "FixedProfit"
            measure7.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Currency
            measure8.DataMember = "PotentialProfit"
            measure8.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Currency
            Me.chartProfit.DataItemRepository.Clear()
            Me.chartProfit.DataItemRepository.Add(measure7, "DataItem0")
            Me.chartProfit.DataItemRepository.Add(dimension4, "DataItem2")
            Me.chartProfit.DataItemRepository.Add(measure8, "DataItem1")
            Me.chartProfit.DataSource = Me.dashboardExcelDataSource4
            Me.chartProfit.InteractivityOptions.IgnoreMasterFilters = False
            Me.chartProfit.IsMasterFilterCrossDataSource = True
            Me.chartProfit.Legend.Visible = False
            Me.chartProfit.Name = "Realized Profit vs Book Profit"
            chartPane2.Name = "Pane 3"
            chartPane2.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.PrimaryAxisY.ShowGridLines = True
            chartPane2.PrimaryAxisY.Title = "ProfitLoss (Sum)"
            chartPane2.PrimaryAxisY.TitleVisible = False
            chartPane2.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.SecondaryAxisY.ShowGridLines = False
            chartPane2.SecondaryAxisY.TitleVisible = True
            simpleSeries1.Name = "Realized Profit"
            simpleSeries1.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.StepLine
            simpleSeries1.AddDataItem("Value", measure7)
            simpleSeries2.Name = "Book Profit"
            simpleSeries2.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.StepArea
            simpleSeries2.AddDataItem("Value", measure8)
            chartPane2.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries1, simpleSeries2})
            chartPane3.Name = "Pane 1"
            chartPane3.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane3.PrimaryAxisY.ShowGridLines = True
            chartPane3.PrimaryAxisY.TitleVisible = True
            chartPane3.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane3.SecondaryAxisY.ShowGridLines = False
            chartPane3.SecondaryAxisY.TitleVisible = True
            Me.chartProfit.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane2, chartPane3})
            Me.chartProfit.ShowCaption = True
            ' 
            ' dashboardExcelDataSource4
            ' 
            Me.dashboardExcelDataSource4.ComponentName = "dashboardExcelDataSource4"
            Me.dashboardExcelDataSource4.FileName = "|DataDirectory|\Data\Financial.xlsx"
            Me.dashboardExcelDataSource4.Name = "Trade Data"
            Me.dashboardExcelDataSource4.ResultSchemaSerializable = resources.GetString("dashboardExcelDataSource4.ResultSchemaSerializable")
            fieldInfo19.Name = "id"
            fieldInfo19.Selected = False
            fieldInfo19.Type = GetType(Double)
            fieldInfo20.Name = "Date"
            fieldInfo20.Type = GetType(System.DateTime)
            fieldInfo21.Name = "Ticker"
            fieldInfo21.Type = GetType(String)
            fieldInfo22.Name = "Volume"
            fieldInfo22.Type = GetType(Double)
            fieldInfo23.Name = "FixedProfit"
            fieldInfo23.Type = GetType(Double)
            fieldInfo24.Name = "PotentialProfit"
            fieldInfo24.Type = GetType(Double)
            Me.dashboardExcelDataSource4.Schema.AddRange(New DevExpress.DataAccess.Excel.FieldInfo() {fieldInfo19, fieldInfo20, fieldInfo21, fieldInfo22, fieldInfo23, fieldInfo24})
            excelWorksheetSettings4.CellRange = Nothing
            excelWorksheetSettings4.WorksheetName = "TradeData"
            excelSourceOptions4.ImportSettings = excelWorksheetSettings4
            Me.dashboardExcelDataSource4.SourceOptions = excelSourceOptions4
            ' 
            ' chartDashboardItem1
            ' 
            dimension5.ColoringMode = DevExpress.DashboardCommon.ColoringMode.Hue
            dimension5.DataMember = "Category"
            dimension5.SortOrder = DevExpress.DashboardCommon.DimensionSortOrder.Descending
            Me.chartDashboardItem1.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension5})
            Me.chartDashboardItem1.AxisX.TitleVisible = False
            Me.chartDashboardItem1.ColoringOptions.MeasuresColoringMode = DevExpress.DashboardCommon.ColoringMode.None
            colorSchemeEntry3.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(1)
            colorSchemeEntry3.DataMember = "Assets Structure"
            colorSchemeEntry3.DimensionKeys.AddRange(New DevExpress.DashboardCommon.ColorSchemeDimensionKey() {colorSchemeDimensionKey1})
            colorSchemeEntry4.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(0)
            colorSchemeEntry4.DataMember = "Assets Structure"
            colorSchemeEntry4.DimensionKeys.AddRange(New DevExpress.DashboardCommon.ColorSchemeDimensionKey() {colorSchemeDimensionKey2})
            Me.chartDashboardItem1.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry3, colorSchemeEntry4})
            Me.chartDashboardItem1.ComponentName = "chartDashboardItem1"
            measure9.DataMember = "Value"
            measure9.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Currency
            Me.chartDashboardItem1.DataItemRepository.Clear()
            Me.chartDashboardItem1.DataItemRepository.Add(dimension5, "DataItem0")
            Me.chartDashboardItem1.DataItemRepository.Add(measure9, "DataItem1")
            Me.chartDashboardItem1.DataSource = Me.dashboardExcelDataSource1
            Me.chartDashboardItem1.InteractivityOptions.IgnoreMasterFilters = True
            Me.chartDashboardItem1.InteractivityOptions.MasterFilterMode = DevExpress.DashboardCommon.DashboardItemMasterFilterMode.Multiple
            Me.chartDashboardItem1.IsMasterFilterCrossDataSource = True
            Me.chartDashboardItem1.Legend.Visible = False
            Me.chartDashboardItem1.Name = "Profit & Loss"
            chartPane4.Name = "Pane 1"
            chartPane4.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane4.PrimaryAxisY.ShowGridLines = False
            chartPane4.PrimaryAxisY.TitleVisible = True
            chartPane4.PrimaryAxisY.Visible = False
            chartPane4.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane4.SecondaryAxisY.ShowGridLines = False
            chartPane4.SecondaryAxisY.TitleVisible = True
            simpleSeries3.PointLabelOptions.ContentType = DevExpress.DashboardCommon.PointLabelContentTypeEx.Value
            simpleSeries3.PointLabelOptions.OverlappingMode = DevExpress.DashboardCommon.PointLabelOverlappingMode.None
            simpleSeries3.PointLabelOptions.Position = DevExpress.DashboardCommon.PointLabelPosition.Inside
            simpleSeries3.AddDataItem("Value", measure9)
            chartPane4.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries3})
            Me.chartDashboardItem1.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane4})
            Me.chartDashboardItem1.ShowCaption = True
            ' 
            ' gridCurrentAssets
            ' 
            dimension6.DataMember = "Ticker"
            gridDimensionColumn1.Weight = 94.76047904191617R
            gridDimensionColumn1.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDimensionColumn1.AddDataItem("Dimension", dimension6)
            measure10.DataMember = "Profit"
            measure10.Name = "Profit"
            measure10.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Currency
            gridMeasureColumn1.Weight = 55.23952095808383R
            gridMeasureColumn1.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.FitToContent
            gridMeasureColumn1.AddDataItem("Measure", measure10)
            Me.gridCurrentAssets.Columns.AddRange(New DevExpress.DashboardCommon.GridColumnBase() {gridDimensionColumn1, gridMeasureColumn1})
            Me.gridCurrentAssets.ComponentName = "gridCurrentAssets"
            Me.gridCurrentAssets.DataItemRepository.Clear()
            Me.gridCurrentAssets.DataItemRepository.Add(dimension6, "DataItem1")
            Me.gridCurrentAssets.DataItemRepository.Add(measure10, "DataItem3")
            Me.gridCurrentAssets.DataSource = Me.dashboardExcelDataSource5
            iconSettings1.IconType = DevExpress.DashboardCommon.FormatConditionIconType.DirectionalRedTriangleDown
            rangeInfo1.StyleSettings = iconSettings1
            rangeInfo1.Value = Double.NegativeInfinity
            iconSettings2.IconType = DevExpress.DashboardCommon.FormatConditionIconType.DirectionalGreenTriangleUp
            rangeInfo2.StyleSettings = iconSettings2
            rangeInfo2.Value = New Decimal(New Integer() {0, 0, 0, 0})
            formatConditionRangeSet1.RangeSet.AddRange(New DevExpress.DashboardCommon.RangeInfo() {rangeInfo1, rangeInfo2})
            formatConditionRangeSet1.ValueType = DevExpress.DashboardCommon.DashboardFormatConditionValueType.Number
            gridItemFormatRule1.Condition = formatConditionRangeSet1
            gridItemFormatRule1.DataItem = measure10
            gridItemFormatRule1.Name = "FormatRule 1"
            gridItemFormatRule2.ApplyToRow = True
            formatConditionValue1.Condition = DevExpress.DashboardCommon.DashboardFormatCondition.Less
            appearanceSettings1.AppearanceType = DevExpress.DashboardCommon.FormatConditionAppearanceType.FontRed
            formatConditionValue1.StyleSettings = appearanceSettings1
            formatConditionValue1.Value1 = New Decimal(New Integer() {0, 0, 0, 0})
            gridItemFormatRule2.Condition = formatConditionValue1
            gridItemFormatRule2.DataItem = measure10
            gridItemFormatRule2.Name = "FormatRule 2"
            Me.gridCurrentAssets.FormatRules.AddRange(New DevExpress.DashboardCommon.GridItemFormatRule() {gridItemFormatRule1, gridItemFormatRule2})
            Me.gridCurrentAssets.GridOptions.ColumnWidthMode = DevExpress.DashboardCommon.GridColumnWidthMode.Manual
            Me.gridCurrentAssets.GridOptions.EnableBandedRows = True
            Me.gridCurrentAssets.GridOptions.ShowColumnHeaders = False
            Me.gridCurrentAssets.GridOptions.ShowHorizontalLines = False
            Me.gridCurrentAssets.GridOptions.ShowVerticalLines = False
            Me.gridCurrentAssets.InteractivityOptions.IgnoreMasterFilters = True
            Me.gridCurrentAssets.Name = "Current Assets"
            Me.gridCurrentAssets.ShowCaption = True
            ' 
            ' dashboardExcelDataSource5
            ' 
            calculatedField1.Expression = "ToDouble([SellValue] - [BuyValue])"
            calculatedField1.Name = "Profit"
            Me.dashboardExcelDataSource5.CalculatedFields.AddRange(New DevExpress.DashboardCommon.CalculatedField() {calculatedField1})
            Me.dashboardExcelDataSource5.ComponentName = "dashboardExcelDataSource5"
            Me.dashboardExcelDataSource5.FileName = "|DataDirectory|\Data\Financial.xlsx"
            Me.dashboardExcelDataSource5.Name = "Current Assets"
            Me.dashboardExcelDataSource5.ResultSchemaSerializable = resources.GetString("dashboardExcelDataSource5.ResultSchemaSerializable")
            fieldInfo25.Name = "Date"
            fieldInfo25.Type = GetType(System.DateTime)
            fieldInfo26.Name = "Ticker"
            fieldInfo26.Type = GetType(String)
            fieldInfo27.Name = "Volume"
            fieldInfo27.Type = GetType(Double)
            fieldInfo28.Name = "BuyValue"
            fieldInfo28.Type = GetType(Double)
            fieldInfo29.Name = "SellValue"
            fieldInfo29.Type = GetType(Double)
            fieldInfo30.Name = "PotentialProfit"
            fieldInfo30.Type = GetType(Double)
            Me.dashboardExcelDataSource5.Schema.AddRange(New DevExpress.DataAccess.Excel.FieldInfo() {fieldInfo25, fieldInfo26, fieldInfo27, fieldInfo28, fieldInfo29, fieldInfo30})
            excelWorksheetSettings5.CellRange = Nothing
            excelWorksheetSettings5.WorksheetName = "Current_Assets"
            excelSourceOptions5.ImportSettings = excelWorksheetSettings5
            Me.dashboardExcelDataSource5.SourceOptions = excelSourceOptions5
            ' 
            ' Financial
            ' 
            colorSchemeEntry5.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-5273005))
            colorSchemeEntry5.DataSource = Me.dashboardExcelDataSource1
            colorSchemeEntry5.DimensionKeys.AddRange(New DevExpress.DashboardCommon.ColorSchemeDimensionKey() {colorSchemeDimensionKey3})
            colorSchemeEntry6.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-4567727))
            colorSchemeEntry6.DataSource = Me.dashboardExcelDataSource1
            colorSchemeEntry6.DimensionKeys.AddRange(New DevExpress.DashboardCommon.ColorSchemeDimensionKey() {colorSchemeDimensionKey4})
            Me.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry5, colorSchemeEntry6})
            Me.CurrencyCultureName = "en-US"
            Me.DataSources.AddRange(New DevExpress.DashboardCommon.IDashboardDataSource() {Me.dashboardExcelDataSource1, Me.dashboardExcelDataSource2, Me.dashboardExcelDataSource3, Me.dashboardExcelDataSource4, Me.dashboardExcelDataSource5})
            Me.Items.AddRange(New DevExpress.DashboardCommon.DashboardItem() {Me.cardPortfolio, Me.chartProfit, Me.gridCurrentAssets, Me.chartStocks, Me.chartDashboardItem1})
            dashboardLayoutItem1.DashboardItem = Me.cardPortfolio
            dashboardLayoutItem1.Weight = 28.396946564885496R
            dashboardLayoutItem2.DashboardItem = Me.chartStocks
            dashboardLayoutItem2.Weight = 51.812366737739872R
            dashboardLayoutItem3.DashboardItem = Me.chartProfit
            dashboardLayoutItem3.Weight = 84.757505773672051R
            dashboardLayoutItem4.DashboardItem = Me.chartDashboardItem1
            dashboardLayoutItem4.Weight = 15.242494226327944R
            dashboardLayoutGroup4.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem3, dashboardLayoutItem4})
            dashboardLayoutGroup4.DashboardItem = Nothing
            dashboardLayoutGroup4.Weight = 48.187633262260128R
            dashboardLayoutGroup3.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem2, dashboardLayoutGroup4})
            dashboardLayoutGroup3.DashboardItem = Nothing
            dashboardLayoutGroup3.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutGroup3.Weight = 60R
            dashboardLayoutItem5.DashboardItem = Me.gridCurrentAssets
            dashboardLayoutItem5.Weight = 10R
            dashboardLayoutGroup2.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup3, dashboardLayoutItem5})
            dashboardLayoutGroup2.DashboardItem = Nothing
            dashboardLayoutGroup2.Weight = 71.6030534351145R
            dashboardLayoutGroup1.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem1, dashboardLayoutGroup2})
            dashboardLayoutGroup1.DashboardItem = Nothing
            dashboardLayoutGroup1.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutGroup1.Weight = 100R
            Me.LayoutRoot = dashboardLayoutGroup1
            dashboardParameter1.Description = "From date"
            dashboardParameter1.Name = "startTime"
            dashboardParameter1.Type = GetType(System.DateTime)
            dashboardParameter1.Value = New System.DateTime(2019, 1, 1, 0, 0, 0, 0)
            dashboardParameter2.Description = "To date"
            dashboardParameter2.Name = "endTime"
            dashboardParameter2.Type = GetType(System.DateTime)
            dashboardParameter2.Value = New System.DateTime(2020, 1, 1, 0, 0, 0, 0)
            Me.Parameters.AddRange(New DevExpress.DashboardCommon.DashboardParameter() {dashboardParameter1, dashboardParameter2})
            Me.Title.Alignment = DevExpress.DashboardCommon.DashboardTitleAlignment.Left
            Me.Title.Text = "Financial Dashboard"
            CType((Me.dashboardExcelDataSource1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.cardPortfolio), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dashboardExcelDataSource2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure6), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartStocks), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dashboardExcelDataSource3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure7), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure8), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartProfit), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dashboardExcelDataSource4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure9), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure10), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.gridCurrentAssets), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dashboardExcelDataSource5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me), System.ComponentModel.ISupportInitialize).EndInit()
        End Sub

        Private cardPortfolio As DevExpress.DashboardCommon.CardDashboardItem

        Private dashboardExcelDataSource2 As DevExpress.DashboardCommon.DashboardExcelDataSource

        Private chartProfit As DevExpress.DashboardCommon.ChartDashboardItem

        Private dashboardExcelDataSource4 As DevExpress.DashboardCommon.DashboardExcelDataSource

        Private gridCurrentAssets As DevExpress.DashboardCommon.GridDashboardItem

        Private dashboardExcelDataSource5 As DevExpress.DashboardCommon.DashboardExcelDataSource

        Private chartStocks As DevExpress.DashboardCommon.ChartDashboardItem

        Private dashboardExcelDataSource3 As DevExpress.DashboardCommon.DashboardExcelDataSource

        Private chartDashboardItem1 As DevExpress.DashboardCommon.ChartDashboardItem

        Private dashboardExcelDataSource1 As DevExpress.DashboardCommon.DashboardExcelDataSource
    End Class
End Namespace
