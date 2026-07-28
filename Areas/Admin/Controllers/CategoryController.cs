using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Badminton.Filters;
using Web_Badminton.Helpers;
using Web_Badminton.Models;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Areas.Admin.Controllers
{
    [AdminAuthorizationFilter]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string keyword, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.Categories.Query();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(c => c.CategoryName.Contains(keyword));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var categories = query.OrderBy(c => c.SortOrder)
                .ThenByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new AdminCategoryListViewModel
            {
                Categories = categories.Select(c => new AdminCategoryViewModel
                {
                    CategoryID = c.CategoryID,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    IsActive = c.IsActive,
                    Slug = c.Slug,
                    SortOrder = c.SortOrder,
                    ParentCategoryID = c.ParentCategoryID,
                    ProductCount = _unitOfWork.Products.Count(p => p.CategoryID == c.CategoryID)
                }).ToList(),
                Search = keyword,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "Category",
                    Area = "Admin"
                }
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View(new AdminCategoryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AdminCategoryViewModel model, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                var category = new Category
                {
                    CategoryName = model.CategoryName,
                    Description = model.Description,
                    IsActive = model.IsActive,
                    Slug = model.Slug,
                    SortOrder = model.SortOrder,
                    ParentCategoryID = model.ParentCategoryID,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                if (string.IsNullOrEmpty(category.Slug))
                {
                    category.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.CategoryName);
                }

                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    var imageUrl = ImageHelper.SaveUploadedFile(imageFile, "Categories");
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        category.ImageUrl = imageUrl;
                    }
                }

                _unitOfWork.Categories.Add(category);
                _unitOfWork.Save();

                TempData["Success"] = "Thêm danh mục thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var category = _unitOfWork.Categories.GetById(id);
            if (category == null) return HttpNotFound();

            var model = new AdminCategoryViewModel
            {
                CategoryID = category.CategoryID,
                CategoryName = category.CategoryName,
                Description = category.Description,
                ImageUrl = category.ImageUrl,
                IsActive = category.IsActive,
                Slug = category.Slug,
                SortOrder = category.SortOrder,
                ParentCategoryID = category.ParentCategoryID
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AdminCategoryViewModel model, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                var category = _unitOfWork.Categories.GetById(model.CategoryID);
                if (category == null) return HttpNotFound();

                category.CategoryName = model.CategoryName;
                category.Description = model.Description;
                category.IsActive = model.IsActive;
                category.Slug = model.Slug;
                category.SortOrder = model.SortOrder;
                category.ParentCategoryID = model.ParentCategoryID;
                category.UpdatedAt = DateTime.Now;

                if (string.IsNullOrEmpty(category.Slug))
                {
                    category.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.CategoryName);
                }

                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    if (!string.IsNullOrEmpty(category.ImageUrl))
                    {
                        ImageHelper.DeleteUploadedFile(category.ImageUrl);
                    }
                    var imageUrl = ImageHelper.SaveUploadedFile(imageFile, "Categories");
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        category.ImageUrl = imageUrl;
                    }
                }

                _unitOfWork.Categories.Update(category);
                _unitOfWork.Save();

                TempData["Success"] = "Cập nhật danh mục thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var category = _unitOfWork.Categories.GetById(id);
            if (category == null) return HttpNotFound();

            category.IsActive = false;
            category.UpdatedAt = DateTime.Now;
            _unitOfWork.Categories.Update(category);
            _unitOfWork.Save();

            TempData["Success"] = "Đã xóa danh mục.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
