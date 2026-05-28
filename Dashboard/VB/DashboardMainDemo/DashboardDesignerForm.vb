Imports System
Imports System.ComponentModel
Imports System.Windows.Forms
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraEditors

Namespace DashboardMainDemo

    Public Partial Class DashboardDesignerForm
        Inherits RibbonForm

        Private _SaveDashboard As Boolean

        Public ReadOnly Property Dashboard As Dashboard
            Get
                Return dashboardDesigner.Dashboard
            End Get
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property SaveDashboard As Boolean
            Get
                Return _SaveDashboard
            End Get

            Private Set(ByVal value As Boolean)
                _SaveDashboard = value
            End Set
        End Property

        Public Sub New(ByVal dashboard As Dashboard)
            InitializeComponent()
            dashboardDesigner.CreateRibbon()
            Icon = ResourceImageHelperCore.CreateIconFromResourcesEx("DashboardMainDemo.AppIcon.ico", GetType(frmMain).Assembly)
            dashboardDesigner.Dashboard = dashboard
        End Sub

        Public Sub AttachDashboardDesignerExtension(ParamArray extensionModules As IExtensionModule())
            For i As Integer = 0 To extensionModules.Length - 1
                extensionModules(i).AttachDesigner(dashboardDesigner)
            Next
        End Sub

        Public Sub DetachDashboardDesignerExtension(ParamArray extensionModules As IExtensionModule())
            For i As Integer = 0 To extensionModules.Length - 1
                extensionModules(i).DetachDesigner()
            Next
        End Sub

        Protected Overrides Sub OnFormClosing(ByVal e As FormClosingEventArgs)
            MyBase.OnFormClosing(e)
            If dashboardDesigner.IsDashboardModified Then
                Dim result As DialogResult = XtraMessageBox.Show(LookAndFeel, Me, "Do you want to save changes ?", "Dashboard Designer", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                If result = DialogResult.Cancel Then
                    e.Cancel = True
                Else
                    SaveDashboard = result = DialogResult.Yes
                End If
            End If
        End Sub

        Private Sub DashboardDesignerForm_Load(ByVal sender As Object, ByVal e As EventArgs)
            'Comment out the following lines to enable the New, Open, Save and Save As buttons in the Ribbon, 
            'as well as the Backstage View that allows you to quickly reopen recent dashboards.
            Dim ribbon As RibbonControl = dashboardDesigner.Ribbon
            Dim homeRibbonPage As RibbonPage = ribbon.GetDashboardRibbonPage(DashboardBarItemCategory.None, DashboardRibbonPage.Home)
            Dim fileRibbonPageGroup As RibbonPageGroup = homeRibbonPage.Groups(0)
            fileRibbonPageGroup.Enabled = False
            ribbon.Toolbar.ItemLinks.RemoveAt(0)
            Dim backstageViewControl As Control = TryCast(ribbon.ApplicationButtonDropDownControl, Control)
            If backstageViewControl IsNot Nothing Then backstageViewControl.Enabled = False
        End Sub

        Private Sub DashboardDesigner_AsyncDataLoading(ByVal sender As Object, ByVal e As DataLoadingEventArgs)
            e.Data = DashboardDemoDataGenerator.GetData(e.DataSourceComponentName)
        End Sub
    End Class
End Namespace
