using System;
using System.Web;
using System.Web.Mvc;

namespace Web_Badminton.App_Start
{
    public static class StartupAuth
    {
        public static void Configure()
        {
            System.Web.Helpers.AntiForgeryConfig.UniqueClaimTypeIdentifier =
                System.Security.Claims.ClaimTypes.NameIdentifier;
        }
    }
}
