Imports System
Imports DevExpress.XtraEditors

Namespace WinFormsDesigner

    Public Partial Class DemoDetailsDialog
        Inherits XtraForm

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub ceShowPromptDialog_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
            NeverShowDemoDetailsDialog = ceNeverShowDemoDetailsDialog.Checked
            Save()
        End Sub
    End Class
End Namespace
