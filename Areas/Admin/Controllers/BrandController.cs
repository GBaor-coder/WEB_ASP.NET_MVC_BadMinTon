using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Badminton.Filters;
using Web_Badminton.Models;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Areas.Admin.Controllers
{
    [AdminAuthorizationFilter]
    public class BrandController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public BrandController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string keyword, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.Brands.Query();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(b => b.BrandName.Contains(keyword));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var brands = query.OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new AdminBrandListViewModel
            {
                Brands = brands.Select(b => new AdminBrandViewModel
                {
                    BrandID = b.BrandID,
                    BrandName = b.BrandName,
                    Slug = b.Slug,
                    CategoryID = b.CategoryID,
                    IsActive = b.IsActive,
                    ProductCount = _unitOfWork.Products.Count(p => p.BrandID == b.BrandID)
                }).ToList(),
                Search = keyword,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "Brand",
                    Area = "Admin"
                }
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View(new AdminBrandViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AdminBrandViewModel model)
        {
            if (ModelState.IsValid)
            {
                var brand = new Brand
                {
                    BrandName = model.BrandName,
                    Slug = model.Slug,
                    CategoryID = model.CategoryID ?? 1,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.Now
                };

                if (string.IsNullOrEmpty(brand.Slug))
                {
                    brand.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.BrandName);
                }

                _unitOfWork.Brands.Add(brand);
                _unitOfWork.Save();

                TempData["Success"] = "Thêm thương hiệu thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var brand = _unitOfWork.Brands.GetById(id);
            if (brand == null) return HttpNotFound();

            var model = new AdminBrandViewModel
            {
                BrandID = brand.BrandID,
                BrandName = brand.BrandName,
                Slug = brand.Slug,
                CategoryID = brand.CategoryID,
                IsActive = brand.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AdminBrandViewModel model)
        {
            if (ModelState.IsValid)
            {
                var brand = _unitOfWork.Brands.GetById(model.BrandID);
                if (brand == null) return HttpNotFound();

                brand.BrandName = model.BrandName;
                brand.Slug = model.Slug;
                brand.CategoryID = model.CategoryID ?? 1;
                brand.IsActive = model.IsActive;

                if (string.IsNullOrEmpty(brand.Slug))
                {
                    brand.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.BrandName);
                }

                _unitOfWork.Brands.Update(brand);
                _unitOfWork.Save();

                TempData["Success"] = "Cập nhật thương hiệu thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var brand = _unitOfWork.Brands.GetById(id);
            if (brand == null) return HttpNotFound();

            brand.IsActive = false;
            _unitOfWork.Brands.Update(brand);
            _unitOfWork.Save();

            TempData["Success"] = "Đã xóa thương hiệu.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
