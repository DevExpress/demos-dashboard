using System;
using System.IO;
using DevExpress.DashboardWeb;
using DevExpress.DataAccess.ConnectionParameters;



public partial class DashboardViewer : System.Web.UI.Page {

    protected override void OnPreInit(EventArgs e) {
        base.OnPreInit(e);
        if(Request.UserAgent != null && Request.UserAgent.IndexOf("AppleWebKit", StringComparison.CurrentCultureIgnoreCase) > -1) {
            ClientTarget = "uplevel";
        }
    }

    protected void Page_Load(object sender, EventArgs e) {
        ASPxDashboard1.DashboardXmlPath = Server.MapPath("~/App_Data/Financial.xml");
    }
}
