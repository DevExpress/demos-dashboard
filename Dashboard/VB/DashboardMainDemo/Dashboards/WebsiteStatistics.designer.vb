Namespace DashboardMainDemo.Dashboards

    Partial Class WebsiteStatistics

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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DashboardMainDemo.Dashboards.WebsiteStatistics))
            Dim dimension1 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension2 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension3 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension4 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure1 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartPane1 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries1 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim dimension5 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim dimension6 As DevExpress.DashboardCommon.Dimension = New DevExpress.DashboardCommon.Dimension()
            Dim measure2 As DevExpress.DashboardCommon.Measure = New DevExpress.DashboardCommon.Measure()
            Dim chartPane2 As DevExpress.DashboardCommon.ChartPane = New DevExpress.DashboardCommon.ChartPane()
            Dim simpleSeries2 As DevExpress.DashboardCommon.SimpleSeries = New DevExpress.DashboardCommon.SimpleSeries()
            Dim dashboardLayoutGroup1 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutGroup2 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem1 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem2 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutGroup3 As DevExpress.DashboardCommon.DashboardLayoutGroup = New DevExpress.DashboardCommon.DashboardLayoutGroup()
            Dim dashboardLayoutItem3 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Dim dashboardLayoutItem4 As DevExpress.DashboardCommon.DashboardLayoutItem = New DevExpress.DashboardCommon.DashboardLayoutItem()
            Me.siteVisitosDataSource = New DevExpress.DashboardCommon.DashboardObjectDataSource()
            Me.trafficSourceFilter = New DevExpress.DashboardCommon.TreeViewDashboardItem()
            Me.trafficSourceGroup = New DevExpress.DashboardCommon.DashboardItemGroup()
            Me.trafficSourceChart = New DevExpress.DashboardCommon.ChartDashboardItem()
            Me.browsersFilter = New DevExpress.DashboardCommon.TreeViewDashboardItem()
            Me.browsersGroup = New DevExpress.DashboardCommon.DashboardItemGroup()
            Me.browsersChart = New DevExpress.DashboardCommon.ChartDashboardItem()
            CType((Me.siteVisitosDataSource), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.trafficSourceFilter), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.trafficSourceGroup), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.trafficSourceChart), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.browsersFilter), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.browsersGroup), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.browsersChart), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me), System.ComponentModel.ISupportInitialize).BeginInit()
            ' 
            ' siteVisitosDataSource
            ' 
            calculatedField1.Expression = "[Browser] + ' ' + [BrowserDetails]"
            calculatedField1.Name = "BrowserName"
            Me.siteVisitosDataSource.CalculatedFields.AddRange(New DevExpress.DashboardCommon.CalculatedField() {calculatedField1})
            Me.siteVisitosDataSource.ComponentName = "siteVisitosDataSource"
            Me.siteVisitosDataSource.DataMember = "Data"
            Me.siteVisitosDataSource.DataSchema = resources.GetString("siteVisitosDataSource.DataSchema")
            Me.siteVisitosDataSource.Name = "Site Visitors"
            ' 
            ' trafficSourceFilter
            ' 
            Me.trafficSourceFilter.AutoExpandNodes = True
            Me.trafficSourceFilter.ComponentName = "trafficSourceFilter"
            dimension1.DataMember = "TrafficSource"
            dimension2.DataMember = "TrafficSourceDetails"
            Me.trafficSourceFilter.DataItemRepository.Clear()
            Me.trafficSourceFilter.DataItemRepository.Add(dimension1, "DataItem0")
            Me.trafficSourceFilter.DataItemRepository.Add(dimension2, "DataItem1")
            Me.trafficSourceFilter.DataSource = Me.siteVisitosDataSource
            Me.trafficSourceFilter.FilterDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension1, dimension2})
            Me.trafficSourceFilter.InteractivityOptions.IgnoreMasterFilters = True
            Me.trafficSourceFilter.Name = "Traffic Source"
            Me.trafficSourceFilter.ParentContainer = Me.trafficSourceGroup
            Me.trafficSourceFilter.ShowCaption = True
            ' 
            ' trafficSourceGroup
            ' 
            Me.trafficSourceGroup.ComponentName = "trafficSourceGroup"
            Me.trafficSourceGroup.InteractivityOptions.IgnoreMasterFilters = False
            Me.trafficSourceGroup.InteractivityOptions.IsMasterFilter = False
            Me.trafficSourceGroup.Name = " Traffic Sources Overview"
            Me.trafficSourceGroup.ShowCaption = False
            ' 
            ' trafficSourceChart
            ' 
            dimension3.DataMember = "Date"
            dimension3.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.MonthYear
            Me.trafficSourceChart.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension3})
            Me.trafficSourceChart.AxisX.TitleVisible = False
            Me.trafficSourceChart.ComponentName = "trafficSourceChart"
            dimension4.DataMember = "TrafficSource"
            measure1.DataMember = "Count"
            measure1.Name = "Users Count"
            Me.trafficSourceChart.DataItemRepository.Clear()
            Me.trafficSourceChart.DataItemRepository.Add(dimension4, "DataItem1")
            Me.trafficSourceChart.DataItemRepository.Add(dimension3, "DataItem0")
            Me.trafficSourceChart.DataItemRepository.Add(measure1, "DataItem2")
            Me.trafficSourceChart.DataSource = Me.siteVisitosDataSource
            Me.trafficSourceChart.InteractivityOptions.IgnoreMasterFilters = False
            Me.trafficSourceChart.Name = "Visitors"
            chartPane1.Name = "Pane 1"
            chartPane1.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.PrimaryAxisY.ShowGridLines = True
            chartPane1.PrimaryAxisY.TitleVisible = False
            chartPane1.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane1.SecondaryAxisY.ShowGridLines = False
            chartPane1.SecondaryAxisY.TitleVisible = True
            simpleSeries1.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.StackedSplineArea
            simpleSeries1.AddDataItem("Value", measure1)
            chartPane1.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries1})
            Me.trafficSourceChart.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane1})
            Me.trafficSourceChart.ParentContainer = Me.trafficSourceGroup
            Me.trafficSourceChart.SeriesDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension4})
            Me.trafficSourceChart.ShowCaption = True
            ' 
            ' browsersFilter
            ' 
            Me.browsersFilter.ComponentName = "browsersFilter"
            dimension5.DataMember = "Browser"
            Me.browsersFilter.DataItemRepository.Clear()
            Me.browsersFilter.DataItemRepository.Add(dimension5, "DataItem0")
            Me.browsersFilter.DataSource = Me.siteVisitosDataSource
            Me.browsersFilter.FilterDimensions.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension5})
            Me.browsersFilter.InteractivityOptions.IgnoreMasterFilters = True
            Me.browsersFilter.Name = "Browser"
            Me.browsersFilter.ParentContainer = Me.browsersGroup
            Me.browsersFilter.ShowCaption = True
            ' 
            ' browsersGroup
            ' 
            Me.browsersGroup.ComponentName = "browsersGroup"
            Me.browsersGroup.InteractivityOptions.IgnoreMasterFilters = True
            Me.browsersGroup.InteractivityOptions.IsMasterFilter = False
            Me.browsersGroup.Name = "Browser statistics"
            Me.browsersGroup.ShowCaption = False
            ' 
            ' browsersChart
            ' 
            dimension6.ColoringMode = DevExpress.DashboardCommon.ColoringMode.Hue
            dimension6.DataMember = "BrowserName"
            Me.browsersChart.Arguments.AddRange(New DevExpress.DashboardCommon.Dimension() {dimension6})
            Me.browsersChart.AxisX.TitleVisible = False
            Me.browsersChart.ComponentName = "browsersChart"
            measure2.DataMember = "Count"
            measure2.Name = "Users Count"
            Me.browsersChart.DataItemRepository.Clear()
            Me.browsersChart.DataItemRepository.Add(measure2, "DataItem2")
            Me.browsersChart.DataItemRepository.Add(dimension6, "DataItem0")
            Me.browsersChart.DataSource = Me.siteVisitosDataSource
            Me.browsersChart.InteractivityOptions.IgnoreMasterFilters = False
            Me.browsersChart.Legend.Visible = False
            Me.browsersChart.Name = "Browser Usage"
            chartPane2.Name = "Pane 1"
            chartPane2.PrimaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.PrimaryAxisY.ShowGridLines = True
            chartPane2.PrimaryAxisY.TitleVisible = False
            chartPane2.SecondaryAxisY.AlwaysShowZeroLevel = True
            chartPane2.SecondaryAxisY.ShowGridLines = False
            chartPane2.SecondaryAxisY.TitleVisible = True
            simpleSeries2.AddDataItem("Value", measure2)
            chartPane2.Series.AddRange(New DevExpress.DashboardCommon.ChartSeries() {simpleSeries2})
            Me.browsersChart.Panes.AddRange(New DevExpress.DashboardCommon.ChartPane() {chartPane2})
            Me.browsersChart.ParentContainer = Me.browsersGroup
            Me.browsersChart.Rotated = True
            Me.browsersChart.ShowCaption = True
            ' 
            ' WebsiteStatistics
            ' 
            Me.DataSources.AddRange(New DevExpress.DashboardCommon.IDashboardDataSource() {Me.siteVisitosDataSource})
            Me.Groups.AddRange(New DevExpress.DashboardCommon.DashboardItemGroup() {Me.browsersGroup, Me.trafficSourceGroup})
            Me.Items.AddRange(New DevExpress.DashboardCommon.DashboardItem() {Me.trafficSourceChart, Me.trafficSourceFilter, Me.browsersFilter, Me.browsersChart})
            dashboardLayoutItem1.DashboardItem = Me.trafficSourceFilter
            dashboardLayoutItem1.Weight = 18.921389396709323R
            dashboardLayoutItem2.DashboardItem = Me.trafficSourceChart
            dashboardLayoutItem2.Weight = 81.07861060329067R
            dashboardLayoutGroup2.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem1, dashboardLayoutItem2})
            dashboardLayoutGroup2.DashboardItem = Me.trafficSourceGroup
            dashboardLayoutGroup2.Weight = 57.8125R
            dashboardLayoutItem3.DashboardItem = Me.browsersFilter
            dashboardLayoutItem3.Weight = 18.921389396709323R
            dashboardLayoutItem4.DashboardItem = Me.browsersChart
            dashboardLayoutItem4.Weight = 81.07861060329067R
            dashboardLayoutGroup3.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutItem3, dashboardLayoutItem4})
            dashboardLayoutGroup3.DashboardItem = Me.browsersGroup
            dashboardLayoutGroup3.Weight = 42.1875R
            dashboardLayoutGroup1.ChildNodes.AddRange(New DevExpress.DashboardCommon.DashboardLayoutNode() {dashboardLayoutGroup2, dashboardLayoutGroup3})
            dashboardLayoutGroup1.DashboardItem = Nothing
            dashboardLayoutGroup1.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical
            dashboardLayoutGroup1.Weight = 100R
            Me.LayoutRoot = dashboardLayoutGroup1
            Me.Title.Alignment = DevExpress.DashboardCommon.DashboardTitleAlignment.Left
            Me.Title.Text = "Website Statistics"
            CType((Me.siteVisitosDataSource), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.trafficSourceFilter), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.trafficSourceGroup), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension3), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension4), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure1), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.trafficSourceChart), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension5), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.browsersFilter), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.browsersGroup), System.ComponentModel.ISupportInitialize).EndInit()
            CType((dimension6), System.ComponentModel.ISupportInitialize).EndInit()
            CType((measure2), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.browsersChart), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me), System.ComponentModel.ISupportInitialize).EndInit()
        End Sub

#End Region
        Private trafficSourceChart As DevExpress.DashboardCommon.ChartDashboardItem

        Private trafficSourceGroup As DevExpress.DashboardCommon.DashboardItemGroup

        Private trafficSourceFilter As DevExpress.DashboardCommon.TreeViewDashboardItem

        Private browsersFilter As DevExpress.DashboardCommon.TreeViewDashboardItem

        Private browsersGroup As DevExpress.DashboardCommon.DashboardItemGroup

        Private browsersChart As DevExpress.DashboardCommon.ChartDashboardItem

        Private siteVisitosDataSource As DevExpress.DashboardCommon.DashboardObjectDataSource
    End Class
End Namespace
