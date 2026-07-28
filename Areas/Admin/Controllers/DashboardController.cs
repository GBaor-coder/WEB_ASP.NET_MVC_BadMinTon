using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Web_Badminton.Filters;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Areas.Admin.Controllers
{
    [AdminAuthorizationFilter]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index()
        {
            var model = new DashboardViewModel();

            model.TotalOrders = _unitOfWork.Orders.Count();
            model.TotalRevenue = _unitOfWork.Orders.Query()
                .Where(o => o.OrderStatus == "Delivered")
                .Select(o => o.TotalAmount)
                .DefaultIfEmpty(0m)
                .Sum();
            model.TotalProducts = _unitOfWork.Products.Count(p => p.IsActive);
            model.TotalCustomers = _unitOfWork.Users.Count(u => u.RoleName == "Customer");
            model.PendingOrders = _unitOfWork.Orders.Count(o => o.OrderStatus == "Pending");
            model.NewContacts = 0;

            var now = DateTime.Now;
            model.MonthlyRevenue = _unitOfWork.Orders.Query()
                .Where(o => o.OrderStatus == "Delivered" && o.CreatedAt.Month == now.Month && o.CreatedAt.Year == now.Year)
                .Select(o => o.TotalAmount)
                .DefaultIfEmpty(0m)
                .Sum();
            model.WeeklyRevenue = _unitOfWork.Orders.Query()
                .Where(o => o.OrderStatus == "Delivered" && o.CreatedAt >= DbFunctions.AddDays(now, -7))
                .Select(o => o.TotalAmount)
                .DefaultIfEmpty(0m)
                .Sum();

            model.MonthlyRevenues = _unitOfWork.Orders.Query()
                .Where(o => o.OrderStatus == "Delivered" && o.CreatedAt.Year == now.Year)
                .GroupBy(o => o.CreatedAt.Month)
                .Select(g => new MonthlyRevenueViewModel
                {
                    Month = "Tháng " + g.Key,
                    Revenue = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(x => x.Month)
                .ToList();

            model.RecentOrders = _unitOfWork.Orders.Query()
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .ToList()
                .Select(o => new OrderViewModel
                {
                    OrderID = o.OrderID,
                    OrderCode = o.OrderCode,
                    CustomerName = o.User != null ? o.User.FullName : o.CustomerName,
                    TotalAmount = o.TotalAmount,
                    OrderStatus = o.OrderStatus,
                    CreatedAt = o.CreatedAt
                })
                .ToList();

            var topProductData = _unitOfWork.OrderDetails.Query()
                .GroupBy(od => od.ProductID)
                .Select(g => new
                {
                    ProductId = g.Key,
                    SoldQuantity = g.Sum(od => od.Quantity),
                    Revenue = g.Sum(od => od.UnitPrice * od.Quantity)
                })
                .OrderByDescending(x => x.SoldQuantity)
                .Take(5)
                .ToList();

            model.TopProducts = topProductData.Select(tp =>
            {
                var product = _unitOfWork.Products.GetById(tp.ProductId);
                var firstImage = _unitOfWork.ProductImages.Query()
                    .Where(pi => pi.ProductID == tp.ProductId)
                    .OrderBy(pi => pi.DisplayOrder)
                    .Select(pi => pi.ImageUrl)
                    .FirstOrDefault();
                return new TopProductViewModel
                {
                    ProductId = tp.ProductId,
                    ProductName = product != null ? product.ProductName : "N/A",
                    ImageUrl = firstImage,
                    SoldQuantity = tp.SoldQuantity,
                    Revenue = tp.Revenue,
                    Quantity = product != null ? product.Quantity : 0
                };
            }).ToList();

            model.RecentCustomers = _unitOfWork.Users.Query()
                .Where(u => u.RoleName == "Customer")
                .OrderByDescending(u => u.CreatedAt)
                .Take(5)
                .ToList()
                .Select(u =>
                {
                    var orderCount = _unitOfWork.Orders.Count(o => o.UserID == u.UserID);
                    var totalSpent = _unitOfWork.Orders.Query()
                        .Where(o => o.UserID == u.UserID && o.OrderStatus == "Delivered")
                        .Select(o => o.TotalAmount)
                        .DefaultIfEmpty(0m)
                        .Sum();
                    return new RecentCustomerViewModel
                    {
                        UserId = u.UserID,
                        FullName = u.FullName,
                        Email = u.Email,
                        Avatar = u.Avatar,
                        OrderCount = orderCount,
                        TotalSpent = totalSpent,
                        CreatedAt = u.CreatedAt
                    };
                })
                .ToList();

            var allProducts = _unitOfWork.Products.Query()
                .Include(p => p.Category)
                .ToList();
            var allOrderDetails = _unitOfWork.OrderDetails.Query().ToList();
            model.RevenueByCategory = allOrderDetails
                .Join(allProducts,
                    od => od.ProductID,
                    p => p.ProductID,
                    (od, p) => new { od, p })
                .GroupBy(x => x.p.Category != null ? x.p.Category.CategoryName : "Khác")
                .Select(g => new RevenueByCategoryViewModel
                {
                    CategoryName = g.Key,
                    Revenue = g.Sum(x => x.od.UnitPrice * x.od.Quantity),
                    ProductCount = g.Select(x => x.p.ProductID).Distinct().Count()
                })
                .OrderByDescending(x => x.Revenue)
                .ToList();

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _unitOfWork.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
