Imports System.Windows.Forms
Imports DashboardMainDemo.Modules
Imports DevExpress.DashboardWin
Imports DevExpress.Data.Utils
Imports DevExpress.DXperience.Demos
Imports DevExpress.LookAndFeel
Imports DevExpress.Utils
Imports DevExpress.XtraEditors

Namespace DashboardMainDemo

    Public Partial Class frmMain
        Inherits RibbonMainForm

        Public Sub New()
            AddHandler gcDescription.HyperlinkClick, AddressOf GcDescription_HyperlinkClick
        End Sub

        Private Sub GcDescription_HyperlinkClick(ByVal sender As Object, ByVal e As HyperlinkClickEventArgs)
            SafeProcess.Start(e.Link)
        End Sub

        Protected Overrides ReadOnly Property AllowSkinProgress As Boolean
            Get
                Dim tutorial As DashboardTutorialControl = DashboardDemoHelper.CurrentModule
                Return If(tutorial IsNot Nothing, Not tutorial.ModalFormShowing, True)
            End Get
        End Property

        Protected Overrides ReadOnly Property DemoName As String
            Get
                Return String.Format("Dashboard Features Demo ({0} code)", DemoHelper.GetLanguageString(GetType(frmMain).Assembly))
            End Get
        End Property

        Public Overrides ReadOnly Property UseEmptyRootPadding As Boolean
            Get
                Return True
            End Get
        End Property

        Protected Overrides ReadOnly Property IsAllowAboutModule As Boolean
            Get
                Return False
            End Get
        End Property

        Protected Overrides ReadOnly Property ProductName As String
            Get
                Return "DashboardForWin"
            End Get
        End Property

        Protected Overrides ReadOnly Property SupportAdvancedTitlePainting As Boolean
            Get
                Return False
            End Get
        End Property

        Protected Overrides ReadOnly Property CustomWindowState As FormWindowState
            Get
                Return FormWindowState.Maximized
            End Get
        End Property

        Protected Overrides Sub SetFormParam()
            Icon = ResourceImageHelperCore.CreateIconFromResourcesEx("DashboardMainDemo.AppIcon.ico", GetType(frmMain).Assembly)
        End Sub

        Protected Overrides Sub ShowAbout()
            Call DashboardDesigner.About()
        End Sub

        Protected Overrides Sub ShowModule(ByVal name As String, ByVal group As GroupControl, ByVal lookAndFeel As DefaultLookAndFeel)
            DemosInfo.Show(name, group, RibbonMenuManager)
        End Sub

        Protected Overrides Function CreateRibbonMenuManager() As RibbonMenuManager
            Return New DashboardRibbonMenuManager(Me)
        End Function
    End Class
End Namespace
