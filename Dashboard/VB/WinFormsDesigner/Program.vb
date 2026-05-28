Imports System
Imports System.Windows.Forms
Imports DevExpress.LookAndFeel
Imports DevExpress.Skins
Imports DevExpress.UserSkins

Namespace WinFormsDesigner

    Friend Module Program

        ''' <summary>
        ''' The main entry point for the application.
        ''' </summary>
        <STAThread>
        Sub Main()
            If Not SystemInformation.TerminalServerSession AndAlso Screen.AllScreens.Length > 1 Then
                DevExpress.XtraEditors.WindowsFormsSettings.SetPerMonitorDpiAware()
            Else
                DevExpress.XtraEditors.WindowsFormsSettings.SetDPIAware()
            End If

            Call Application.EnableVisualStyles()
            Call BonusSkins.Register()
            Call SkinManager.EnableFormSkins()
            Application.SetCompatibleTextRenderingDefault(False)
            UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful")
            Call Application.Run(New DesignerForm())
        End Sub
    End Module
End Namespace
