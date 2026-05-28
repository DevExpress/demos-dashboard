using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows.Forms;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;

namespace DashboardMainDemo.DesignerExtensionModules {
    public class ChartSeriesLineTypeModule : IExtensionModule {
        #region Helpers
        public class SeriesLineStyle {
            [Display(Order = -1)]
            public string Id { get; set; }
            [Editable(false)]
            public string Series { get; set; }
            public DashStyle Style { get; set; }

            public SeriesLineStyle(string id, DashStyle dashStyle, string seriesName) {
                Id = id;
                Style = dashStyle;
                Series = seriesName;
            }
        }
        public class SeriesSelectorControl : XtraUserControl {
            public SeriesSelectorControl() {
                Width = 400;
                Height = 200;
                AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                AutoScaleMode = AutoScaleMode.Font;
                Dock = DockStyle.Top;
            }
            public SeriesSelectorControl(BindingList<SeriesLineStyle> seriesLine) : this() {
                SetUpGrid(seriesLine);
            }
            void SetUpGrid(BindingList<SeriesLineStyle> chartControlSeriesNames) {
                GridControl gridControl = new GridControl();
                gridControl.DataSource = chartControlSeriesNames;
                gridControl.Dock = DockStyle.Fill;
                Controls.Add(gridControl);

                gridControl.ForceInitialize();
                GridView gridView = gridControl.MainView as GridView;
                DevExpress.XtraGrid.Columns.GridColumn styleColumn = gridView.Columns["Style"];
                styleColumn.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                RepositoryItemComboBox lineStyleEditor = new RepositoryItemComboBox();
                lineStyleEditor.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
                DashStyle[] targetStyles = new DashStyle[] {
                    DashStyle.Solid,
                    DashStyle.Dash,
                    DashStyle.Dot,
                    DashStyle.DashDot,
                    DashStyle.DashDotDot };
                lineStyleEditor.Items.AddRange(targetStyles);
                styleColumn.ColumnEdit = lineStyleEditor;
            }
        }

        static IEnumerable<SimpleSeries> GetAllTargetChartSeries(ChartDashboardItem chartItem) {
            SimpleSeriesType[] supportedTypes = new SimpleSeriesType[] {
                SimpleSeriesType.Line,
                SimpleSeriesType.StackedLine,
                SimpleSeriesType.FullStackedLine,
                SimpleSeriesType.StepLine,
                SimpleSeriesType.Spline
            };
            return chartItem.Panes.SelectMany(p => p.Series).OfType<SimpleSeries>().Where(series => supportedTypes.Contains(series.SeriesType));
        }
        #endregion

        #region Common part
        readonly string PropertyName = "DashStyleProperty";
        DashboardDesigner designer;
        BarItem barItem;
        Dashboard Dashboard { get { return dashboardControl.Dashboard; } }
        IDashboardControl dashboardControl;

        void AttachDashboardControl(IDashboardControl dashboardControl) {
            if(dashboardControl != null) {
                this.dashboardControl = dashboardControl;
                this.dashboardControl.DashboardItemControlUpdated += OnDashboardItemControlUpdated;
                this.dashboardControl.CustomExport += OnCustomExport;
            }
        }
        void DetachDashboardControl() {
            if(dashboardControl != null) {
                dashboardControl.DashboardItemControlUpdated -= OnDashboardItemControlUpdated;
                dashboardControl.CustomExport -= OnCustomExport;
                dashboardControl = null;
            }
        }
        void OnDashboardItemControlUpdated(object sender, DashboardItemControlEventArgs e) {
            ChartDashboardItem chartItem = Dashboard.Items[e.DashboardItemName] as ChartDashboardItem;
            if(chartItem != null)
                UpdateChart(chartItem, e.ChartContext);
        }
        void OnCustomExport(object sender, CustomExportEventArgs e) {
            foreach(KeyValuePair<string, XRControl> keyValue in e.GetPrintableControls()) {
                if(keyValue.Value is XRChart) {
                    ChartContext chartContext = e.GetChartContext(keyValue.Key);
                    ChartDashboardItem chartItem = Dashboard.Items[keyValue.Key] as ChartDashboardItem;
                    UpdateChart(chartItem, chartContext);
                }
            }
        }
        void UpdateChart(ChartDashboardItem chartItem, ChartContext context) {
            foreach(SimpleSeries series in GetAllTargetChartSeries(chartItem).Where(s => s.CustomProperties[PropertyName] != null)) {
                string customPropertyValue = series.CustomProperties[PropertyName];
                DashStyle dashStyle;
                if(Enum.TryParse(customPropertyValue, true, out dashStyle)) {
                    foreach(Series chartSeries in context.GetControlSeries(series)) {
                        LineSeriesView view = chartSeries.View as LineSeriesView;
                        if(view != null)
                            view.LineStyle.DashStyle = dashStyle;
                    }
                }
            }
        }
        #endregion

