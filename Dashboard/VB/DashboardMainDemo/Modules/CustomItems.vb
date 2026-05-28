Imports System.IO
Imports System.Reflection
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin

Namespace DashboardMainDemo.Modules

    Public Partial Class CustomItems
        Inherits DashboardTutorialControl

        Private _sunburstItemModule As SunburstItemExtensionModule

        Private ReadOnly Property SunburstItemModule As SunburstItemExtensionModule
            Get
                If _sunburstItemModule Is Nothing Then _sunburstItemModule = New SunburstItemExtensionModule()
                Return _sunburstItemModule
            End Get
        End Property

        Private _sankeyItemModule As SankeyItemExtensionModule

        Private ReadOnly Property SankeyItemModule As SankeyItemExtensionModule
            Get
                If _sankeyItemModule Is Nothing Then _sankeyItemModule = New SankeyItemExtensionModule()
                Return _sankeyItemModule
            End Get
        End Property

        Private _waypointMapItemModule As WaypointMapItemExtensionModule

        Private ReadOnly Property WaypointMapItemModule As WaypointMapItemExtensionModule
            Get
                If _waypointMapItemModule Is Nothing Then _waypointMapItemModule = New WaypointMapItemExtensionModule()
                Return _waypointMapItemModule
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
        End Sub

        Protected Overrides Sub Initialize()
            Call Dashboard.CustomItemMetadataTypes.Register(Of SunburstItemMetadata)()
            Call Dashboard.CustomItemMetadataTypes.Register(Of SankeyItemMetadata)()
            Call Dashboard.CustomItemMetadataTypes.Register(Of WaypointMapItemMetadata)()
            MyBase.Initialize()
        End Sub

        Protected Overrides Sub LoadDashboard()
            Dim resourceName As String = String.Format("DashboardMainDemo.Dashboards.{0}.xml", [GetType]().Name)
            Using stream As Stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
                If stream IsNot Nothing Then
                    Dim dashboard As Dashboard = New Dashboard()
                    dashboard.LoadFromXml(stream)
                    Me.Dashboard = dashboard
                End If
            End Using
        End Sub

        Protected Overrides Sub AttachDashboardViewerExtensions(ByVal viewer As DashboardViewer)
            SunburstItemModule.AttachViewer(viewer)
            SankeyItemModule.AttachViewer(viewer)
            WaypointMapItemModule.AttachViewer(viewer)
        End Sub

        Protected Overrides Sub DetachDashboardViewerExtensions(ByVal viewer As DashboardViewer)
            SunburstItemModule.DetachViewer()
            SankeyItemModule.DetachViewer()
            WaypointMapItemModule.DetachViewer()
        End Sub

        Protected Overrides Sub AttachDashboardDesignerExtensions(ByVal designerForm As DashboardDesignerForm)
            designerForm.AttachDashboardDesignerExtension(SunburstItemModule, SankeyItemModule, WaypointMapItemModule)
        End Sub

        Protected Overrides Sub DetachDashboardDesignerExtensions(ByVal designerForm As DashboardDesignerForm)
            designerForm.DetachDashboardDesignerExtension(SunburstItemModule, SankeyItemModule, WaypointMapItemModule)
        End Sub
    End Class
End Namespace
