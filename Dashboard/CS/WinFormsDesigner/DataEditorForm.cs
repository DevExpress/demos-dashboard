using System;
using System.IO;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.DataAccess.Excel;
using DevExpress.Spreadsheet;
using DevExpress.XtraEditors;
using DevExpress.XtraSpreadsheet;
using DevExpress.XtraSpreadsheet.Commands;
using DevExpress.XtraSpreadsheet.Services;

namespace WinFormsDesigner {
    public partial class EditDataForm : XtraForm {
        readonly CustomSaveDocumentCommand customSaveCommand;
        readonly DashboardDesigner dashboardDesigner;
        MemoryStream dataSourceStream = null;

        // This counter is created to control whether to skip events raised from the demo code.
        // This is done because the SpreadsheetControl uses deferred event handling.
        int internalEventsCounter = 0;

        public MemoryStream DataSourceStream { get { return dataSourceStream; } }

        public EditDataForm(DashboardDesigner designer) {
            InitializeComponent();
            dashboardDesigner = designer;
            spreadSheet.BeforeExport += OnUpdate;
            spreadSheet.DocumentLoaded += OnUpdate;
            spreadSheet.EmptyDocumentCreated += OnUpdate;
            spreadSheet.DocumentClosing += OnDocumentClosing;
            customSaveCommand = new CustomSaveDocumentCommand(spreadSheet, () => OnUpdate(this, EventArgs.Empty));
            ISpreadsheetCommandFactoryService service = (ISpreadsheetCommandFactoryService)spreadSheet.GetService(typeof(ISpreadsheetCommandFactoryService));
            CustomCommandService customService = new CustomCommandService(service, customSaveCommand);
            spreadSheet.ReplaceService<ISpreadsheetCommandFactoryService>(customService);
        }
        public void ReloadData() {
            DashboardExcelDataSource data = dashboardDesigner.SelectedDataSource as DashboardExcelDataSource;
            if(data == null) {
                dataSourceStream = null;
            } else if(Visible) {
                internalEventsCounter++;
                if(dataSourceStream == null) {
                    spreadSheet.LoadDocument(data.FileName.Replace(@"|DataDirectory|", (string)AppDomain.CurrentDomain.GetData("DataDirectory")));
                    UpdateStream();
                    internalEventsCounter++;
                }
                spreadSheet.LoadDocument(dataSourceStream);
                ExcelWorksheetSettings settings = ((ExcelSourceOptions)data.SourceOptions).ImportSettings as ExcelWorksheetSettings;
                if(settings != null && spreadSheet.Document.Worksheets.Contains(settings.WorksheetName)) {
                    spreadSheet.Document.Worksheets.ActiveWorksheet = spreadSheet.Document.Worksheets[settings.WorksheetName];
                } else if(spreadSheet.Document.Worksheets.Count > 0) {
                    spreadSheet.Document.Worksheets.ActiveWorksheet = spreadSheet.Document.Worksheets[0];
                }
            }
        }
        protected override async void OnFormClosing(FormClosingEventArgs e) {
            e.Cancel = true;
            await ConfirmChanges(e);
            base.OnFormClosing(e);
        }
        async void OnDocumentClosing(object sender, CancelEventArgs e) {
            await ConfirmChanges(e);
        }
        async Task ConfirmChanges(CancelEventArgs e) {
            spreadSheet.CloseCellEditor(CellEditorEnterValueMode.ActiveCell);
            if(spreadSheet.Modified) {
                DialogResult dialogResult = XtraMessageBox.Show("Do you want to save changes to this document?", "Document Changed", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
                if(dialogResult == DialogResult.Yes) {
                    await ApplyChanges();
                    internalEventsCounter++;
                }
                e.Cancel = dialogResult == DialogResult.Cancel;
            } else
                e.Cancel = false;
        }
        async Task ApplyChanges() {
            DashboardExcelDataSource data = dashboardDesigner.SelectedDataSource as DashboardExcelDataSource;
            if(data == null) return;

            data.Schema.Clear();
            data.FileName = spreadSheet.Options.Save.CurrentFileName;
            data.RebuildResultSchema();
            UpdateStream();

            ExcelSourceOptions sourceOptions = (ExcelSourceOptions)data.SourceOptions;
            ExcelWorksheetSettings settings = sourceOptions.ImportSettings as ExcelWorksheetSettings;
            if(settings != null && settings.WorksheetName != spreadSheet.ActiveWorksheet.Name) {
                sourceOptions.Password = spreadSheet.Options.Import.Password = spreadSheet.Document.DocumentSettings.Encryption.Password;
                data.Name = settings.WorksheetName = spreadSheet.ActiveWorksheet.Name;
                data.RebuildResultSchema();
                UpdateStream();
            }
            await dashboardDesigner.ReloadDataAsync();
        }
        void UpdateStream() {
            internalEventsCounter++;
            dataSourceStream = new MemoryStream();
            dataSourceStream.SetLength(0);
            spreadSheet.SaveDocument(dataSourceStream, DocumentFormat.Xls);
            dataSourceStream.Seek(0, SeekOrigin.Begin);
        }
        async void OnUpdate(object sender, EventArgs e) {
            if(internalEventsCounter > 0)
                internalEventsCounter--;
            else
                await ApplyChanges();
        }
    }

    class CustomSaveDocumentCommand : SaveDocumentCommand {
        readonly Action action;

        public CustomSaveDocumentCommand(ISpreadsheetControl control, Action action)
            : base(control) {
            this.action = action;
        }
        protected override void ExecuteCore() {
            action();
        }
    }
    class CustomCommandService : SpreadsheetCommandFactoryServiceWrapper {
        readonly CustomSaveDocumentCommand customSaveCommand;

        public CustomCommandService(ISpreadsheetCommandFactoryService service, CustomSaveDocumentCommand customSaveCommand)
            : base(service) {
            this.customSaveCommand = customSaveCommand;
        }
        public override SpreadsheetCommand CreateCommand(SpreadsheetCommandId id) {
            if(id == SpreadsheetCommandId.FileSave)
                return customSaveCommand;
            return base.CreateCommand(id);
        }
    }
}
