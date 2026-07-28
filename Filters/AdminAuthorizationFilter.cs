using System;
using System.Web;
using System.Web.Mvc;

namespace Web_Badminton.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class AdminAuthorizationFilter : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
                return;

            var httpContext = filterContext.HttpContext;

            bool isAnonymousAllowed = filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true)
                                    || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true);

            if (isAnonymousAllowed)
                return;

            bool isAuthenticated = httpContext.User != null && httpContext.User.Identity.IsAuthenticated;

            if (!isAuthenticated)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "Login" },
                        { "area", "Admin" },
                        { "returnUrl", httpContext.Request.Url?.PathAndQuery }
                    });
                return;
            }

            string userRole = System.Web.HttpContext.Current.Session?["UserRole"] as string;

            if (string.IsNullOrEmpty(userRole))
            {
                System.Web.Security.FormsAuthentication.SignOut();
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "Login" },
                        { "area", "Admin" },
                        { "returnUrl", httpContext.Request.Url?.PathAndQuery }
                    });
                return;
            }

            if (!userRole.Equals("Admin", System.StringComparison.OrdinalIgnoreCase))
            {
                httpContext.Response.StatusCode = 403;
                filterContext.Result = new ViewResult
                {
                    ViewName = "~/Areas/Admin/Views/Shared/Error403.cshtml"
                };
                return;
            }
        }
    }

    public class SiteAuthorizationFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
                return;

            bool isAnonymousAllowed = filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true)
                                    || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true);

            if (isAnonymousAllowed)
                return;

            bool isAuthenticated = filterContext.HttpContext.User != null
                                && filterContext.HttpContext.User.Identity.IsAuthenticated;

            if (!isAuthenticated)
            {
                string returnUrl = filterContext.HttpContext.Request.Url?.PathAndQuery;
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "Login" },
                        { "returnUrl", returnUrl }
                    });
            }
        }
    }
}
