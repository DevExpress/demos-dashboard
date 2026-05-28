using System;
using System.Web;
using DevExpress.Web.Internal;

public partial class _Default : System.Web.UI.Page {
    const string LOCAL_TOUCHBOARD_RELATIVE_PATH = "/DashboardViewer.aspx";
    
    protected void Page_Load(object sender, EventArgs e) {
        if(RenderUtils.Browser.Platform.IsMobileUI || !string.IsNullOrEmpty(Request.Params["noredirect"]))
            Response.Redirect(DemoUrl);
    }
    public string DemoUrl {
        get { 
            string fullUrl = Page.Request.Url.ToString().ToLower();           
            return fullUrl.Remove(fullUrl.LastIndexOf("/")) + LOCAL_TOUCHBOARD_RELATIVE_PATH;
        }
    }
}
