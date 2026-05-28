using System.Web.Mvc;
using System.Web.Routing;

namespace DevExpress.Web.Demos {
    public class RouteConfig {
        public static void RegisterRoutes(RouteCollection routes) {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("{resource}.ashx/{*pathInfo}");

            routes.MapMvcAttributeRoutes();
            routes.MapRoute(
                "Default", 
                "{controller}/{action}/{id}", 
                new {
                    controller = "Home", action = "Index",id = ""
                }
            );            
        }
    }
}
