using System.Web.Mvc;
using System.Web.Routing;

namespace Web_Badminton
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "ProductDetail",
                url: "Product/Detail/{id}",
                defaults: new { controller = "Product", action = "Detail", id = UrlParameter.Optional },
                namespaces: new[] { "Web_Badminton.Controllers" }
            );

            routes.MapRoute(
                name: "ProductSearch",
                url: "Product/Search",
                defaults: new { controller = "Product", action = "Search" },
                namespaces: new[] { "Web_Badminton.Controllers" }
            );

            routes.MapRoute(
                name: "NewsDetail",
                url: "News/{id}",
                defaults: new { controller = "Home", action = "NewsDetail", id = UrlParameter.Optional },
                namespaces: new[] { "Web_Badminton.Controllers" }
            );

            routes.MapRoute(
                name: "GuideDetail",
                url: "Guide/{id}",
                defaults: new { controller = "Home", action = "GuideDetail", id = UrlParameter.Optional },
                namespaces: new[] { "Web_Badminton.Controllers" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "Web_Badminton.Controllers" }
            );
        }
    }
}
