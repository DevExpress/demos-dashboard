Imports System
Imports System.IO
Imports System.Windows.Threading
Imports DevExpress.Internal
Imports DevExpress.Security.Resources
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.DemoBase

Namespace DashboardDemo

    Public Partial Class MainWindow
        Inherits DemoShellWindow

        Private Shared _Instance As MainWindow

        Shared Sub New()
            Call DemoPreloadHelper.PreloadThemeAsync(PreloadCategories.Core, PreloadCategories.LayoutControl, PreloadCategories.Ribbon, PreloadCategories.Docking, PreloadCategories.Accordion, PreloadCategories.Grid, PreloadCategories.Charts)
        End Sub

        Public Shared Property Instance As MainWindow
            Get
                Return _Instance
            End Get

            Private Set(ByVal value As MainWindow)
                _Instance = value
            End Set
        End Property

        Public Sub New()
            Dim imagesDirectory As String = Path.GetFullPath(DataDirectoryHelper.GetDirectory("Data\ProductDetailsImages"))
            Dim dataDirectory As String = Path.GetFullPath(Path.Combine(imagesDirectory, ".."))
            AccessSettings.DataResources.SetRules(DirectoryAccessRule.Allow(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"), dataDirectory))
            AccessSettings.StaticResources.SetRules(DirectoryAccessRule.Allow(imagesDirectory))
            Instance = Me
            AllowAnimation = False
            InitializeComponent()
        End Sub

        Protected Overrides Sub OnCurrentDemoChanged()
            MyBase.OnCurrentDemoChanged()
            If CurrentDemoModule IsNot Nothing Then ShowSplashScreen()
        End Sub

        Protected Overrides Sub OnDemoModuleCompletelyLoaded(ByVal demo As DemoModule)
            MyBase.OnDemoModuleCompletelyLoaded(demo)
            Dispatcher.InvokeAsync(Sub() HideSplashScreen(), DispatcherPriority.ContextIdle)
        End Sub
    End Class
End Namespace
