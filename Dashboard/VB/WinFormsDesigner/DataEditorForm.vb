Imports System
Imports System.IO
Imports System.ComponentModel
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin
Imports DevExpress.DataAccess.Excel
Imports DevExpress.Spreadsheet
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSpreadsheet
Imports DevExpress.XtraSpreadsheet.Commands
Imports DevExpress.XtraSpreadsheet.Services

Namespace WinFormsDesigner

    Public Partial Class EditDataForm
        Inherits XtraForm

        Private ReadOnly customSaveCommand As CustomSaveDocumentCommand

        Private ReadOnly dashboardDesigner As DashboardDesigner

        Private dataSourceStreamField As MemoryStream = Nothing

        ' This counter is created to control whether to skip events raised from the demo code.
        ' This is done because the SpreadsheetControl uses deferred event handling.
        Private internalEventsCounter As Integer = 0

        Public ReadOnly Property DataSourceStream As MemoryStream
            Get
                Return dataSourceStreamField
            End Get
        End Property

        Public Sub New(ByVal designer As DashboardDesigner)
            InitializeComponent()
            dashboardDesigner = designer
            AddHandler spreadSheet.BeforeExport, AddressOf OnUpdate
            AddHandler spreadSheet.DocumentLoaded, AddressOf OnUpdate
            AddHandler spreadSheet.EmptyDocumentCreated, AddressOf OnUpdate
            AddHandler spreadSheet.DocumentClosing, AddressOf OnDocumentClosing
            customSaveCommand = New CustomSaveDocumentCommand(spreadSheet, Sub() OnUpdate(Me, EventArgs.Empty))
            Dim service As ISpreadsheetCommandFactoryService = CType(spreadSheet.GetService(GetType(ISpreadsheetCommandFactoryService)), ISpreadsheetCommandFactoryService)
            Dim customService As CustomCommandService = New CustomCommandService(service, customSaveCommand)
            spreadSheet.ReplaceService(Of ISpreadsheetCommandFactoryService)(customService)
        End Sub

        Public Sub ReloadData()
            Dim data As DashboardExcelDataSource = TryCast(dashboardDesigner.SelectedDataSource, DashboardExcelDataSource)
            If data Is Nothing Then
                dataSourceStreamField = Nothing
            ElseIf Visible Then
                internalEventsCounter += 1
                If dataSourceStreamField Is Nothing Then
                    spreadSheet.LoadDocument(data.FileName.Replace("|DataDirectory|", CStr(AppDomain.CurrentDomain.GetData("DataDirectory"))))
                    UpdateStream()
                    internalEventsCounter += 1
                End If

                spreadSheet.LoadDocument(dataSourceStreamField)
                Dim settings As ExcelWorksheetSettings = TryCast(CType(data.SourceOptions, ExcelSourceOptions).ImportSettings, ExcelWorksheetSettings)
                If settings IsNot Nothing AndAlso spreadSheet.Document.Worksheets.Contains(settings.WorksheetName) Then
                    spreadSheet.Document.Worksheets.ActiveWorksheet = spreadSheet.Document.Worksheets(settings.WorksheetName)
                ElseIf spreadSheet.Document.Worksheets.Count > 0 Then
                    spreadSheet.Document.Worksheets.ActiveWorksheet = spreadSheet.Document.Worksheets(0)
                End If
            End If
        End Sub

        Protected Overrides Async Sub OnFormClosing(ByVal e As FormClosingEventArgs)
            e.Cancel = True
            Await ConfirmChanges(e)
            MyBase.OnFormClosing(e)
        End Sub

        Private Async Sub OnDocumentClosing(ByVal sender As Object, ByVal e As CancelEventArgs)
            Await ConfirmChanges(e)
        End Sub

        Private Async Function ConfirmChanges(ByVal e As CancelEventArgs) As Task
            spreadSheet.CloseCellEditor(CellEditorEnterValueMode.ActiveCell)
            If spreadSheet.Modified Then
                Dim dialogResult As DialogResult = XtraMessageBox.Show("Do you want to save changes to this document?", "Document Changed", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3)
                If dialogResult = DialogResult.Yes Then
                    Await ApplyChanges()
                    internalEventsCounter += 1
                End If

                e.Cancel = dialogResult = DialogResult.Cancel
            Else
                e.Cancel = False
            End If
        End Function

        Private Async Function ApplyChanges() As Task
            Dim data As DashboardExcelDataSource = TryCast(dashboardDesigner.SelectedDataSource, DashboardExcelDataSource)
            If data Is Nothing Then Return
            data.Schema.Clear()
            data.FileName = spreadSheet.Options.Save.CurrentFileName
            data.RebuildResultSchema()
            UpdateStream()
            Dim sourceOptions As ExcelSourceOptions = CType(data.SourceOptions, ExcelSourceOptions)
            Dim settings As ExcelWorksheetSettings = TryCast(sourceOptions.ImportSettings, ExcelWorksheetSettings)
            If settings IsNot Nothing AndAlso Not Equals(settings.WorksheetName, spreadSheet.ActiveWorksheet.Name) Then
                spreadSheet.Options.Import.Password = spreadSheet.Document.DocumentSettings.Encryption.Password
                sourceOptions.Password = spreadSheet.Options.Import.Password
                settings.WorksheetName = spreadSheet.ActiveWorksheet.Name
                data.Name = settings.WorksheetName
                data.RebuildResultSchema()
                UpdateStream()
            End If

            Await dashboardDesigner.ReloadDataAsync()
        End Function

        Private Sub UpdateStream()
            internalEventsCounter += 1
            dataSourceStreamField = New MemoryStream()
            dataSourceStreamField.SetLength(0)
            spreadSheet.SaveDocument(dataSourceStreamField, DocumentFormat.Xls)
            dataSourceStreamField.Seek(0, SeekOrigin.Begin)
        End Sub

        Private Async Sub OnUpdate(ByVal sender As Object, ByVal e As EventArgs)
            If internalEventsCounter > 0 Then
                internalEventsCounter -= 1
            Else
                Await ApplyChanges()
            End If
        End Sub
    End Class

    Friend Class CustomSaveDocumentCommand
        Inherits SaveDocumentCommand

        Private ReadOnly action As Action

        Public Sub New(ByVal control As ISpreadsheetControl, ByVal action As Action)
            MyBase.New(control)
            Me.action = action
        End Sub

        Protected Overrides Sub ExecuteCore()
            action()
        End Sub
    End Class

    Friend Class CustomCommandService
        Inherits SpreadsheetCommandFactoryServiceWrapper

        Private ReadOnly customSaveCommand As CustomSaveDocumentCommand

        Public Sub New(ByVal service As ISpreadsheetCommandFactoryService, ByVal customSaveCommand As CustomSaveDocumentCommand)
            MyBase.New(service)
            Me.customSaveCommand = customSaveCommand
        End Sub

        Public Overrides Function CreateCommand(ByVal id As SpreadsheetCommandId) As SpreadsheetCommand
            If id = SpreadsheetCommandId.FileSave Then Return customSaveCommand
            Return MyBase.CreateCommand(id)
        End Function
    End Class
End Namespace
