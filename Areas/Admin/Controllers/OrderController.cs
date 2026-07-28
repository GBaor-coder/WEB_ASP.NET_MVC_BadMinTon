using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Badminton.Filters;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Areas.Admin.Controllers
{
    [AdminAuthorizationFilter]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string status, string keyword, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.Orders.Query().Include(o => o.User);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(o => o.OrderCode.Contains(keyword) ||
                    o.CustomerName.Contains(keyword) ||
                    (o.User != null && o.User.FullName.Contains(keyword)));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.OrderStatus == status);
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var orders = query.OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new AdminOrderListViewModel
            {
                Orders = orders.Select(o => new AdminOrderViewModel
                {
                    OrderID = o.OrderID,
                    OrderCode = o.OrderCode,
                    CustomerName = o.User != null ? o.User.FullName : o.CustomerName,
                    TotalAmount = o.TotalAmount,
                    OrderStatus = o.OrderStatus,
                    PaymentMethod = o.PaymentMethod,
                    PaymentStatus = o.PaymentStatus,
                    CreatedAt = o.CreatedAt
                }).ToList(),
                Search = keyword,
                StatusFilter = status,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "Order",
                    Area = "Admin"
                }
            };

            ViewBag.StatusFilter = status;
            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "Pending", Text = "Chờ xử lý" },
                new { Value = "Confirmed", Text = "Đã xác nhận" },
                new { Value = "Processing", Text = "Đang xử lý" },
                new { Value = "Shipping", Text = "Đang giao" },
                new { Value = "Delivered", Text = "Đã giao" },
                new { Value = "Cancelled", Text = "Đã hủy" }
            }, "Value", "Text", status);

            return View(model);
        }

        public ActionResult Details(int id)
        {
            var order = _unitOfWork.Orders.Query()
                .Include(o => o.User)
                .FirstOrDefault(o => o.OrderID == id);
            if (order == null) return HttpNotFound();

            var orderDetails = _unitOfWork.OrderDetails.Query()
                .Where(od => od.OrderID == id)
                .ToList();

            var model = new AdminOrderViewModel
            {
                OrderID = order.OrderID,
                OrderCode = order.OrderCode,
                UserID = order.UserID,
                CustomerName = order.User != null ? order.User.FullName : order.CustomerName,
                CustomerEmail = order.User != null ? order.User.Email : order.CustomerEmail,
                CustomerPhone = order.CustomerPhone,
                ShippingAddress = order.ShippingAddress,
                TotalAmount = order.TotalAmount,
                ShippingFee = order.ShippingFee,
                DiscountAmount = order.DiscountAmount,
                OrderStatus = order.OrderStatus,
                Note = order.Note,
                PaymentMethod = order.PaymentMethod,
                PaymentStatus = order.PaymentStatus,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                OrderDetails = orderDetails.Select(od =>
                {
                    var firstImage = _unitOfWork.ProductImages.Query()
                        .Where(pi => pi.ProductID == od.ProductID)
                        .OrderBy(pi => pi.DisplayOrder)
                        .Select(pi => pi.ImageUrl)
                        .FirstOrDefault();
                    var product = _unitOfWork.Products.GetById(od.ProductID);
                    return new OrderDetailItemViewModel
                    {
                        OrderDetailID = od.OrderDetailID,
                        ProductName = !string.IsNullOrEmpty(od.ProductName) ? od.ProductName : (product != null ? product.ProductName : "N/A"),
                        ProductImage = firstImage,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        SubTotal = od.SubTotal
                    };
                }).ToList()
            };

            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "Pending", Text = "Chờ xử lý" },
                new { Value = "Confirmed", Text = "Đã xác nhận" },
                new { Value = "Processing", Text = "Đang xử lý" },
                new { Value = "Shipping", Text = "Đang giao" },
                new { Value = "Delivered", Text = "Đã giao" },
                new { Value = "Cancelled", Text = "Đã hủy" }
            }, "Value", "Text", order.OrderStatus);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string status)
        {
            var order = _unitOfWork.Orders.GetById(id);
            if (order == null) return HttpNotFound();

            order.OrderStatus = status;
            order.UpdatedAt = DateTime.Now;
            _unitOfWork.Orders.Update(order);
            _unitOfWork.Save();

            TempData["Success"] = "Cập nhật trạng thái đơn hàng thành công!";
            return RedirectToAction("Details", new { id });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
