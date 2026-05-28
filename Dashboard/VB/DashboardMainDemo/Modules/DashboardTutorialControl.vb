Imports System
Imports System.ComponentModel
Imports System.Reflection
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin
Imports DevExpress.Data.Internal
Imports DevExpress.DataAccess
Imports DevExpress.DXperience.Demos
Imports DevExpress.Utils

Namespace DashboardMainDemo.Modules

    Public Partial Class DashboardTutorialControl
        Inherits TutorialControlBase

        Private _ModalFormShowing As Boolean

        Private Shared Function CreateCopy(ByVal dashboard As Dashboard) As Dashboard
            Dim copy As Dashboard = dashboard.Clone()
            For i As Integer = 0 To dashboard.DataSources.Count - 1
                Dim extractDataSource As DashboardExtractDataSource = TryCast(dashboard.DataSources(i), DashboardExtractDataSource)
                If extractDataSource IsNot Nothing Then CType(copy.DataSources(i), DashboardExtractDataSource).FileName = extractDataSource.FileName
            Next

            Return copy
        End Function

        Private _dashboardModified As Boolean = False

        Private _dashboard As Dashboard

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property ModalFormShowing As Boolean
            Get
                Return _ModalFormShowing
            End Get

            Private Set(ByVal value As Boolean)
                _ModalFormShowing = value
            End Set
        End Property

        Protected Property Dashboard As Dashboard
            Get
                Return _dashboard
            End Get

            Set(ByVal value As Dashboard)
                If value IsNot _dashboard Then
                    DisposeDashboard()
                    _dashboard = value
                    OnDashboardChanged()
                End If
            End Set
        End Property

        Protected Overridable ReadOnly Property ShowFooterPanel As Boolean
            Get
                Return False
            End Get
        End Property

        Protected Overridable ReadOnly Property CalculateHiddenTotals As Boolean
            Get
                Return False
            End Get
        End Property

        Protected Overrides ReadOnly Property UseRoundedPanel As Boolean?
            Get
                Return False
            End Get
        End Property

        Protected ReadOnly Property Viewer As DashboardViewer
            Get
                Return dashboardViewer
            End Get
        End Property

        Protected ReadOnly Property DashboardModified As Boolean
            Get
                Return _dashboardModified
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
            Initialize()
        End Sub

        Public Sub PerformDashboardEdit()
            EditDashboard()
        End Sub

        Protected Overridable Sub EditDashboard()
            Using dashboard As Dashboard = CreateCopy(Me.Dashboard)
                Using designerForm As DashboardDesignerForm = New DashboardDesignerForm(dashboard)
                    designerForm.AllowFormGlass = If(DevExpress.Skins.SkinManager.AllowFormSkins, DefaultBoolean.False, DefaultBoolean.True)
                    ModalFormShowing = True
                    Try
                        DetachDashboardViewerExtensions(Viewer)
                        AttachDashboardDesignerExtensions(designerForm)
                        designerForm.ShowDialog()
                    Finally
                        ModalFormShowing = False
                        DetachDashboardDesignerExtensions(designerForm)
                        AttachDashboardViewerExtensions(Viewer)
                    End Try

                    If designerForm.SaveDashboard Then
                        Me.Dashboard = CreateCopy(designerForm.Dashboard)
                        _dashboardModified = True
                    End If
                End Using
            End Using
        End Sub

        Protected Overridable Sub SubscribeDashboardEvents()
        End Sub

        Protected Overridable Sub AttachDashboardViewerExtensions(ByVal viewer As DashboardViewer)
        End Sub

        Protected Overridable Sub DetachDashboardViewerExtensions(ByVal viewer As DashboardViewer)
        End Sub

        Protected Overridable Sub AttachDashboardDesignerExtensions(ByVal designerForm As DashboardDesignerForm)
        End Sub

        Protected Overridable Sub DetachDashboardDesignerExtensions(ByVal designerForm As DashboardDesignerForm)
        End Sub

        Private Sub OnDashboardChanged()
            dashboardViewer.CreateControl()
            dashboardViewer.Dashboard = _dashboard
        End Sub

        Protected Overridable Sub Initialize()
            panelFooter.Visible = ShowFooterPanel
            dashboardViewer.CalculateHiddenTotals = CalculateHiddenTotals
            dashboardViewer.DataSourceOptions.ObjectDataSourceLoadingBehavior = DocumentLoadingBehavior.LoadAsIs
            SubscribeDashboardEvents()
            AttachDashboardViewerExtensions(Viewer)
            LoadDashboard()
        End Sub

        Protected Overridable Sub LoadDashboard()
            Dim asm As Assembly = Assembly.GetExecutingAssembly()
            Dim dashboardType As Type = SafeTypeResolver.GetKnownType(asm, String.Format("DashboardMainDemo.Dashboards.{0}", [GetType]().Name))
            If dashboardType IsNot Nothing Then
                Dashboard = CType(Activator.CreateInstance(dashboardType), Dashboard)
            Else
                Dashboard = Nothing
            End If
        End Sub

        Private Sub DisposeDashboard()
            If _dashboard IsNot Nothing Then _dashboard.Dispose()
        End Sub

        Private Sub DashboardViewer_AsyncDataLoading(ByVal sender As Object, ByVal e As DataLoadingEventArgs)
            e.Data = DashboardDemoDataGenerator.GetData(e.DataSourceComponentName)
        End Sub
    End Class
End Namespace
