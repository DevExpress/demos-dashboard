Imports System
Imports System.Windows.Forms
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin
Imports DevExpress.DataAccess
Imports DevExpress.Internal
Imports DevExpress.Utils
Imports DevExpress.Utils.Svg

Namespace WinFormsDesigner

    Public Partial Class DesignerForm
        Inherits DevExpress.XtraBars.Ribbon.RibbonForm

        Private ReadOnly dataEditorButtonImage As SvgImage = CType(Properties.Resources.DataEditor, SvgImage)

        Private ReadOnly excelDataEditor As EditDataForm

        Public Sub New()
            InitializeComponent()
            dashboardDesigner.CreateRibbon()
            excelDataEditor = New EditDataForm(dashboardDesigner)
            AddHandler excelDataEditor.FormClosing, AddressOf ExcelDataEditor_FormClosing
        End Sub

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                RemoveHandler excelDataEditor.FormClosing, AddressOf ExcelDataEditor_FormClosing
                RemoveHandler dashboardDesigner.CustomizeDashboardTitle, AddressOf DashboardDesigner_CustomizeDashboardTitle
                RemoveHandler dashboardDesigner.DashboardLoaded, AddressOf DashboardDesigner_DashboardLoaded
                RemoveHandler dashboardDesigner.AsyncExcelDataSourceBeforeFill, AddressOf DashboardDesigner_AsyncExcelDataSourceBeforeFill
                RemoveHandler dashboardDesigner.SelectedDataSourceChanged, AddressOf DashboardDesigner_SelectedDataSourceChanged
                If components IsNot Nothing Then components.Dispose()
            End If

            MyBase.Dispose(disposing)
        End Sub

        Protected Overrides Sub OnShown(ByVal e As EventArgs)
            MyBase.OnShown(e)
            PropertiesConfigurator.Load()
            If Not NeverShowDemoDetailsDialog Then
                Using dialog As DemoDetailsDialog = New DemoDetailsDialog()
                    EnsureDataEditor(dialog.ShowDialog(Me) = DialogResult.Yes)
                End Using
            End If
        End Sub

        Private Sub DesignerForm_Load(ByVal sender As Object, ByVal e As EventArgs)
            Dim dataPath As String = DataDirectoryHelper.GetDataFile("SimpleDashboard.xml")
            If Not String.IsNullOrEmpty(dataPath) Then
                AppDomain.CurrentDomain.SetData("DataDirectory", IO.Path.GetDirectoryName(dataPath))
            End If

            AddHandler dashboardDesigner.CustomizeDashboardTitle, AddressOf DashboardDesigner_CustomizeDashboardTitle
            AddHandler dashboardDesigner.DashboardLoaded, AddressOf DashboardDesigner_DashboardLoaded
            AddHandler dashboardDesigner.AsyncExcelDataSourceBeforeFill, AddressOf DashboardDesigner_AsyncExcelDataSourceBeforeFill
            AddHandler dashboardDesigner.SelectedDataSourceChanged, AddressOf DashboardDesigner_SelectedDataSourceChanged
            dashboardDesigner.Dashboard.LoadFromXml(dataPath)
        End Sub

        Private Sub DashboardDesigner_AsyncExcelDataSourceBeforeFill(ByVal sender As Object, ByVal e As ExcelDataSourceBeforeFillEventArgs)
            If excelDataEditor.DataSourceStream IsNot Nothing Then
                e.Stream = excelDataEditor.DataSourceStream
            End If
        End Sub

        Private Sub DashboardDesigner_DashboardLoaded(ByVal sender As Object, ByVal e As DashboardLoadedEventArgs)
            e.Dashboard.DataSources.ForEach(Sub(dataSource)
                Dim d As DashboardExcelDataSource = TryCast(dataSource, DashboardExcelDataSource)
                If d IsNot Nothing Then AddHandler d.BeforeFill, AddressOf Data_BeforeFill
            End Sub)
        End Sub

        Private Sub DashboardDesigner_SelectedDataSourceChanged(ByVal sender As Object, ByVal e As SelectedDataSourceChangedEventArgs)
            If Not(TypeOf dashboardDesigner.SelectedDataSource Is DashboardExcelDataSource) Then
                EnsureDataEditor(False)
            Else
                excelDataEditor.ReloadData()
                dashboardDesigner.UpdateDashboardTitle()
            End If
        End Sub

        Private Sub Data_BeforeFill(ByVal sender As Object, ByVal e As Excel.BeforeFillEventArgs)
            If excelDataEditor.DataSourceStream IsNot Nothing Then
                e.Stream = excelDataEditor.DataSourceStream
            End If
        End Sub

        Private Sub DashboardDesigner_CustomizeDashboardTitle(ByVal sender As Object, ByVal e As CustomizeDashboardTitleEventArgs)
            Dim toolbarItem As DashboardToolbarItem = New DashboardToolbarItem(excelDataEditor.Visible, AddressOf ChangeDataEditorVisibility)
            toolbarItem.SvgImage = dataEditorButtonImage
            toolbarItem.Caption = "Data Editor"
            toolbarItem.Enabled = TypeOf dashboardDesigner.SelectedDataSource Is DashboardExcelDataSource
            Dim superTooltip As SuperToolTip = New SuperToolTip()
            superTooltip.Items.Add(New ToolTipItem() With {.Text = "Invoke the Data Editor to edit underlying data and see the results in the dashboard immediately after saving changes."})
            toolbarItem.SuperTip = superTooltip
            e.Items.Insert(0, toolbarItem)
        End Sub

        Private Sub ChangeDataEditorVisibility(ByVal args As DashboardToolbarItemClickEventArgs)
            EnsureDataEditor(args.Item.Checked.HasValue AndAlso args.Item.Checked.Value)
        End Sub

        Private Sub ExcelDataEditor_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs)
            If Not e.Cancel Then
                e.Cancel = True
                EnsureDataEditor(False)
            End If
        End Sub

        Private Sub EnsureDataEditor(ByVal visible As Boolean)
            If visible Then
                excelDataEditor.Show()
            Else
                excelDataEditor.Hide()
            End If

            dashboardDesigner.UpdateDashboardTitle()
            excelDataEditor.ReloadData()
        End Sub
    End Class
End Namespace
