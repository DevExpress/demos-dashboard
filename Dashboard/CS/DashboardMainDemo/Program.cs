using System;
using System.IO;
using System.Windows.Forms;
using DevExpress.Security.Resources;

namespace DashboardMainDemo {
    static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            AccessSettings.DataResources.SetRules(DirectoryAccessRule.Allow(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")));
            AccessSettings.StaticResources.SetRules(DirectoryAccessRule.Allow(DataLoader.GetImagesFolder()));
            if(!SystemInformation.TerminalServerSession && Screen.AllScreens.Length > 1)
                DevExpress.XtraEditors.WindowsFormsSettings.SetPerMonitorDpiAware();
            else
                DevExpress.XtraEditors.WindowsFormsSettings.SetDPIAware();
            DevExpress.XtraEditors.WindowsFormsSettings.UseUIAutomation = DevExpress.Utils.DefaultBoolean.True;
            DevExpress.UserSkins.BonusSkins.Register();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMain());
        }
    }
}
