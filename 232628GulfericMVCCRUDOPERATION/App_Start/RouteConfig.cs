using System.Web.Mvc;
using System.Web.Routing;

namespace _232628GulfericMVCCRUDOPERATION
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Explicit route for Login
            routes.MapRoute(
                name: "Login",
                url: "232628GulfericLOGIN/{action}/{id}",
                defaults: new
                {
                    controller = "_232628GulfericLOGIN",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );

            // Explicit route for Dashboard
            routes.MapRoute(
                name: "Dashboard",
                url: "232628GulfericDASHBOARD/{action}/{id}",
                defaults: new
                {
                    controller = "_232628GulfericDASHBOARD",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );

            // Explicit route for Student
            routes.MapRoute(
                name: "Student",
                url: "232628GulfericSTUDENT/{action}/{id}",
                defaults: new
                {
                    controller = "_232628GulfericSTUDENT",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );

            // Explicit route for Course
            routes.MapRoute(
                name: "Course",
                url: "232628GulfericCOURSE/{action}/{id}",
                defaults: new
                {
                    controller = "_232628GulfericCOURSE",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );

            // Explicit route for Report
            routes.MapRoute(
                name: "Report",
                url: "232628GulfericREPORT/{action}/{id}",
                defaults: new
                {
                    controller = "_232628GulfericREPORT",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );

            // Root redirects to login
            routes.MapRoute(
                name: "Root",
                url: "",
                defaults: new
                {
                    controller = "_232628GulfericLOGIN",
                    action = "Index"
                }
            );

            // Default fallback route
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new
                {
                    controller = "_232628GulfericLOGIN",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );
        }
    }
}