        #region Viewer part
        public void AttachViewer(DashboardViewer viewer) {
            AttachDashboardControl(viewer);
        }
        public void DetachViewer() {
            DetachDashboardControl();
        }
        #endregion

        #region Designer part
        public void AttachDesigner(DashboardDesigner designer) {
            if(designer != null) {
                AttachDashboardControl(designer);
                this.designer = designer;
                SvgImage barIcon = SvgImage.FromResources("DashboardMainDemo.Images.LineType.svg", typeof(frmMain).Assembly);
                barItem = AddBarItem("Line Style", barIcon);
                barItem.ItemClick += EditCustomPropertyValue;
                this.designer.DashboardItemSelected += OnDashboardItemSelected;
                this.designer.DashboardOptionsChanged += OnDashboardOptionsChanged;
            }
        }
        public void DetachDesigner() {
            if(designer != null) {
                barItem.ItemClick -= EditCustomPropertyValue;
                RemoveBarItem();
                designer.DashboardItemSelected -= OnDashboardItemSelected;
                designer.DashboardOptionsChanged -= OnDashboardOptionsChanged;
                DetachDashboardControl();
                designer = null;
            }
        }
        void OnDashboardOptionsChanged(object sender, EventArgs e) {
            UpdateBarItem();
        }
        void OnDashboardItemSelected(object sender, DashboardItemSelectedEventArgs e) {
            UpdateBarItem();
        }
        BarButtonItem AddBarItem(string caption, SvgImage barImage) {
            RibbonPage page = designer.Ribbon.GetDashboardRibbonPage(DashboardBarItemCategory.ChartTools, DashboardRibbonPage.Design);
            string groupName = "Line style";
            RibbonPageGroup group = page.GetGroupByName(groupName);
            if(group == null) {
                group = new RibbonPageGroup(groupName) { Name = groupName };
                page.Groups.Add(group);
            }
            group.AllowTextClipping = false;
            BarButtonItem barItem = new BarButtonItem(designer.BarManager, caption);
            barItem.ImageOptions.SvgImage = barImage;
            group.ItemLinks.Add(barItem);
            return barItem;
        }
        void RemoveBarItem() {
            if(designer.BarManager != null)
                designer.BarManager.Items.Remove(barItem);
        }
        void UpdateBarItem() {
            ChartDashboardItem chartItem = designer.SelectedDashboardItem as ChartDashboardItem;
            if(chartItem != null && barItem != null)
                barItem.Enabled = GetAllTargetChartSeries(chartItem).Count() > 0;
        }
        void EditCustomPropertyValue(object sender, ItemClickEventArgs e) {
            ChartDashboardItem chartItem = designer.SelectedDashboardItem as ChartDashboardItem;
            if(chartItem != null) {
                IEnumerable<SimpleSeries> chartSeries = GetAllTargetChartSeries(chartItem);
                BindingList<SeriesLineStyle> lineStyles = PrepareDataFromCustomProperties(chartSeries);
                using(SeriesSelectorControl selector = new SeriesSelectorControl(lineStyles)) {
                    if(XtraDialog.Show(selector, "Line Style", MessageBoxButtons.OKCancel) == DialogResult.OK)
                        WriteCustomProperties(chartSeries, lineStyles);
                }
            }
        }
        BindingList<SeriesLineStyle> PrepareDataFromCustomProperties(IEnumerable<SimpleSeries> chartSeries) {
            BindingList<SeriesLineStyle> lineStyles = new BindingList<SeriesLineStyle>();
            foreach(SimpleSeries series in chartSeries) {
                string propertyValue = series.CustomProperties[PropertyName];
                DashStyle style;
                if(!Enum.TryParse(propertyValue, true, out style))
                    style = DashStyle.Solid;
                lineStyles.Add(new SeriesLineStyle(series.Value.UniqueId, style, series.GetDisplayName()));
            }
            return lineStyles;
        }
        void WriteCustomProperties(IEnumerable<SimpleSeries> chartSeries, BindingList<SeriesLineStyle> lineStyles) {
            foreach(SeriesLineStyle style in lineStyles) {
                ICustomPropertyProvider cpProvider = chartSeries.First(x => x.Value.UniqueId == style.Id);
                string prevCustomPropertyValue = cpProvider.CustomProperties[PropertyName];
                string newCustomPropertyValue = style.Style.ToString().ToLower();
                if(prevCustomPropertyValue != newCustomPropertyValue)
                    designer.AddToHistory(new CustomPropertyHistoryItem(cpProvider, PropertyName, newCustomPropertyValue, "Line Style is changed"));
            }
        }
        #endregion
    }
}
