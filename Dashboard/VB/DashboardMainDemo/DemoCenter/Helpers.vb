Imports DashboardMainDemo.Modules
Imports DevExpress.DashboardWin
Imports DevExpress.DXperience.Demos

Namespace DashboardMainDemo

    Public Module DashboardDemoHelper

        Public ReadOnly Property CurrentModule As DashboardTutorialControl
            Get
                If ModulesInfo.CurrentModuleInfo IsNot Nothing Then
                    Dim item As ModuleInfo = DemosInfo.GetItem(ModulesInfo.CurrentModuleInfo.Name)
                    Return If(item IsNot Nothing, TryCast(item.TModule, DashboardTutorialControl), Nothing)
                End If

                Return Nothing
            End Get
        End Property
    End Module

    Public Interface IExtensionModule

        Sub AttachViewer(ByVal viewer As DashboardViewer)

        Sub DetachViewer()

        Sub AttachDesigner(ByVal designer As DashboardDesigner)

        Sub DetachDesigner()

    End Interface
End Namespace
