Namespace DashboardMainDemo.Dashboards

    Partial Class CustomerSupport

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
            Dim calculatedField1 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim calculatedField2 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim calculatedField3 As DevExpress.DashboardCommon.CalculatedField = New DevExpress.DashboardCommon.CalculatedField()
            Dim dimension1 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim colorSchemeEntry1 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey1 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim measureDefinition1 As DevExpress.DashboardCommon.MeasureDefinition = New DevExpress.DashboardCommon.MeasureDefinition("Opened", DevExpress.DashboardCommon.SummaryType.Count, "IsLastYear([DataItem1])", Nothing, Nothing, Nothing)
            Dim colorSchemeEntry2 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey2 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim measureDefinition2 As DevExpress.DashboardCommon.MeasureDefinition = New DevExpress.DashboardCommon.MeasureDefinition("Opened", DevExpress.DashboardCommon.SummaryType.Count, "IsThisYear([DataItem1])", Nothing, Nothing, Nothing)
            Dim measure1 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure2 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim dimension2 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim chartPane1 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries1 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim simpleSeries2 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim dimension3 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim colorSchemeEntry3 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey3 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim measureDefinition3 As DevExpress.DashboardCommon.MeasureDefinition = New DevExpress.DashboardCommon.MeasureDefinition("ResolvedTime", DevExpress.DashboardCommon.SummaryType.Average, "IsLastYear([DataItem1])", Nothing, Nothing, Nothing)
            Dim colorSchemeEntry4 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeMeasureKey4 As DevExpress.DashboardCommon.ColorSchemeMeasureKey = New DevExpress.DashboardCommon.ColorSchemeMeasureKey()
            Dim measureDefinition4 As DevExpress.DashboardCommon.MeasureDefinition = New DevExpress.DashboardCommon.MeasureDefinition("ResolvedTime", DevExpress.DashboardCommon.SummaryType.Average, "IsThisYear([DataItem1])", Nothing, Nothing, Nothing)
            Dim measure3 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure4 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim dimension4 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim chartPane2 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries3 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim simpleSeries4 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim measure5 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure6 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure7 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim measure8 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DashboardMainDemo.Dashboards.CustomerSupport))
            Dim dimension5 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension6 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure9 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim dateTimePeriod1 As DevExpress.DashboardCommon.DateTimePeriod = New DevExpress.DashboardCommon.DateTimePeriod()
            Dim flowDateTimePeriodLimit1 As DevExpress.DashboardCommon.FlowDateTimePeriodLimit = New DevExpress.DashboardCommon.FlowDateTimePeriodLimit()
            Dim dateTimePeriod2 As DevExpress.DashboardCommon.DateTimePeriod = New DevExpress.DashboardCommon.DateTimePeriod()
            Dim flowDateTimePeriodLimit2 As DevExpress.DashboardCommon.FlowDateTimePeriodLimit = New DevExpress.DashboardCommon.FlowDateTimePeriodLimit()
            Dim dateTimePeriod3 As DevExpress.DashboardCommon.DateTimePeriod = New DevExpress.DashboardCommon.DateTimePeriod()
            Dim flowDateTimePeriodLimit3 As DevExpress.DashboardCommon.FlowDateTimePeriodLimit = New DevExpress.DashboardCommon.FlowDateTimePeriodLimit()
            Dim flowDateTimePeriodLimit4 As DevExpress.DashboardCommon.FlowDateTimePeriodLimit = New DevExpress.DashboardCommon.FlowDateTimePeriodLimit()
            Dim dateTimePeriod4 As DevExpress.DashboardCommon.DateTimePeriod = New DevExpress.DashboardCommon.DateTimePeriod()
            Dim flowDateTimePeriodLimit5 As DevExpress.DashboardCommon.FlowDateTimePeriodLimit = New DevExpress.DashboardCommon.FlowDateTimePeriodLimit()
            Dim flowDateTimePeriodLimit6 As DevExpress.DashboardCommon.FlowDateTimePeriodLimit = New DevExpress.DashboardCommon.FlowDateTimePeriodLimit()
            Dim dimension7 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure10 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim dimension8 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension9 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure11 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartPane3 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries5 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim dimension10 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension11 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure12 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim dimension12 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure13 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartPane4 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries6 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim colorSchemeEntry5 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeEntry6 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim colorSchemeEntry7 As DevExpress.DashboardCommon.ColorSchemeEntry = New DevExpress.DashboardCommon.ColorSchemeEntry()
            Dim dashboardLayoutGroup1 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup2 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup3 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem1 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem2 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutGroup4 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup5 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup6 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem3 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem4 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem5 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem6 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Me.dsCustomerSupport = New DevExpress.DashboardCommon.DashboardObjectDataSource()
            Me.chartOpenedIssuesByMonth = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.chartAvgResponseTimeByMonth = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.textBoxDashboardItem1 = New DevExpress.DashboardCommon.TextBoxDashboardItem()
            Me.groupDashboardItem2 = New DevExpress.DashboardCommon.DashboardItemGroup()
            Me.dateFilterDashboardItem1 = New DevExpress.DashboardCommon.DateFilterDashboardItem()
            Me.chartProcessedIssuesByPlatform = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.chartAvgResponseTimeByPlatform = New DevExpress.DashboardCommon.ChartDashboardItem()
            CType((Me.dsCustomerSupport), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartOpenedIssuesByMonth), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartAvgResponseTimeByMonth), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.textBoxDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure6), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure7), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure8), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.groupDashboardItem2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.dateFilterDashboardItem1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure9), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartProcessedIssuesByPlatform), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension7), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure10), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension8), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension9), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure11), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.chartAvgResponseTimeByPlatform), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension10), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension11), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure12), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension12), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure13), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me), System.ComponentModel.ISupportInitialize).BeginInit()
            ' 
            ' dsCustomerSupport
            ' 
            calculatedField1.Expression = "aggr(CountNotNull(Iif([IssueType] = 'Urgent', ToStr([Opened]), null)))"
            calculatedField1.Name = "UrgentCount"
            calculatedField2.Expression = "aggr(CountNotNull(Iif([IssueType] = 'Normal', ToStr([Opened]), null)))"
            calculatedField2.Name = "NormalCount"
            calculatedField3.Expression = "aggr(CountNotNull(Iif([IssueType] = 'Critical', ToStr([Opened]), null)))"
            calculatedField3.Name = "CriticalCount"
            Me.dsCustomerSupport.CalculatedFields.AddRange(New DevExpress.DashboardCommon.CalculatedField() {calculatedField1, calculatedField2, calculatedField3})
            Me.dsCustomerSupport.ComponentName = "dsCustomerSupport"
            Me.dsCustomerSupport.DataMember = "CustomerSupportItem"
            Me.dsCustomerSupport.Name = "Customer Support"
            ' 
            ' chartOpenedIssuesByMonth
            ' 
            dimension1.DataMember = "Opened"
            dimension1.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.Month
            Me.chartOpenedIssuesByMonth.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension1})
            Me.chartOpenedIssuesByMonth.AxisX.TitleVisible = False
            Me.chartOpenedIssuesByMonth.ColoringOptions.MeasuresColoringMode = DevExpress.DashboardCommon.ColoringMode.Hue
            Me.chartOpenedIssuesByMonth.ColoringOptions.UseGlobalColors = False
            colorSchemeEntry1.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(0)
            colorSchemeEntry1.DataSource = Me.dsCustomerSupport
            measureDefinition1.AddDimensionDefinition("DataItem1", New DevExpress.DashboardCommon.DimensionDefinition("Opened", DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear))
            colorSchemeMeasureKey1.MeasureDefinitions.Add(measureDefinition1)
            colorSchemeEntry1.MeasureKey = colorSchemeMeasureKey1
            colorSchemeEntry2.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(1)
            colorSchemeEntry2.DataSource = Me.dsCustomerSupport
            measureDefinition2.AddDimensionDefinition("DataItem1", New DevExpress.DashboardCommon.DimensionDefinition("Opened", DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear))
            colorSchemeMeasureKey2.MeasureDefinitions.Add(measureDefinition2)
            colorSchemeEntry2.MeasureKey = colorSchemeMeasureKey2
            Me.chartOpenedIssuesByMonth.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry1, colorSchemeEntry2})
            Me.chartOpenedIssuesByMonth.ComponentName = "chartOpenedIssuesByMonth"
            measure1.DataMember = "Opened"
            measure1.FilterString = "IsLastYear([DataItem1])"
            measure1.SummaryType = DevExpress.DashboardCommon.SummaryType.Count
            measure2.DataMember = "Opened"
            measure2.FilterString = "IsThisYear([DataItem1])"
            measure2.SummaryType = DevExpress.DashboardCommon.SummaryType.Count
            dimension2.DataMember = "Opened"
            dimension2.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear
            Me.chartOpenedIssuesByMonth.DataItemRepository.Clear()
            Me.chartOpenedIssuesByMonth.DataItemRepository.Add(dimension1, "DataItem2")
            Me.chartOpenedIssuesByMonth.DataItemRepository.Add(measure1, "DataItem3")
            Me.chartOpenedIssuesByMonth.DataItemRepository.Add(measure2, "DataItem0")
            Me.chartOpenedIssuesByMonth.DataItemRepository.Add(dimension2, "DataItem1")
            Me.chartOpenedIssuesByMonth.DataSource = Me.dsCustomerSupport
            Me.chartOpenedIssuesByMonth.HiddenDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension2})
            Me.chartOpenedIssuesByMonth.InteractivityOptions.IgnoreMasterFilters = True
            Me.chartOpenedIssuesByMonth.Name = "Opened Issues by Month"
            chartPane1.Name = "Pane 1"
            chartPane1.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.PrimaryAxisY.ShowGridLines = True
            chartPane1.PrimaryAxisY.Title = "Opened (Count)"
            chartPane1.PrimaryAxisY.TitleVisible = False
            chartPane1.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.SecondaryAxisY.ShowGridLines = False
            chartPane1.SecondaryAxisY.TitleVisible = True
            simpleSeries1.CustomProperties.SetValue("DashStyleProperty", "dot")
            simpleSeries1.Name = "2020 - Opened"
            simpleSeries1.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line
            simpleSeries1.AddDataItem("Value", measure1)
            simpleSeries2.Name = "2021 - Opened"
            simpleSeries2.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line
            simpleSeries2.AddDataItem("Value", measure2)
            chartPane1.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries1, simpleSeries2})
            Me.chartOpenedIssuesByMonth.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane1})
            Me.chartOpenedIssuesByMonth.ShowCaption = True
            ' 
            ' chartAvgResponseTimeByMonth
            ' 
            dimension3.ColoringMode = DevExpress.DashboardCommon.ColoringMode.None
            dimension3.DataMember = "Opened"
            dimension3.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.Month
            Me.chartAvgResponseTimeByMonth.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension3})
            Me.chartAvgResponseTimeByMonth.AxisX.TitleVisible = False
            Me.chartAvgResponseTimeByMonth.ColoringOptions.MeasuresColoringMode = DevExpress.DashboardCommon.ColoringMode.Hue
            Me.chartAvgResponseTimeByMonth.ColoringOptions.UseGlobalColors = False
            colorSchemeEntry3.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(0)
            colorSchemeEntry3.DataSource = Me.dsCustomerSupport
            measureDefinition3.AddDimensionDefinition("DataItem1", New DevExpress.DashboardCommon.DimensionDefinition("Opened", DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear))
            colorSchemeMeasureKey3.MeasureDefinitions.Add(measureDefinition3)
            colorSchemeEntry3.MeasureKey = colorSchemeMeasureKey3
            colorSchemeEntry4.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(1)
            colorSchemeEntry4.DataSource = Me.dsCustomerSupport
            measureDefinition4.AddDimensionDefinition("DataItem1", New DevExpress.DashboardCommon.DimensionDefinition("Opened", DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear))
            colorSchemeMeasureKey4.MeasureDefinitions.Add(measureDefinition4)
            colorSchemeEntry4.MeasureKey = colorSchemeMeasureKey4
            Me.chartAvgResponseTimeByMonth.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry3, colorSchemeEntry4})
            Me.chartAvgResponseTimeByMonth.ComponentName = "chartAvgResponseTimeByMonth"
            measure3.DataMember = "ResolvedTime"
            measure3.FilterString = "IsLastYear([DataItem1])"
            measure3.SummaryType = DevExpress.DashboardCommon.SummaryType.Average
            measure4.DataMember = "ResolvedTime"
            measure4.FilterString = "IsThisYear([DataItem1])"
            measure4.SummaryType = DevExpress.DashboardCommon.SummaryType.Average
            dimension4.DataMember = "Opened"
            dimension4.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.DayMonthYear
            Me.chartAvgResponseTimeByMonth.DataItemRepository.Clear()
            Me.chartAvgResponseTimeByMonth.DataItemRepository.Add(dimension3, "DataItem2")
            Me.chartAvgResponseTimeByMonth.DataItemRepository.Add(measure3, "DataItem0")
            Me.chartAvgResponseTimeByMonth.DataItemRepository.Add(measure4, "DataItem3")
            Me.chartAvgResponseTimeByMonth.DataItemRepository.Add(dimension4, "DataItem1")
            Me.chartAvgResponseTimeByMonth.DataSource = Me.dsCustomerSupport
            Me.chartAvgResponseTimeByMonth.HiddenDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension4})
            Me.chartAvgResponseTimeByMonth.InteractivityOptions.IgnoreMasterFilters = True
            Me.chartAvgResponseTimeByMonth.Name = "Average Response Time (h) by Month"
            chartPane2.Name = "Pane 1"
            chartPane2.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.PrimaryAxisY.ShowGridLines = True
            chartPane2.PrimaryAxisY.Title = "Response Time (Average)"
            chartPane2.PrimaryAxisY.TitleVisible = False
            chartPane2.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.SecondaryAxisY.ShowGridLines = False
            chartPane2.SecondaryAxisY.TitleVisible = True
            simpleSeries3.CustomProperties.SetValue("DashStyleProperty", "dot")
            simpleSeries3.Name = "2020 - Response Time (Average)"
            simpleSeries3.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line
            simpleSeries3.AddDataItem("Value", measure3)
            simpleSeries4.Name = "2021 - Response Time (Average)"
            simpleSeries4.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.Line
            simpleSeries4.AddDataItem("Value", measure4)
            chartPane2.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries3, simpleSeries4})
            Me.chartAvgResponseTimeByMonth.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane2})
            Me.chartAvgResponseTimeByMonth.ShowCaption = True
            ' 
            ' textBoxDashboardItem1
            ' 
            Me.textBoxDashboardItem1.ComponentName = "textBoxDashboardItem1"
            measure5.DataMember = "UrgentCount"
            measure5.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Number
            measure5.NumericFormat.IncludeGroupSeparator = True
            measure5.NumericFormat.Precision = 0
            measure5.NumericFormat.Unit = DevExpress.DashboardCommon.DataItemNumericUnit.Ones
            measure5.SummaryType = DevExpress.DashboardCommon.SummaryType.Max
            measure6.DataMember = "NormalCount"
            measure6.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Number
            measure6.NumericFormat.IncludeGroupSeparator = True
            measure6.NumericFormat.Precision = 0
            measure6.NumericFormat.Unit = DevExpress.DashboardCommon.DataItemNumericUnit.Ones
            measure6.SummaryType = DevExpress.DashboardCommon.SummaryType.Max
            measure7.DataMember = "Opened"
            measure7.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Number
            measure7.NumericFormat.IncludeGroupSeparator = True
            measure7.NumericFormat.Precision = 0
            measure7.NumericFormat.Unit = DevExpress.DashboardCommon.DataItemNumericUnit.Ones
            measure7.SummaryType = DevExpress.DashboardCommon.SummaryType.Count
            measure8.DataMember = "CriticalCount"
            measure8.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Number
            measure8.NumericFormat.IncludeGroupSeparator = True
            measure8.NumericFormat.Precision = 0
            measure8.NumericFormat.Unit = DevExpress.DashboardCommon.DataItemNumericUnit.Ones
            measure8.SummaryType = DevExpress.DashboardCommon.SummaryType.Max
            Me.textBoxDashboardItem1.DataItemRepository.Clear()
            Me.textBoxDashboardItem1.DataItemRepository.Add(measure5, "DataItem0")
            Me.textBoxDashboardItem1.DataItemRepository.Add(measure6, "DataItem2")
            Me.textBoxDashboardItem1.DataItemRepository.Add(measure7, "DataItem3")
            Me.textBoxDashboardItem1.DataItemRepository.Add(measure8, "DataItem1")
            Me.textBoxDashboardItem1.DataSource = Me.dsCustomerSupport
            Me.textBoxDashboardItem1.InnerRtf = resources.GetString("textBoxDashboardItem1.InnerRtf")
            Me.textBoxDashboardItem1.InteractivityOptions.IgnoreMasterFilters = False
            Me.textBoxDashboardItem1.Name = "Bug Count"
            Me.textBoxDashboardItem1.ParentContainer = Me.groupDashboardItem2
            Me.textBoxDashboardItem1.ShowCaption = False
            Me.textBoxDashboardItem1.Values.AddRange(New DevExpress.DashboardCommon.Measure() {measure5, measure6, measure7, measure8})
            ' 
            ' groupDashboardItem2
            ' 
            Me.groupDashboardItem2.ComponentName = "groupDashboardItem2"
            Me.groupDashboardItem2.InteractivityOptions.IgnoreMasterFilters = True
            Me.groupDashboardItem2.InteractivityOptions.IsMasterFilter = True
            Me.groupDashboardItem2.Name = "Statistics by Platform / Employee"
            Me.groupDashboardItem2.ShowCaption = False
            ' 
            ' dateFilterDashboardItem1
            ' 
            Me.dateFilterDashboardItem1.ArrangementMode = DevExpress.DashboardCommon.DateFilterArrangementMode.Vertical
            Me.dateFilterDashboardItem1.ComponentName = "dateFilterDashboardItem1"
            dimension5.DataMember = "Opened"
            dimension5.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.MonthYear
            dimension5.Name = "Date"
            dimension6.DataMember = "IssueType"
            measure9.DataMember = "Opened"
            measure9.SummaryType = DevExpress.DashboardCommon.SummaryType.Count
            Me.dateFilterDashboardItem1.DataItemRepository.Clear()
            Me.dateFilterDashboardItem1.DataItemRepository.Add(dimension5, "DataItem0")
            Me.dateFilterDashboardItem1.DataItemRepository.Add(dimension6, "DataItem1")
            Me.dateFilterDashboardItem1.DataItemRepository.Add(measure9, "DataItem2")
            Me.dateFilterDashboardItem1.DataSource = Me.dsCustomerSupport
            dateTimePeriod1.Name = "3 Months"
            flowDateTimePeriodLimit1.Interval = DevExpress.DashboardCommon.DateTimeInterval.Month
            flowDateTimePeriodLimit1.Offset = -2
            dateTimePeriod1.Start = flowDateTimePeriodLimit1
            dateTimePeriod2.Name = "6 Months"
            flowDateTimePeriodLimit2.Interval = DevExpress.DashboardCommon.DateTimeInterval.Month
            flowDateTimePeriodLimit2.Offset = -5
            dateTimePeriod2.Start = flowDateTimePeriodLimit2
            flowDateTimePeriodLimit3.Interval = DevExpress.DashboardCommon.DateTimeInterval.Day
            dateTimePeriod3.[End] = flowDateTimePeriodLimit3
            dateTimePeriod3.Name = "Quarter to date"
            flowDateTimePeriodLimit4.Interval = DevExpress.DashboardCommon.DateTimeInterval.Quarter
            dateTimePeriod3.Start = flowDateTimePeriodLimit4
            flowDateTimePeriodLimit5.Interval = DevExpress.DashboardCommon.DateTimeInterval.Day
            dateTimePeriod4.[End] = flowDateTimePeriodLimit5
            dateTimePeriod4.Name = "Year to date"
            dateTimePeriod4.Start = flowDateTimePeriodLimit6
            Me.dateFilterDashboardItem1.DateTimePeriods.AddRange(New DevExpress.DashboardCommon.DateTimePeriod() {dateTimePeriod1, dateTimePeriod2, dateTimePeriod3, dateTimePeriod4})
            Me.dateFilterDashboardItem1.DefaultDateTimePeriodName = "Year to date"
            Me.dateFilterDashboardItem1.Dimension = dimension5
            Me.dateFilterDashboardItem1.HiddenDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension6})
            Me.dateFilterDashboardItem1.HiddenMeasures.AddRange(New DevExpress.DashboardCommon.Measure() {measure9})
            Me.dateFilterDashboardItem1.Name = "Date Filter 1"
            Me.dateFilterDashboardItem1.ParentContainer = Me.groupDashboardItem2
            Me.dateFilterDashboardItem1.ShowCaption = False
            ' 
            ' chartProcessedIssuesByPlatform
            ' 
            dimension7.DataMember = "ProductName"
            measure10.DataMember = "Opened"
            measure10.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Number
            measure10.NumericFormat.IncludeGroupSeparator = True
            measure10.NumericFormat.Precision = 0
            measure10.NumericFormat.Unit = DevExpress.DashboardCommon.DataItemNumericUnit.Ones
            measure10.SummaryType = DevExpress.DashboardCommon.SummaryType.Count
            dimension7.SortByMeasure = measure10
            dimension7.TopNOptions.Count = 3
            dimension7.TopNOptions.Measure = measure10
            dimension8.DataMember = "Employee"
            dimension8.SortByMeasure = measure10
            Me.chartProcessedIssuesByPlatform.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension7, dimension8})
            Me.chartProcessedIssuesByPlatform.AxisX.TitleVisible = False
            Me.chartProcessedIssuesByPlatform.ComponentName = "chartProcessedIssuesByPlatform"
            dimension9.DataMember = "IssueType"
            measure11.DataMember = "IssueTypeIndex"
            dimension9.SortByMeasure = measure11
            Me.chartProcessedIssuesByPlatform.DataItemRepository.Clear()
            Me.chartProcessedIssuesByPlatform.DataItemRepository.Add(dimension9, "DataItem0")
            Me.chartProcessedIssuesByPlatform.DataItemRepository.Add(measure10, "DataItem1")
            Me.chartProcessedIssuesByPlatform.DataItemRepository.Add(dimension7, "DataItem2")
            Me.chartProcessedIssuesByPlatform.DataItemRepository.Add(dimension8, "DataItem4")
            Me.chartProcessedIssuesByPlatform.DataItemRepository.Add(measure11, "DataItem5")
            Me.chartProcessedIssuesByPlatform.DataSource = Me.dsCustomerSupport
            Me.chartProcessedIssuesByPlatform.HiddenMeasures.AddRange(New DevExpress.DashboardCommon.Measure() {measure11})
            Me.chartProcessedIssuesByPlatform.InteractivityOptions.IgnoreMasterFilters = False
            Me.chartProcessedIssuesByPlatform.InteractivityOptions.IsDrillDownEnabled = True
            Me.chartProcessedIssuesByPlatform.Legend.InsidePosition = DevExpress.DashboardCommon.ChartLegendInsidePosition.BottomRightVertical
            Me.chartProcessedIssuesByPlatform.Legend.IsInsideDiagram = True
            Me.chartProcessedIssuesByPlatform.Legend.Visible = False
            Me.chartProcessedIssuesByPlatform.Name = "Processed Issues Count by Platform / Employee"
            chartPane3.Name = "Pane 1"
            chartPane3.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane3.PrimaryAxisY.NumericFormat.FormatType = DevExpress.DashboardCommon.DataItemNumericFormatType.Number
            chartPane3.PrimaryAxisY.NumericFormat.IncludeGroupSeparator = True
            chartPane3.PrimaryAxisY.NumericFormat.Precision = 0
            chartPane3.PrimaryAxisY.NumericFormat.Unit = DevExpress.DashboardCommon.DataItemNumericUnit.Ones
            chartPane3.PrimaryAxisY.ShowGridLines = True
            chartPane3.PrimaryAxisY.Title = "Issue Count"
            chartPane3.PrimaryAxisY.TitleVisible = False
            chartPane3.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane3.SecondaryAxisY.ShowGridLines = False
            chartPane3.SecondaryAxisY.TitleVisible = True
            simpleSeries5.Name = "Opened (Count)"
            simpleSeries5.PointLabelOptions.ContentType = DevExpress.DashboardCommon.PointLabelContentTypeEx.Value
            simpleSeries5.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.StackedBar
            simpleSeries5.AddDataItem("Value", measure10)
            chartPane3.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries5})
            Me.chartProcessedIssuesByPlatform.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane3})
            Me.chartProcessedIssuesByPlatform.Rotated = True
            Me.chartProcessedIssuesByPlatform.SeriesDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension9})
            Me.chartProcessedIssuesByPlatform.ShowCaption = True
            ' 
            ' chartAvgResponseTimeByPlatform
            ' 
            dimension10.DataMember = "ProductName"
            dimension10.SortOrder = DevExpress.DashboardCommon.DimensionSortOrder.Descending
            dimension11.DataMember = "Employee"
            measure12.DataMember = "ResolvedTime"
            measure12.SummaryType = DevExpress.DashboardCommon.SummaryType.Average
            dimension11.SortByMeasure = measure12
            Me.chartAvgResponseTimeByPlatform.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension10, dimension11})
            Me.chartAvgResponseTimeByPlatform.AxisX.TitleVisible = False
            Me.chartAvgResponseTimeByPlatform.ComponentName = "chartAvgResponseTimeByPlatform"
            dimension12.DataMember = "IssueType"
            measure13.DataMember = "IssueTypeIndex"
            measure13.SummaryType = DevExpress.DashboardCommon.SummaryType.Min
            dimension12.SortByMeasure = measure13
            Me.chartAvgResponseTimeByPlatform.DataItemRepository.Clear()
            Me.chartAvgResponseTimeByPlatform.DataItemRepository.Add(measure12, "DataItem1")
            Me.chartAvgResponseTimeByPlatform.DataItemRepository.Add(dimension12, "DataItem3")
            Me.chartAvgResponseTimeByPlatform.DataItemRepository.Add(dimension10, "DataItem2")
            Me.chartAvgResponseTimeByPlatform.DataItemRepository.Add(measure13, "DataItem0")
            Me.chartAvgResponseTimeByPlatform.DataItemRepository.Add(dimension11, "DataItem5")
            Me.chartAvgResponseTimeByPlatform.DataSource = Me.dsCustomerSupport
            Me.chartAvgResponseTimeByPlatform.HiddenMeasures.AddRange(New DevExpress.DashboardCommon.Measure() {measure13})
            Me.chartAvgResponseTimeByPlatform.InteractivityOptions.IgnoreMasterFilters = False
            Me.chartAvgResponseTimeByPlatform.InteractivityOptions.IsDrillDownEnabled = True
            Me.chartAvgResponseTimeByPlatform.Legend.Visible = False
            Me.chartAvgResponseTimeByPlatform.Name = "Average Response Time by Platform / Employee"
            chartPane4.Name = "Pane 1"
            chartPane4.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane4.PrimaryAxisY.ShowGridLines = True
            chartPane4.PrimaryAxisY.Title = "Response Time, Hours"
            chartPane4.PrimaryAxisY.TitleVisible = True
            chartPane4.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane4.SecondaryAxisY.ShowGridLines = False
            chartPane4.SecondaryAxisY.TitleVisible = True
            simpleSeries6.Name = "ResolvedTime (Average)"
            simpleSeries6.AddDataItem("Value", measure12)
            chartPane4.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries6})
            Me.chartAvgResponseTimeByPlatform.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane4})
            Me.chartAvgResponseTimeByPlatform.SeriesDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension12})
            Me.chartAvgResponseTimeByPlatform.ShowCaption = True
            ' 
            ' CustomerSupport
            ' 
            colorSchemeEntry5.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-3124640))
            colorSchemeEntry5.DataSource = Me.dsCustomerSupport
            colorSchemeEntry5.DimensionKeys.AddRange(New DevExpress.DashboardCommon.ColorSchemeDimensionKey() {New DevExpress.DashboardCommon.ColorSchemeDimensionKey(New DevExpress.DashboardCommon.DimensionDefinition("IssueType"), "Critical")})
            colorSchemeEntry6.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-16287))
            colorSchemeEntry6.DataSource = Me.dsCustomerSupport
            colorSchemeEntry6.DimensionKeys.AddRange(New DevExpress.DashboardCommon.ColorSchemeDimensionKey() {New DevExpress.DashboardCommon.ColorSchemeDimensionKey(New DevExpress.DashboardCommon.DimensionDefinition("IssueType"), "Urgent")})
            colorSchemeEntry7.ColorDefinition = New DevExpress.DashboardCommon.ColorDefinition(System.Drawing.Color.FromArgb(-2890245))
            colorSchemeEntry7.DataSource = Me.dsCustomerSupport
            colorSchemeEntry7.DimensionKeys.AddRange(New DevExpress.DashboardCommon.ColorSchemeDimensionKey() {New DevExpress.DashboardCommon.ColorSchemeDimensionKey(New DevExpress.DashboardCommon.DimensionDefinition("IssueType"), "Normal")})
            Me.ColorScheme.AddRange(New DevExpress.DashboardCommon.ColorSchemeEntry() {colorSchemeEntry5, colorSchemeEntry6, colorSchemeEntry7})
            Me.CustomProperties.SetValue("Description", resources.GetString("$this.CustomProperties"))
            Me.CustomProperties.SetValue("Links", resources.GetString("$this.CustomProperties1"))
            Me.DataSources.AddRange(New DevExpress.DashboardCommon.IDashboardDataSource() {Me.dsCustomerSupport})
            Me.Groups.AddRange(New DevExpress.DashboardCommon.DashboardItemGroup() {Me.groupDashboardItem2})
            Me.Items.AddRange(New DevExpress.DashboardCommon.DashboardItem() {Me.chartProcessedIssuesByPlatform, Me.dateFilterDashboardItem1, Me.chartAvgResponseTimeByPlatform, Me.chartOpenedIssuesByMonth, Me.chartAvgResponseTimeByMonth, Me.textBoxDashboardItem1})
            dashboardLayoutItem1.DashboardItem = Me.chartOpenedIssuesByMonth
            dashboardLayoutItem1.Weight = 42.544731610337969R
            dashboardLayoutItem2.DashboardItem = Me.chartAvgResponseTimeByMonth
            dashboardLayoutItem2.Weight = 42.544731610337969R
            dashboardLayoutGroup3.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem1, dashboardLayoutItem2})
            dashboardLayoutGroup3.DashboardItem = Nothing
            dashboardLayoutGroup3.Weight = 42.544731610337969R
            dashboardLayoutItem3.DashboardItem = Me.textBoxDashboardItem1
            dashboardLayoutItem3.Weight = 15.598886771243718R
            dashboardLayoutItem4.DashboardItem = Me.dateFilterDashboardItem1
            dashboardLayoutItem4.Weight = 44.996948765244568R
            dashboardLayoutGroup6.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem3, dashboardLayoutItem4})
            dashboardLayoutGroup6.DashboardItem = Nothing
            dashboardLayoutGroup6.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutGroup6.Weight = 23.829572168641278R
            dashboardLayoutGroup5.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup6})
            dashboardLayoutGroup5.DashboardItem = Me.groupDashboardItem2
            dashboardLayoutGroup5.Weight = 37.1965411644096R
            dashboardLayoutItem5.DashboardItem = Me.chartProcessedIssuesByPlatform
            dashboardLayoutItem5.Weight = 55.27662236741017R
            dashboardLayoutItem6.DashboardItem = Me.chartAvgResponseTimeByPlatform
            dashboardLayoutItem6.Weight = 70.518851781450223R
            dashboardLayoutGroup4.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup5, dashboardLayoutItem5, dashboardLayoutItem6})
            dashboardLayoutGroup4.DashboardItem = Nothing
            dashboardLayoutGroup4.Weight = 57.455268389662031R
            dashboardLayoutGroup2.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup3, dashboardLayoutGroup4})
            dashboardLayoutGroup2.DashboardItem = Nothing
            dashboardLayoutGroup2.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutGroup2.Weight = 85.544217687074834R
            dashboardLayoutGroup1.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup2})
            dashboardLayoutGroup1.DashboardItem = Nothing
            dashboardLayoutGroup1.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            Me.LayoutRoot = dashboardLayoutGroup1
            Me.Title.Alignment = DevExpress.DashboardCommon.DashboardTitleAlignment.Left
            Me.Title.Text = "Customer Support"
            CType((Me.dsCustomerSupport), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartOpenedIssuesByMonth), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartAvgResponseTimeByMonth), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure6), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure7), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure8), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.textBoxDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.groupDashboardItem2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure9), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.dateFilterDashboardItem1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure10), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension7), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension8), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure11), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension9), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartProcessedIssuesByPlatform), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension10), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure12), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension11), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure13), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension12), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.chartAvgResponseTimeByPlatform), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me), System.ComponentModel.ISupportInitialize).EndInit()
        End Sub

#End Region
        Private chartProcessedIssuesByPlatform As DevExpress.DashboardCommon.ChartDashboardItem

        Private dsCustomerSupport As DevExpress.DashboardCommon.DashboardObjectDataSource

        Private dateFilterDashboardItem1 As DevExpress.DashboardCommon.DateFilterDashboardItem

        Private groupDashboardItem2 As DevExpress.DashboardCommon.DashboardItemGroup

        Private chartAvgResponseTimeByPlatform As DevExpress.DashboardCommon.ChartDashboardItem

        Private chartOpenedIssuesByMonth As DevExpress.DashboardCommon.ChartDashboardItem

        Private chartAvgResponseTimeByMonth As DevExpress.DashboardCommon.ChartDashboardItem

        Private textBoxDashboardItem1 As DevExpress.DashboardCommon.TextBoxDashboardItem
    End Class
End Namespace
