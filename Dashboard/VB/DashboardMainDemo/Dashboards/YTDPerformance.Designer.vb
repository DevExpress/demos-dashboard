Namespace DashboardMainDemo.Dashboards

    Partial Class YTDPerformance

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
            Dim dimension1 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure1 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim gridDimensionColumn1 As DevExpress.DashboardCommon.GridDimensionColumn = New DevExpress.DashboardCommon.GridDimensionColumn()
            Dim measure2 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure3 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim gridDeltaColumn1 As DevExpress.DashboardCommon.GridDeltaColumn = New DevExpress.DashboardCommon.GridDeltaColumn()
            Dim dimension2 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension3 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim colorSchemeEntry1 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey1 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim runningTotalCalculation1 As DevExpress.DashboardCommon.RunningTotalCalculation = New DevExpress.DashboardCommon.RunningTotalCalculation()
            Dim chartWindowDefinition1 As DevExpress.DashboardCommon.ChartWindowDefinition = New DevExpress.DashboardCommon.ChartWindowDefinition()
            Dim measureDefinition1 As DevExpress.DashboardCommon.MeasureDefinition = New DevExpress.DashboardCommon.MeasureDefinition("Sales", DevExpress.DashboardCommon.SummaryType.Sum, "IsYearToDate(AddYears([DataItem2], 1))", runningTotalCalculation1, chartWindowDefinition1, Nothing)
            Dim colorSchemeEntry2 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey2 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim runningTotalCalculation2 As DevExpress.DashboardCommon.RunningTotalCalculation = New DevExpress.DashboardCommon.RunningTotalCalculation()
            Dim chartWindowDefinition2 As DevExpress.DashboardCommon.ChartWindowDefinition = New DevExpress.DashboardCommon.ChartWindowDefinition()
            Dim measureDefinition2 As DevExpress.DashboardCommon.MeasureDefinition = New DevExpress.DashboardCommon.MeasureDefinition("Sales", DevExpress.DashboardCommon.SummaryType.Sum, "IsYearToDate([DataItem2])", runningTotalCalculation2, chartWindowDefinition2, Nothing)
            Dim colorSchemeEntry3 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey3 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim colorSchemeEntry4 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey4 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim colorSchemeEntry5 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey5 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim colorSchemeEntry6 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey6 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim dimension4 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure4 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure5 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure6 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim runningTotalCalculation3 As DevExpress.DashboardCommon.RunningTotalCalculation = New DevExpress.DashboardCommon.RunningTotalCalculation()
            Dim chartWindowDefinition3 As DevExpress.DashboardCommon.ChartWindowDefinition = New DevExpress.DashboardCommon.ChartWindowDefinition()
            Dim measure7 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim runningTotalCalculation4 As DevExpress.DashboardCommon.RunningTotalCalculation = New DevExpress.DashboardCommon.RunningTotalCalculation()
            Dim chartWindowDefinition4 As DevExpress.DashboardCommon.ChartWindowDefinition = New DevExpress.DashboardCommon.ChartWindowDefinition()
            Dim chartItemFormatRule1 As DevExpress.DashboardCommon.ChartItemFormatRule = New DevExpress.DashboardCommon.ChartItemFormatRule()
            Dim simpleSeries1 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim formatConditionExpression1 As DevExpress.DashboardCommon.FormatConditionExpression = New DevExpress.DashboardCommon.FormatConditionExpression()
            Dim colorStyleSettings1 As DevExpress.DashboardCommon.ColorStyleSettings = New DevExpress.DashboardCommon.ColorStyleSettings()
            Dim chartItemFormatRule2 As DevExpress.DashboardCommon.ChartItemFormatRule = New DevExpress.DashboardCommon.ChartItemFormatRule()
            Dim formatConditionExpression2 As DevExpress.DashboardCommon.FormatConditionExpression = New DevExpress.DashboardCommon.FormatConditionExpression()
            Dim colorStyleSettings2 As DevExpress.DashboardCommon.ColorStyleSettings = New DevExpress.DashboardCommon.ColorStyleSettings()
            Dim chartPane1 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries2 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim simpleSeries3 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim chartPane2 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries4 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim dimension5 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim colorSchemeEntry7 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey7 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim dimension6 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure8 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure9 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim dimension7 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim chartPane3 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries5 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim simpleSeries6 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim calculatedField1 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim calculatedField2 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim calculatedField3 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim calculatedField4 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim calculatedField5 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim calculatedField6 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DashboardMainDemo.Dashboards.YTDPerformance))
            Dim dashboardLayoutGroup1 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem1 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutTabContainer1 As DevExpress.DashboardCommon.DashboardLayoutTabContainer = New DevExpress.DashboardCommon.DashboardLayoutTabContainer()
            Dim dashboardLayoutTabPage1 As DevExpress.DashboardCommon.DashboardLayoutTabPage = New DevExpress.DashboardCommon.DashboardLayoutTabPage()
            Dim dashboardLayoutItem2 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutTabPage2 As DevExpress.DashboardCommon.DashboardLayoutTabPage = New DevExpress.DashboardCommon.DashboardLayoutTabPage()
            Dim dashboardLayoutItem3 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Me.gridDashboardItem1 = New DevExpress.DashboardCommon.GridDashboardItem()
            Me.chartDashboardItem1 = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.tabContainerDashboardItem1 = New DevExpress.DashboardCommon.TabContainerDashboardItem()
            Me.chartDashboardItem2 = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.dashboardTabPage1 = New DevExpress.DashboardCommon.DashboardTabPage()
            Me.dashboardTabPage3 = New DevExpress.DashboardCommon.DashboardTabPage()
            Me.dsSales = New DevExpress.DashboardCommon.DashboardObjectDataSource()
            CType((Me.gridDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure6), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure7), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.tabContainerDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartDashboardItem2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure8), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure9), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension7), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dashboardTabPage1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dashboardTabPage3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dsSales), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me), System.ComponentModel.ISupportInitialize).BeginInit()
            ' 
            ' gridDashboardItem1
            ' 
            dimension1.DataMember = "State"
            measure1.DataMember = "YTD Difference"
            dimension1.SortByMeasure = measure1
            gridDimensionColumn1.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDimensionColumn1.AddDataItem("Dimension", dimension1)
            measure2.DataMember = "Sales"
            measure2.FilterString = "IsYearToDate([DataItem1])"
            measure2.Name = "YTD Sales"
            measure3.DataMember = "Sales"
            measure3.FilterString = "IsYearToDate(AddYears([DataItem1], 1))"
            measure3.Name = "Prev YTD Sales"
            gridDeltaColumn1.Name = "YTD Sales (Current vs Previous Year)"
            gridDeltaColumn1.WidthType = DevExpress.DashboardCommon.GridColumnFixedWidthType.Weight
            gridDeltaColumn1.AddDataItem("ActualValue", measure2)
            gridDeltaColumn1.AddDataItem("TargetValue", measure3)
            Me.gridDashboardItem1.Columns.AddRange(New DevExpress.DashboardCommon.GridColumnBase() {gridDimensionColumn1, gridDeltaColumn1})
            Me.gridDashboardItem1.ComponentName = "gridDashboardItem1"
            dimension2.DataMember = "CurrentDate"
            dimension2.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.None
            Me.gridDashboardItem1.DataItemRepository.Clear()
            Me.gridDashboardItem1.DataItemRepository.Add(dimension2, "DataItem1")
            Me.gridDashboardItem1.DataItemRepository.Add(measure2, "DataItem2")
            Me.gridDashboardItem1.DataItemRepository.Add(measure3, "DataItem3")
            Me.gridDashboardItem1.DataItemRepository.Add(dimension1, "DataItem0")
            Me.gridDashboardItem1.DataItemRepository.Add(measure1, "DataItem4")
            Me.gridDashboardItem1.DataSource = Me.dsSales
            Me.gridDashboardItem1.HiddenDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension2})
            Me.gridDashboardItem1.HiddenMeasures.AddRange(New DevExpress.DashboardCommon.Measure() {measure1})
            Me.gridDashboardItem1.InteractivityOptions.IgnoreMasterFilters = False
            Me.gridDashboardItem1.InteractivityOptions.MasterFilterMode = DevExpress.DashboardCommon.DashboardItemMasterFilterMode.[Single]
            Me.gridDashboardItem1.Name = "States"
            Me.gridDashboardItem1.ShowCaption = False
            ' 
            ' chartDashboardItem1
            ' 
            dimension3.DataMember = "YearCorrected"
            dimension3.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.MonthYear
            Me.chartDashboardItem1.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension3})
            Me.chartDashboardItem1.AxisX.TitleVisible = False
            Me.chartDashboardItem1.ColoringOptions.MeasuresColoringMode = DevExpress.DashboardCommon.ColoringMode.Hue
            Me.chartDashboardItem1.ColoringOptions.UseGlobalColors = False
            colorSchemeEntry1.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-4662301))
            colorSchemeEntry1.DataSource = Me.dsSales
            measureDefinition1.AddDimensionDefinition("DataItem2", New DevExpress.DashboardCommon.DimensionDefinition("CurrentDate", DevExpress.DashboardCommon.DateTimeGroupInterval.None))
            colorSchemeMeasureKey1.MeasureDefinitions.Add(measureDefinition1)
            colorSchemeEntry1.MeasureKey = colorSchemeMeasureKey1
            colorSchemeEntry2.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-13396049))
            colorSchemeEntry2.DataSource = Me.dsSales
            measureDefinition2.AddDimensionDefinition("DataItem2", New DevExpress.DashboardCommon.DimensionDefinition("CurrentDate", DevExpress.DashboardCommon.DateTimeGroupInterval.None))
            colorSchemeMeasureKey2.MeasureDefinitions.Add(measureDefinition2)
            colorSchemeEntry2.MeasureKey = colorSchemeMeasureKey2
            colorSchemeEntry3.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-12281976))
            colorSchemeEntry3.DataSource = Me.dsSales
            colorSchemeMeasureKey3.MeasureDefinitions.Add(New DevExpress.DashboardCommon.MeasureDefinition("GoodPeriod", DevExpress.DashboardCommon.SummaryType.Sum, Nothing, Nothing, Nothing, Nothing))
            colorSchemeEntry3.MeasureKey = colorSchemeMeasureKey3
            colorSchemeEntry4.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-2266245))
            colorSchemeEntry4.DataSource = Me.dsSales
            colorSchemeMeasureKey4.MeasureDefinitions.Add(New DevExpress.DashboardCommon.MeasureDefinition("BadPeriod", DevExpress.DashboardCommon.SummaryType.Sum, Nothing, Nothing, Nothing, Nothing))
            colorSchemeEntry4.MeasureKey = colorSchemeMeasureKey4
            colorSchemeEntry5.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-4662301))
            colorSchemeEntry5.DataSource = Me.dsSales
            colorSchemeMeasureKey5.MeasureDefinitions.Add(New DevExpress.DashboardCommon.MeasureDefinition("YTD Previous Year", DevExpress.DashboardCommon.SummaryType.Sum, Nothing, Nothing, Nothing, Nothing))
            colorSchemeEntry5.MeasureKey = colorSchemeMeasureKey5
            colorSchemeEntry6.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(16777215))
            colorSchemeEntry6.DataSource = Me.dsSales
            colorSchemeMeasureKey6.MeasureDefinitions.Add(New DevExpress.DashboardCommon.MeasureDefinition("YTD Current Year", DevExpress.DashboardCommon.SummaryType.Sum, Nothing, Nothing, Nothing, Nothing))
            colorSchemeEntry6.MeasureKey = colorSchemeMeasureKey6
            Me.chartDashboardItem1.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry1, colorSchemeEntry2, colorSchemeEntry3, colorSchemeEntry4, colorSchemeEntry5, colorSchemeEntry6})
            Me.chartDashboardItem1.ComponentName = "chartDashboardItem1"
            dimension4.DataMember = "CurrentDate"
            dimension4.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.None
            measure4.DataMember = "YTD Current Year"
            measure5.DataMember = "YTD Previous Year"
            measure5.Name = "Month Of Previous Year"
            measure6.Calculation = runningTotalCalculation3
            measure6.DataMember = "Sales"
            measure6.FilterString = "IsYearToDate(AddYears([DataItem2], 1))"
            measure6.Name = "Previous YTD Total"
            measure6.WindowDefinition = chartWindowDefinition3
            measure7.Calculation = runningTotalCalculation4
            measure7.DataMember = "Sales"
            measure7.FilterString = "IsYearToDate([DataItem2])"
            measure7.Name = "Current YTD Total"
            measure7.WindowDefinition = chartWindowDefinition4
            Me.chartDashboardItem1.DataItemRepository.Clear()
            Me.chartDashboardItem1.DataItemRepository.Add(dimension3, "DataItem0")
            Me.chartDashboardItem1.DataItemRepository.Add(dimension4, "DataItem2")
            Me.chartDashboardItem1.DataItemRepository.Add(measure4, "DataItem7")
            Me.chartDashboardItem1.DataItemRepository.Add(measure5, "DataItem6")
            Me.chartDashboardItem1.DataItemRepository.Add(measure6, "DataItem5")
            Me.chartDashboardItem1.DataItemRepository.Add(measure7, "DataItem4")
            Me.chartDashboardItem1.DataSource = Me.dsSales
            Me.chartDashboardItem1.FilterString = "IsYearToDate([DataItem0])"
            simpleSeries1.PointLabelOptions.ContentType = DevExpress.DashboardCommon.PointLabelContentTypeEx.Value
            simpleSeries1.PointLabelOptions.OverlappingMode = DevExpress.DashboardCommon.PointLabelOverlappingMode.None
            simpleSeries1.PointLabelOptions.Position = DevExpress.DashboardCommon.PointLabelPosition.Inside
            simpleSeries1.AddDataItem("Value", measure4)
            chartItemFormatRule1.ApplyToSeries = simpleSeries1
            formatConditionExpression1.Expression = "[DataItem7] > [DataItem6]"
            colorStyleSettings1.Color = System.Drawing.Color.FromArgb((CInt(((CByte((68)))))), (CInt(((CByte((151)))))), (CInt(((CByte((136)))))))
            colorStyleSettings1.PredefinedColor = DevExpress.DashboardCommon.FormatConditionAppearanceType.Custom
            formatConditionExpression1.StyleSettings = colorStyleSettings1
            chartItemFormatRule1.Condition = formatConditionExpression1
            chartItemFormatRule1.DataItem = measure4
            chartItemFormatRule1.DisplayName = "Current Month (Good)"
            chartItemFormatRule1.Name = "Format Rule 1"
            chartItemFormatRule2.ApplyToSeries = simpleSeries1
            formatConditionExpression2.Expression = "[DataItem7] <= [DataItem6]"
            colorStyleSettings2.Color = System.Drawing.Color.FromArgb((CInt(((CByte((221)))))), (CInt(((CByte((107)))))), (CInt(((CByte((123)))))))
            colorStyleSettings2.PredefinedColor = DevExpress.DashboardCommon.FormatConditionAppearanceType.Custom
            formatConditionExpression2.StyleSettings = colorStyleSettings2
            chartItemFormatRule2.Condition = formatConditionExpression2
            chartItemFormatRule2.DataItem = measure4
            chartItemFormatRule2.DisplayName = "Current Month (Bad)"
            chartItemFormatRule2.Name = "Format Rule 2"
            Me.chartDashboardItem1.FormatRules.AddRange(New DevExpress.DashboardCommon.ChartItemFormatRule() {chartItemFormatRule1, chartItemFormatRule2})
            Me.chartDashboardItem1.HiddenDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension4})
            Me.chartDashboardItem1.InteractivityOptions.IgnoreMasterFilters = False
            Me.chartDashboardItem1.Legend.InsidePosition = DevExpress.DashboardCommon.ChartLegendInsidePosition.TopLeftHorizontal
            Me.chartDashboardItem1.Legend.OutsidePosition = DevExpress.DashboardCommon.ChartLegendOutsidePosition.TopRightVertical
            Me.chartDashboardItem1.Name = "YTD Sales: Current vs Previous Year"
            chartPane1.Name = "Pane 1"
            chartPane1.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.PrimaryAxisY.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Currency
            chartPane1.PrimaryAxisY.ShowGridLines = True
            chartPane1.PrimaryAxisY.TitleVisible = False
            chartPane1.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.SecondaryAxisY.ShowGridLines = False
            chartPane1.SecondaryAxisY.TitleVisible = True
            simpleSeries2.PointLabelOptions.ContentType = DevExpress.DashboardCommon.PointLabelContentTypeEx.Value
            simpleSeries2.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line
            simpleSeries2.AddDataItem("Value", measure6)
            simpleSeries3.PointLabelOptions.ContentType = DevExpress.DashboardCommon.PointLabelContentTypeEx.Value
            simpleSeries3.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line
            simpleSeries3.AddDataItem("Value", measure7)
            chartPane1.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries2, simpleSeries3})
            chartPane2.Name = "Pane 2"
            chartPane2.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.PrimaryAxisY.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Currency
            chartPane2.PrimaryAxisY.ShowGridLines = True
            chartPane2.PrimaryAxisY.TitleVisible = False
            chartPane2.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.SecondaryAxisY.ShowGridLines = False
            chartPane2.SecondaryAxisY.TitleVisible = True
            simpleSeries4.PointLabelOptions.ContentType = DevExpress.DashboardCommon.PointLabelContentTypeEx.Value
            simpleSeries4.PointLabelOptions.OverlappingMode = DevExpress.DashboardCommon.PointLabelOverlappingMode.None
            simpleSeries4.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Point
            simpleSeries4.AddDataItem("Value", measure5)
            chartPane2.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries1, simpleSeries4})
            Me.chartDashboardItem1.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane1, chartPane2})
            Me.chartDashboardItem1.ParentContainer = Me.dashboardTabPage1
            Me.chartDashboardItem1.ShowCaption = True
            ' 
            ' tabContainerDashboardItem1
            ' 
            Me.tabContainerDashboardItem1.ComponentName = "tabContainerDashboardItem1"
            Me.tabContainerDashboardItem1.Name = "YTD Sales Details"
            Me.tabContainerDashboardItem1.ShowCaption = True
            Me.tabContainerDashboardItem1.TabPages.AddRange(New DevExpress.DashboardCommon.DashboardTabPage() {Me.dashboardTabPage1, Me.dashboardTabPage3})
            ' 
            ' chartDashboardItem2
            ' 
            dimension5.DataMember = "CurrentDate"
            dimension5.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.MonthYear
            Me.chartDashboardItem2.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension5})
            Me.chartDashboardItem2.AxisX.TitleVisible = False
            Me.chartDashboardItem2.ColoringOptions.UseGlobalColors = False
            colorSchemeEntry7.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-13396049))
            colorSchemeEntry7.DataSource = Me.dsSales
            colorSchemeMeasureKey7.MeasureDefinitions.Add(New DevExpress.DashboardCommon.MeasureDefinition("Sales", DevExpress.DashboardCommon.SummaryType.Sum, Nothing, Nothing, Nothing, Nothing))
            colorSchemeEntry7.MeasureKey = colorSchemeMeasureKey7
            Me.chartDashboardItem2.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry7})
            Me.chartDashboardItem2.ComponentName = "chartDashboardItem2"
            dimension6.DataMember = "StartDateToShowHistory"
            dimension6.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.None
            measure8.DataMember = "Sales"
            measure8.Name = "Sales"
            measure9.DataMember = "PreviousYearDynamic"
            measure9.Name = "Previous Year Sales"
            dimension7.DataMember = "CurrentDate"
            dimension7.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.None
            Me.chartDashboardItem2.DataItemRepository.Clear()
            Me.chartDashboardItem2.DataItemRepository.Add(dimension5, "DataItem0")
            Me.chartDashboardItem2.DataItemRepository.Add(dimension6, "DataItem4")
            Me.chartDashboardItem2.DataItemRepository.Add(measure8, "DataItem1")
            Me.chartDashboardItem2.DataItemRepository.Add(measure9, "DataItem2")
            Me.chartDashboardItem2.DataItemRepository.Add(dimension7, "DataItem3")
            Me.chartDashboardItem2.DataSource = Me.dsSales
            Me.chartDashboardItem2.HiddenDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension7, dimension6})
            Me.chartDashboardItem2.InteractivityOptions.IgnoreMasterFilters = False
            Me.chartDashboardItem2.Legend.InsidePosition = DevExpress.DashboardCommon.ChartLegendInsidePosition.TopLeftHorizontal
            Me.chartDashboardItem2.Legend.IsInsideDiagram = True
            Me.chartDashboardItem2.Legend.OutsidePosition = DevExpress.DashboardCommon.ChartLegendOutsidePosition.TopRightVertical
            Me.chartDashboardItem2.Name = "Historical Trends: Multi-Year Sales Comparison "
            chartPane3.Name = "Pane 1"
            chartPane3.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane3.PrimaryAxisY.ShowGridLines = True
            chartPane3.PrimaryAxisY.TitleVisible = False
            chartPane3.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane3.SecondaryAxisY.ShowGridLines = False
            chartPane3.SecondaryAxisY.TitleVisible = True
            simpleSeries5.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Area
            simpleSeries5.AddDataItem("Value", measure8)
            simpleSeries6.Name = "Sales Previous Year"
            simpleSeries6.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line
            simpleSeries6.AddDataItem("Value", measure9)
            chartPane3.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries5, simpleSeries6})
            Me.chartDashboardItem2.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane3})
            Me.chartDashboardItem2.ParentContainer = Me.dashboardTabPage3
            Me.chartDashboardItem2.ShowCaption = True
            Me.chartDashboardItem2.VisibleDataFilterString = "[DataItem3] >= [DataItem4]"
            ' 
            ' dashboardTabPage1
            ' 
            Me.dashboardTabPage1.ComponentName = "dashboardTabPage1"
            Me.dashboardTabPage1.InteractivityOptions.IgnoreMasterFilters = False
            Me.dashboardTabPage1.InteractivityOptions.IsMasterFilter = True
            Me.dashboardTabPage1.Name = "YTD Sales"
            Me.dashboardTabPage1.ShowCaption = True
            ' 
            ' dashboardTabPage3
            ' 
            Me.dashboardTabPage3.ComponentName = "dashboardTabPage3"
            Me.dashboardTabPage3.InteractivityOptions.IgnoreMasterFilters = False
            Me.dashboardTabPage3.InteractivityOptions.IsMasterFilter = True
            Me.dashboardTabPage3.Name = "YTD History"
            Me.dashboardTabPage3.ShowCaption = True
            ' 
            ' dsSales
            ' 
            calculatedField1.Expression = "[YTD Current Year] - [YTD Previous Year]"
            calculatedField1.Name = "YTD Difference"
            calculatedField2.Expression = "AddYears([CurrentDate], DateDiffYear([CurrentDate], Now()) )"
            calculatedField2.Name = "YearCorrected"
            calculatedField3.Expression = "filter(Sum([Sales]), IsYearToDate([CurrentDate]))"
            calculatedField3.Name = "YTD Current Year"
            calculatedField4.Expression = "filter(Sum([Sales]), IsYearToDate(AddYears([CurrentDate], 1)))"
            calculatedField4.Name = "YTD Previous Year"
            calculatedField5.Expression = "Min(" & Global.Microsoft.VisualBasic.Constants.vbLf & "aggr(" & Global.Microsoft.VisualBasic.Constants.vbLf & Global.Microsoft.VisualBasic.Constants.vbTab & "Sum([Sales])," & Global.Microsoft.VisualBasic.Constants.vbLf & Global.Microsoft.VisualBasic.Constants.vbTab & "joinRule(" & Global.Microsoft.VisualBasic.Constants.vbLf & Global.Microsoft.VisualBasic.Constants.vbTab & Global.Microsoft.VisualBasic.Constants.vbTab & "GetDateMonthYear([CurrentDate])," & Global.Microsoft.VisualBasic.Constants.vbLf & Global.Microsoft.VisualBasic.Constants.vbTab & Global.Microsoft.VisualBasic.Constants.vbTab & "GetDate" & "MonthYear(AddYears([CurrentDate], -1))" & Global.Microsoft.VisualBasic.Constants.vbLf & Global.Microsoft.VisualBasic.Constants.vbTab & ")" & Global.Microsoft.VisualBasic.Constants.vbLf & "))"
            calculatedField5.Name = "PreviousYearDynamic"
            calculatedField6.Expression = "aggr(Min(AddYears([CurrentDate], 1)))"
            calculatedField6.Name = "StartDateToShowHistory"
            Me.dsSales.CalculatedFields.AddRange(New DevExpress.DashboardCommon.CalculatedField() {calculatedField1, calculatedField2, calculatedField3, calculatedField4, calculatedField5, calculatedField6})
            Me.dsSales.ComponentName = "dsSales"
            Me.dsSales.Name = "Sales"
            ' 
            ' YTDPerformance
            ' 
            Me.CurrencyCultureName = Nothing
            Me.CustomProperties.SetValue("Description", resources.GetString("$this.CustomProperties"))
            Me.CustomProperties.SetValue("Links", resources.GetString("$this.CustomProperties1"))
            Me.CustomProperties.SetValue("Description", resources.GetString("$this.CustomProperties2"))
            Me.CustomProperties.SetValue("Links", resources.GetString("$this.CustomProperties3"))
            Me.DataSources.AddRange(New DevExpress.DashboardCommon.IDashboardDataSource() {Me.dsSales})
            Me.Items.AddRange(New DevExpress.DashboardCommon.DashboardItem() {Me.gridDashboardItem1, Me.chartDashboardItem1, Me.tabContainerDashboardItem1, Me.chartDashboardItem2})
            dashboardLayoutItem1.DashboardItem = Me.gridDashboardItem1
            dashboardLayoutItem1.Weight = 22.730317263055465R
            dashboardLayoutItem2.DashboardItem = Me.chartDashboardItem1
            dashboardLayoutItem2.Weight = 100R
            dashboardLayoutTabPage1.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem2})
            dashboardLayoutTabPage1.DashboardItem = Me.dashboardTabPage1
            dashboardLayoutTabPage1.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutTabPage1.Weight = 100R
            dashboardLayoutItem3.DashboardItem = Me.chartDashboardItem2
            dashboardLayoutItem3.Weight = 100R
            dashboardLayoutTabPage2.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem3})
            dashboardLayoutTabPage2.DashboardItem = Me.dashboardTabPage3
            dashboardLayoutTabPage2.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutTabPage2.Weight = 100R
            dashboardLayoutTabContainer1.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutTabPage1, dashboardLayoutTabPage2})
            dashboardLayoutTabContainer1.DashboardItem = Me.tabContainerDashboardItem1
            dashboardLayoutTabContainer1.Weight = 77.269682736944532R
            dashboardLayoutGroup1.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem1, dashboardLayoutTabContainer1})
            dashboardLayoutGroup1.DashboardItem = Nothing
            dashboardLayoutGroup1.Weight = 100R
            Me.LayoutRoot = dashboardLayoutGroup1
            Me.Title.Alignment = DevExpress.DashboardCommon.DashboardTitleAlignment.Left
            Me.Title.Text = "YTD Performance"
            CType((measure1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.gridDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure6), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure7), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.tabContainerDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure8), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure9), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension7), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartDashboardItem2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dashboardTabPage1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dashboardTabPage3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dsSales), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me), System.ComponentModel.ISupportInitialize).EndInit()
        End Sub

#End Region
        Private gridDashboardItem1 As DevExpress.DashboardCommon.GridDashboardItem

        Private dsSales As DevExpress.DashboardCommon.DashboardObjectDataSource

        Private chartDashboardItem1 As DevExpress.DashboardCommon.ChartDashboardItem

        Private dashboardTabPage1 As DevExpress.DashboardCommon.DashboardTabPage

        Private tabContainerDashboardItem1 As DevExpress.DashboardCommon.TabContainerDashboardItem

        Private dashboardTabPage3 As DevExpress.DashboardCommon.DashboardTabPage

        Private chartDashboardItem2 As DevExpress.DashboardCommon.ChartDashboardItem
    End Class
End Namespace
