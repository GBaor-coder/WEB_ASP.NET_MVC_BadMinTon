using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Badminton.Filters;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Areas.Admin.Controllers
{
    [AdminAuthorizationFilter]
    public class UserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string keyword, string roleFilter, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.Users.Query();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(u => u.FullName.Contains(keyword) ||
                    u.Email.Contains(keyword));
            }

            if (!string.IsNullOrEmpty(roleFilter))
            {
                query = query.Where(u => u.RoleName == roleFilter);
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var users = query.OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var distinctRoles = _unitOfWork.Users.Query()
                .Select(u => u.RoleName)
                .Distinct()
                .Where(r => r != null)
                .ToList();

            var model = new AdminUserListViewModel
            {
                Users = users.Select(u =>
                {
                    var orderCount = _unitOfWork.Orders.Count(o => o.UserID == u.UserID);
                    var totalSpent = _unitOfWork.Orders.Query()
                        .Where(o => o.UserID == u.UserID && o.OrderStatus == "Delivered")
                        .Select(o => o.TotalAmount)
                        .DefaultIfEmpty(0m)
                        .Sum();
                    return new AdminUserViewModel
                    {
                        UserID = u.UserID,
                        Email = u.Email,
                        FullName = u.FullName,
                        Phone = u.Phone,
                        Address = u.Address,
                        Avatar = u.Avatar,
                        IsActive = u.IsActive,
                        RoleName = u.RoleName,
                        CreatedAt = u.CreatedAt,
                        Gender = u.Gender,
                        Country = u.Country,
                        City = u.City,
                        BirthDate = u.BirthDate,
                        OrderCount = orderCount,
                        TotalSpent = totalSpent
                    };
                }).ToList(),
                Search = keyword,
                RoleFilter = roleFilter,
                Roles = new SelectList(distinctRoles.Select(r => new { Value = r, Text = r }), "Value", "Text", roleFilter),
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "User",
                    Area = "Admin"
                }
            };

            return View(model);
        }

        public ActionResult Details(int id)
        {
            var user = _unitOfWork.Users.GetById(id);
            if (user == null) return HttpNotFound();

            var orderCount = _unitOfWork.Orders.Count(o => o.UserID == id);
            var totalSpent = _unitOfWork.Orders.Query()
                .Where(o => o.UserID == id && o.OrderStatus == "Delivered")
                .Select(o => o.TotalAmount)
                .DefaultIfEmpty(0m)
                .Sum();

            var model = new AdminUserViewModel
            {
                UserID = user.UserID,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                Address = user.Address,
                Avatar = user.Avatar,
                IsActive = user.IsActive,
                RoleName = user.RoleName,
                CreatedAt = user.CreatedAt,
                Gender = user.Gender,
                Country = user.Country,
                City = user.City,
                BirthDate = user.BirthDate,
                OrderCount = orderCount,
                TotalSpent = totalSpent
            };

            var orders = _unitOfWork.Orders.Query()
                .Where(o => o.UserID == id)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .ToList();

            ViewBag.Orders = orders.Select(o => new OrderViewModel
            {
                OrderID = o.OrderID,
                OrderCode = o.OrderCode,
                TotalAmount = o.TotalAmount,
                OrderStatus = o.OrderStatus,
                CreatedAt = o.CreatedAt
            }).ToList();

            var distinctRoles = _unitOfWork.Users.Query()
                .Select(u => u.RoleName)
                .Distinct()
                .Where(r => r != null)
                .ToList();
            ViewBag.Roles = new SelectList(distinctRoles.Select(r => new { Value = r, Text = r }), "Value", "Text", user.RoleName);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AdminUserViewModel model)
        {
            var user = _unitOfWork.Users.GetById(model.UserID);
            if (user == null) return HttpNotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Phone = model.Phone;
            user.Address = model.Address;
            user.RoleName = model.RoleName;
            user.IsActive = model.IsActive;
            user.Gender = model.Gender;
            user.Country = model.Country;
            user.City = model.City;
            user.BirthDate = model.BirthDate;
            user.Avatar = model.Avatar;
            user.UpdatedAt = DateTime.Now;

            _unitOfWork.Users.Update(user);
            _unitOfWork.Save();

            TempData["Success"] = "Cập nhật người dùng thành công!";
            return RedirectToAction("Details", new { id = model.UserID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var user = _unitOfWork.Users.GetById(id);
            if (user == null) return HttpNotFound();

            user.IsActive = false;
            user.UpdatedAt = DateTime.Now;
            _unitOfWork.Users.Update(user);
            _unitOfWork.Save();

            TempData["Success"] = "Đã vô hiệu hóa tài khoản.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
