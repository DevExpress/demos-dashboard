Imports DashboardMainDemo.DesignerExtensionModules
Imports DevExpress.DashboardWin

Namespace DashboardMainDemo.Modules

    Public Partial Class CustomerSupport
        Inherits DashboardTutorialControl

        Private _chartSeriesLineTypeModule As ChartSeriesLineTypeModule

        Private ReadOnly Property ChartSeriesLineTypeModule As ChartSeriesLineTypeModule
            Get
                If _chartSeriesLineTypeModule Is Nothing Then _chartSeriesLineTypeModule = New ChartSeriesLineTypeModule()
                Return _chartSeriesLineTypeModule
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
        End Sub

        Protected Overrides Sub AttachDashboardViewerExtensions(ByVal viewer As DashboardViewer)
            ChartSeriesLineTypeModule.AttachViewer(viewer)
        End Sub

        Protected Overrides Sub DetachDashboardViewerExtensions(ByVal viewer As DashboardViewer)
            ChartSeriesLineTypeModule.DetachViewer()
        End Sub

        Protected Overrides Sub AttachDashboardDesignerExtensions(ByVal designerForm As DashboardDesignerForm)
            designerForm.AttachDashboardDesignerExtension(ChartSeriesLineTypeModule)
        End Sub

        Protected Overrides Sub DetachDashboardDesignerExtensions(ByVal designerForm As DashboardDesignerForm)
            designerForm.DetachDashboardDesignerExtension(ChartSeriesLineTypeModule)
        End Sub
    End Class
End Namespace
