using System;
using System.Windows.Forms;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.DataAccess;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.Internal;
using DevExpress.Utils;
using DevExpress.Utils.Svg;

namespace WinFormsDesigner {
    public partial class DesignerForm : DevExpress.XtraBars.Ribbon.RibbonForm {
        readonly SvgImage dataEditorButtonImage = (SvgImage)Properties.Resources.DataEditor;
        readonly EditDataForm excelDataEditor;

        public DesignerForm() {
            InitializeComponent();
            dashboardDesigner.CreateRibbon();
            excelDataEditor = new EditDataForm(dashboardDesigner);
            excelDataEditor.FormClosing += ExcelDataEditor_FormClosing;
        }

        protected override void Dispose(bool disposing) {
            if(disposing) {
                excelDataEditor.FormClosing -= ExcelDataEditor_FormClosing;
                dashboardDesigner.CustomizeDashboardTitle -= DashboardDesigner_CustomizeDashboardTitle;
                dashboardDesigner.DashboardLoaded -= DashboardDesigner_DashboardLoaded;
                dashboardDesigner.AsyncExcelDataSourceBeforeFill -= DashboardDesigner_AsyncExcelDataSourceBeforeFill;
                dashboardDesigner.SelectedDataSourceChanged -= DashboardDesigner_SelectedDataSourceChanged;
                if(components != null)
                    components.Dispose();
            }   
            base.Dispose(disposing);
        }
        protected override void OnShown(EventArgs e) {
            base.OnShown(e);
            PropertiesConfigurator.Load();
            if(!PropertiesConfigurator.NeverShowDemoDetailsDialog) {
                using(DemoDetailsDialog dialog = new DemoDetailsDialog())
                    EnsureDataEditor(dialog.ShowDialog(this) == DialogResult.Yes);
            }
        }
        void DesignerForm_Load(object sender, EventArgs e) {
            string dataPath = DataDirectoryHelper.GetDataFile("SimpleDashboard.xml");
            if(!String.IsNullOrEmpty(dataPath)) {
                AppDomain.CurrentDomain.SetData("DataDirectory", System.IO.Path.GetDirectoryName(dataPath));
            }

            dashboardDesigner.CustomizeDashboardTitle += DashboardDesigner_CustomizeDashboardTitle;
            dashboardDesigner.DashboardLoaded += DashboardDesigner_DashboardLoaded;
            dashboardDesigner.AsyncExcelDataSourceBeforeFill += DashboardDesigner_AsyncExcelDataSourceBeforeFill;
            dashboardDesigner.SelectedDataSourceChanged += DashboardDesigner_SelectedDataSourceChanged;
            dashboardDesigner.Dashboard.LoadFromXml(dataPath);
        }
        void DashboardDesigner_AsyncExcelDataSourceBeforeFill(object sender, ExcelDataSourceBeforeFillEventArgs e) {
            if(excelDataEditor.DataSourceStream != null) {
                e.Stream = excelDataEditor.DataSourceStream;
            }
        }
        void DashboardDesigner_DashboardLoaded(object sender, DashboardLoadedEventArgs e) {
            e.Dashboard.DataSources.ForEach(dataSource => {
                DashboardExcelDataSource d = dataSource as DashboardExcelDataSource;
                if(d != null)
                    d.BeforeFill += Data_BeforeFill;
            });
        }
        void DashboardDesigner_SelectedDataSourceChanged(object sender, SelectedDataSourceChangedEventArgs e) {
            if(!(dashboardDesigner.SelectedDataSource is DashboardExcelDataSource))
                EnsureDataEditor(false);
            else {
                excelDataEditor.ReloadData();
                dashboardDesigner.UpdateDashboardTitle();
            }
        }
        void Data_BeforeFill(object sender, DevExpress.DataAccess.Excel.BeforeFillEventArgs e) {
            if(excelDataEditor.DataSourceStream != null) {
                e.Stream = excelDataEditor.DataSourceStream;
            }
        }
        void DashboardDesigner_CustomizeDashboardTitle(object sender, CustomizeDashboardTitleEventArgs e) {
            DashboardToolbarItem toolbarItem = new DashboardToolbarItem(excelDataEditor.Visible, ChangeDataEditorVisibility);
            toolbarItem.SvgImage = dataEditorButtonImage;
            toolbarItem.Caption = "Data Editor";
            toolbarItem.Enabled = dashboardDesigner.SelectedDataSource is DashboardExcelDataSource;

            SuperToolTip superTooltip = new SuperToolTip();
            superTooltip.Items.Add(new ToolTipItem() {
                Text = "Invoke the Data Editor to edit underlying data and see the results in the dashboard immediately after saving changes."
            });
            toolbarItem.SuperTip = superTooltip;

            e.Items.Insert(0, toolbarItem);
        }
        void ChangeDataEditorVisibility(DashboardToolbarItemClickEventArgs args) {
            EnsureDataEditor(args.Item.Checked.HasValue && args.Item.Checked.Value);
        }
        void ExcelDataEditor_FormClosing(object sender, FormClosingEventArgs e) {
            if(!e.Cancel) {
                e.Cancel = true;
                EnsureDataEditor(false);
            }
        }
        void EnsureDataEditor(bool visible) {
            if(visible) {
                excelDataEditor.Show();
            } else {
                excelDataEditor.Hide();
            }
            dashboardDesigner.UpdateDashboardTitle();
            excelDataEditor.ReloadData();
        }
    }
}
