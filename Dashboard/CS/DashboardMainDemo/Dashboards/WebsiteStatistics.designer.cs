namespace DashboardMainDemo.Dashboards {
    partial class WebsiteStatistics {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {            
            DevExpress.DashboardCommon.CalculatedField calculatedField1 = new DevExpress.DashboardCommon.CalculatedField();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WebsiteStatistics));
            DevExpress.DashboardCommon.Dimension dimension1 = new DevExpress.DashboardCommon.Dimension();
            DevExpress.DashboardCommon.Dimension dimension2 = new DevExpress.DashboardCommon.Dimension();
            DevExpress.DashboardCommon.Dimension dimension3 = new DevExpress.DashboardCommon.Dimension();
            DevExpress.DashboardCommon.Dimension dimension4 = new DevExpress.DashboardCommon.Dimension();
            DevExpress.DashboardCommon.Measure measure1 = new DevExpress.DashboardCommon.Measure();
            DevExpress.DashboardCommon.ChartPane chartPane1 = new DevExpress.DashboardCommon.ChartPane();
            DevExpress.DashboardCommon.SimpleSeries simpleSeries1 = new DevExpress.DashboardCommon.SimpleSeries();
            DevExpress.DashboardCommon.Dimension dimension5 = new DevExpress.DashboardCommon.Dimension();
            DevExpress.DashboardCommon.Dimension dimension6 = new DevExpress.DashboardCommon.Dimension();
            DevExpress.DashboardCommon.Measure measure2 = new DevExpress.DashboardCommon.Measure();
            DevExpress.DashboardCommon.ChartPane chartPane2 = new DevExpress.DashboardCommon.ChartPane();
            DevExpress.DashboardCommon.SimpleSeries simpleSeries2 = new DevExpress.DashboardCommon.SimpleSeries();
            DevExpress.DashboardCommon.DashboardLayoutGroup dashboardLayoutGroup1 = new DevExpress.DashboardCommon.DashboardLayoutGroup();
            DevExpress.DashboardCommon.DashboardLayoutGroup dashboardLayoutGroup2 = new DevExpress.DashboardCommon.DashboardLayoutGroup();
            DevExpress.DashboardCommon.DashboardLayoutItem dashboardLayoutItem1 = new DevExpress.DashboardCommon.DashboardLayoutItem();
            DevExpress.DashboardCommon.DashboardLayoutItem dashboardLayoutItem2 = new DevExpress.DashboardCommon.DashboardLayoutItem();
            DevExpress.DashboardCommon.DashboardLayoutGroup dashboardLayoutGroup3 = new DevExpress.DashboardCommon.DashboardLayoutGroup();
            DevExpress.DashboardCommon.DashboardLayoutItem dashboardLayoutItem3 = new DevExpress.DashboardCommon.DashboardLayoutItem();
            DevExpress.DashboardCommon.DashboardLayoutItem dashboardLayoutItem4 = new DevExpress.DashboardCommon.DashboardLayoutItem();
            this.siteVisitosDataSource = new DevExpress.DashboardCommon.DashboardObjectDataSource();
            this.trafficSourceFilter = new DevExpress.DashboardCommon.TreeViewDashboardItem();
            this.trafficSourceGroup = new DevExpress.DashboardCommon.DashboardItemGroup();
            this.trafficSourceChart = new DevExpress.DashboardCommon.ChartDashboardItem();
            this.browsersFilter = new DevExpress.DashboardCommon.TreeViewDashboardItem();
            this.browsersGroup = new DevExpress.DashboardCommon.DashboardItemGroup();
            this.browsersChart = new DevExpress.DashboardCommon.ChartDashboardItem();
            ((System.ComponentModel.ISupportInitialize)(this.siteVisitosDataSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trafficSourceFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dimension1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dimension2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trafficSourceGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trafficSourceChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dimension3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dimension4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(measure1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.browsersFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dimension5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.browsersGroup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.browsersChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(dimension6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(measure2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // siteVisitosDataSource
            // 
            calculatedField1.Expression = "[Browser] + \' \' + [BrowserDetails]";
            calculatedField1.Name = "BrowserName";
            this.siteVisitosDataSource.CalculatedFields.AddRange(new DevExpress.DashboardCommon.CalculatedField[] {
            calculatedField1});
            this.siteVisitosDataSource.ComponentName = "siteVisitosDataSource";
            this.siteVisitosDataSource.DataMember = "Data";
            this.siteVisitosDataSource.DataSchema = resources.GetString("siteVisitosDataSource.DataSchema");
            this.siteVisitosDataSource.Name = "Site Visitors";
            // 
            // trafficSourceFilter
            // 
            this.trafficSourceFilter.AutoExpandNodes = true;
            this.trafficSourceFilter.ComponentName = "trafficSourceFilter";
            dimension1.DataMember = "TrafficSource";
            dimension2.DataMember = "TrafficSourceDetails";
            this.trafficSourceFilter.DataItemRepository.Clear();
            this.trafficSourceFilter.DataItemRepository.Add(dimension1, "DataItem0");
            this.trafficSourceFilter.DataItemRepository.Add(dimension2, "DataItem1");
            this.trafficSourceFilter.DataSource = this.siteVisitosDataSource;
            this.trafficSourceFilter.FilterDimensions.AddRange(new DevExpress.DashboardCommon.Dimension[] {
            dimension1,
            dimension2});
            this.trafficSourceFilter.InteractivityOptions.IgnoreMasterFilters = true;
            this.trafficSourceFilter.Name = "Traffic Source";
            this.trafficSourceFilter.ParentContainer = this.trafficSourceGroup;
            this.trafficSourceFilter.ShowCaption = true;
            // 
            // trafficSourceGroup
            // 
            this.trafficSourceGroup.ComponentName = "trafficSourceGroup";
            this.trafficSourceGroup.InteractivityOptions.IgnoreMasterFilters = false;
            this.trafficSourceGroup.InteractivityOptions.IsMasterFilter = false;
            this.trafficSourceGroup.Name = " Traffic Sources Overview";
            this.trafficSourceGroup.ShowCaption = false;
            // 
            // trafficSourceChart
            // 
            dimension3.DataMember = "Date";
            dimension3.DateTimeGroupInterval = DevExpress.DashboardCommon.DateTimeGroupInterval.MonthYear;
            this.trafficSourceChart.Arguments.AddRange(new DevExpress.DashboardCommon.Dimension[] {
            dimension3});
            this.trafficSourceChart.AxisX.TitleVisible = false;
            this.trafficSourceChart.ComponentName = "trafficSourceChart";
            dimension4.DataMember = "TrafficSource";
            measure1.DataMember = "Count";
            measure1.Name = "Users Count";
            this.trafficSourceChart.DataItemRepository.Clear();
            this.trafficSourceChart.DataItemRepository.Add(dimension4, "DataItem1");
            this.trafficSourceChart.DataItemRepository.Add(dimension3, "DataItem0");
            this.trafficSourceChart.DataItemRepository.Add(measure1, "DataItem2");
            this.trafficSourceChart.DataSource = this.siteVisitosDataSource;
            this.trafficSourceChart.InteractivityOptions.IgnoreMasterFilters = false;
            this.trafficSourceChart.Name = "Visitors";
            chartPane1.Name = "Pane 1";
            chartPane1.PrimaryAxisY.AlwaysShowZeroLevel = true;
            chartPane1.PrimaryAxisY.ShowGridLines = true;
            chartPane1.PrimaryAxisY.TitleVisible = false;
            chartPane1.SecondaryAxisY.AlwaysShowZeroLevel = true;
            chartPane1.SecondaryAxisY.ShowGridLines = false;
            chartPane1.SecondaryAxisY.TitleVisible = true;
            simpleSeries1.SeriesType = DevExpress.DashboardCommon.SimpleSeriesType.StackedSplineArea;
            simpleSeries1.AddDataItem("Value", measure1);
            chartPane1.Series.AddRange(new DevExpress.DashboardCommon.ChartSeries[] {
            simpleSeries1});
            this.trafficSourceChart.Panes.AddRange(new DevExpress.DashboardCommon.ChartPane[] {
            chartPane1});
            this.trafficSourceChart.ParentContainer = this.trafficSourceGroup;
            this.trafficSourceChart.SeriesDimensions.AddRange(new DevExpress.DashboardCommon.Dimension[] {
            dimension4});
            this.trafficSourceChart.ShowCaption = true;
            // 
            // browsersFilter
            // 
            this.browsersFilter.ComponentName = "browsersFilter";
            dimension5.DataMember = "Browser";
            this.browsersFilter.DataItemRepository.Clear();
            this.browsersFilter.DataItemRepository.Add(dimension5, "DataItem0");
            this.browsersFilter.DataSource = this.siteVisitosDataSource;
            this.browsersFilter.FilterDimensions.AddRange(new DevExpress.DashboardCommon.Dimension[] {
            dimension5});
            this.browsersFilter.InteractivityOptions.IgnoreMasterFilters = true;
            this.browsersFilter.Name = "Browser";
            this.browsersFilter.ParentContainer = this.browsersGroup;
            this.browsersFilter.ShowCaption = true;
            // 
            // browsersGroup
            // 
            this.browsersGroup.ComponentName = "browsersGroup";
            this.browsersGroup.InteractivityOptions.IgnoreMasterFilters = true;
            this.browsersGroup.InteractivityOptions.IsMasterFilter = false;
            this.browsersGroup.Name = "Browser statistics";
            this.browsersGroup.ShowCaption = false;
            // 
            // browsersChart
            // 
            dimension6.ColoringMode = DevExpress.DashboardCommon.ColoringMode.Hue;
            dimension6.DataMember = "BrowserName";
            this.browsersChart.Arguments.AddRange(new DevExpress.DashboardCommon.Dimension[] {
            dimension6});
            this.browsersChart.AxisX.TitleVisible = false;
            this.browsersChart.ComponentName = "browsersChart";
            measure2.DataMember = "Count";
            measure2.Name = "Users Count";
            this.browsersChart.DataItemRepository.Clear();
            this.browsersChart.DataItemRepository.Add(measure2, "DataItem2");
            this.browsersChart.DataItemRepository.Add(dimension6, "DataItem0");
            this.browsersChart.DataSource = this.siteVisitosDataSource;
            this.browsersChart.InteractivityOptions.IgnoreMasterFilters = false;
            this.browsersChart.Legend.Visible = false;
            this.browsersChart.Name = "Browser Usage";
            chartPane2.Name = "Pane 1";
            chartPane2.PrimaryAxisY.AlwaysShowZeroLevel = true;
            chartPane2.PrimaryAxisY.ShowGridLines = true;
            chartPane2.PrimaryAxisY.TitleVisible = false;
            chartPane2.SecondaryAxisY.AlwaysShowZeroLevel = true;
            chartPane2.SecondaryAxisY.ShowGridLines = false;
            chartPane2.SecondaryAxisY.TitleVisible = true;
            simpleSeries2.AddDataItem("Value", measure2);
            chartPane2.Series.AddRange(new DevExpress.DashboardCommon.ChartSeries[] {
            simpleSeries2});
            this.browsersChart.Panes.AddRange(new DevExpress.DashboardCommon.ChartPane[] {
            chartPane2});
            this.browsersChart.ParentContainer = this.browsersGroup;
            this.browsersChart.Rotated = true;
            this.browsersChart.ShowCaption = true;
            // 
            // WebsiteStatistics
            // 
            this.DataSources.AddRange(new DevExpress.DashboardCommon.IDashboardDataSource[] {
            this.siteVisitosDataSource});
            this.Groups.AddRange(new DevExpress.DashboardCommon.DashboardItemGroup[] {
            this.browsersGroup,
            this.trafficSourceGroup});
            this.Items.AddRange(new DevExpress.DashboardCommon.DashboardItem[] {
            this.trafficSourceChart,
            this.trafficSourceFilter,
            this.browsersFilter,
            this.browsersChart});
            dashboardLayoutItem1.DashboardItem = this.trafficSourceFilter;
            dashboardLayoutItem1.Weight = 18.921389396709323D;
            dashboardLayoutItem2.DashboardItem = this.trafficSourceChart;
            dashboardLayoutItem2.Weight = 81.07861060329067D;
            dashboardLayoutGroup2.ChildNodes.AddRange(new DevExpress.DashboardCommon.DashboardLayoutNode[] {
            dashboardLayoutItem1,
            dashboardLayoutItem2});
            dashboardLayoutGroup2.DashboardItem = this.trafficSourceGroup;
            dashboardLayoutGroup2.Weight = 57.8125D;
            dashboardLayoutItem3.DashboardItem = this.browsersFilter;
            dashboardLayoutItem3.Weight = 18.921389396709323D;
            dashboardLayoutItem4.DashboardItem = this.browsersChart;
            dashboardLayoutItem4.Weight = 81.07861060329067D;
            dashboardLayoutGroup3.ChildNodes.AddRange(new DevExpress.DashboardCommon.DashboardLayoutNode[] {
            dashboardLayoutItem3,
            dashboardLayoutItem4});
            dashboardLayoutGroup3.DashboardItem = this.browsersGroup;
            dashboardLayoutGroup3.Weight = 42.1875D;
            dashboardLayoutGroup1.ChildNodes.AddRange(new DevExpress.DashboardCommon.DashboardLayoutNode[] {
            dashboardLayoutGroup2,
            dashboardLayoutGroup3});
            dashboardLayoutGroup1.DashboardItem = null;
            dashboardLayoutGroup1.Orientation = DevExpress.DashboardCommon.DashboardLayoutGroupOrientation.Vertical;
            dashboardLayoutGroup1.Weight = 100D;
            this.LayoutRoot = dashboardLayoutGroup1;
            this.Title.Alignment = DevExpress.DashboardCommon.DashboardTitleAlignment.Left;
            this.Title.Text = "Website Statistics";
            ((System.ComponentModel.ISupportInitialize)(this.siteVisitosDataSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dimension1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dimension2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trafficSourceFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trafficSourceGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dimension3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dimension4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(measure1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trafficSourceChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dimension5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.browsersFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.browsersGroup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(dimension6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(measure2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.browsersChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.DashboardCommon.ChartDashboardItem trafficSourceChart;
        private DevExpress.DashboardCommon.DashboardItemGroup trafficSourceGroup;
        private DevExpress.DashboardCommon.TreeViewDashboardItem trafficSourceFilter;
        private DevExpress.DashboardCommon.TreeViewDashboardItem browsersFilter;
        private DevExpress.DashboardCommon.DashboardItemGroup browsersGroup;
        private DevExpress.DashboardCommon.ChartDashboardItem browsersChart;
        private DevExpress.DashboardCommon.DashboardObjectDataSource siteVisitosDataSource;
    }
}
