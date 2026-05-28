using System;
using DevExpress.Data;
using DevExpress.Security.Resources;

namespace FinancialDemo.Tablet {
    public class Global : System.Web.HttpApplication {

        protected void Application_Start(object sender, EventArgs e) {
            AccessSettings.DataResources.SetRules(
                new DirectoryAccessRule(AccessPermission.Allow, new string[] { Server.MapPath(@"~/App_Data") }),
                UrlAccessRule.Deny());
            AccessSettings.StaticResources.SetRules(
                DirectoryAccessRule.Deny(),
                UrlAccessRule.Deny());
            AsyncDownloadPolicy.SuppressAll();
        }
    }
}
