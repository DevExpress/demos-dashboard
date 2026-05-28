Imports System
Imports System.IO
Imports System.Windows.Forms
Imports DevExpress.Security.Resources

Namespace DashboardMainDemo

    Friend Module Program

        ''' <summary>
        ''' The main entry point for the application.
        ''' </summary>
        <STAThread>
        Sub Main()
            AccessSettings.DataResources.SetRules(DirectoryAccessRule.Allow(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")))
            Call AccessSettings.StaticResources.SetRules(DirectoryAccessRule.Allow(DataLoader.GetImagesFolder()))
            If Not SystemInformation.TerminalServerSession AndAlso Screen.AllScreens.Length > 1 Then
                DevExpress.XtraEditors.WindowsFormsSettings.SetPerMonitorDpiAware()
            Else
                DevExpress.XtraEditors.WindowsFormsSettings.SetDPIAware()
            End If

            DevExpress.XtraEditors.WindowsFormsSettings.UseUIAutomation = DevExpress.Utils.DefaultBoolean.True
            DevExpress.UserSkins.BonusSkins.Register()
            Call Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Call Application.Run(New frmMain())
        End Sub
    End Module
End Namespace
