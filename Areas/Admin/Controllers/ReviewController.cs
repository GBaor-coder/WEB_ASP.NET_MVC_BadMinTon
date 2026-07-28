using System;
using System.Web.Mvc;
using Web_Badminton.Filters;

namespace Web_Badminton.Areas.Admin.Controllers
{
    [AdminAuthorizationFilter]
    public class ReviewController : Controller
    {
        public ActionResult Index()
        {
            TempData["Info"] = "Tính năng đánh giá hiện chưa khả dụng.";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
