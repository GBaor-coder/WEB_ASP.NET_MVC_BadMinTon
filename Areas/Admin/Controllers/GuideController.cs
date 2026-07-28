using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    public class GuideController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public GuideController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string keyword, int? categoryId, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.GuideContents.Query().Include(g => g.GuideCategory);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(g => g.Title.Contains(keyword));
            }
            if (categoryId.HasValue)
            {
                query = query.Where(g => g.GuideCategoryID == categoryId.Value);
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var guides = query.OrderByDescending(g => g.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new AdminGuideListViewModel
            {
                Guides = guides.Select(g => new AdminGuideViewModel
                {
                    GuideContentID = g.GuideContentID,
                    Title = g.Title,
                    Slug = g.Slug,
                    Content = g.Content,
                    GuideCategoryID = g.GuideCategoryID,
                    CategoryName = g.GuideCategory != null ? g.GuideCategory.CategoryName : "N/A",
                    CreatedAt = g.CreatedAt
                }).ToList(),
                Search = keyword,
                CategoryId = categoryId,
                GuideCategories = new SelectList(_unitOfWork.GuideCategories.GetAll(), "GuideCategoryID", "CategoryName", categoryId),
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "Guide",
                    Area = "Admin"
                }
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            var model = new AdminGuideViewModel
            {
                GuideCategories = new SelectList(_unitOfWork.GuideCategories.GetAll(), "GuideCategoryID", "CategoryName")
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AdminGuideViewModel model)
        {
            if (ModelState.IsValid)
            {
                var guide = new GuideContent
                {
                    Title = model.Title,
                    GuideCategoryID = model.GuideCategoryID,
                    Content = model.Content,
                    Slug = model.Slug,
                    CreatedAt = DateTime.Now
                };

                if (string.IsNullOrEmpty(guide.Slug))
                {
                    guide.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.Title);
                }

                _unitOfWork.GuideContents.Add(guide);
                _unitOfWork.Save();

                TempData["Success"] = "Thêm hướng dẫn thành công!";
                return RedirectToAction("Index");
            }

            model.GuideCategories = new SelectList(_unitOfWork.GuideCategories.GetAll(), "GuideCategoryID", "CategoryName", model.GuideCategoryID);
            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var guide = _unitOfWork.GuideContents.GetById(id);
            if (guide == null) return HttpNotFound();

            var model = new AdminGuideViewModel
            {
                GuideContentID = guide.GuideContentID,
                Title = guide.Title,
                Slug = guide.Slug,
                Content = guide.Content,
                GuideCategoryID = guide.GuideCategoryID,
                CreatedAt = guide.CreatedAt,
                GuideCategories = new SelectList(_unitOfWork.GuideCategories.GetAll(), "GuideCategoryID", "CategoryName", guide.GuideCategoryID)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AdminGuideViewModel model)
        {
            if (ModelState.IsValid)
            {
                var guide = _unitOfWork.GuideContents.GetById(model.GuideContentID);
                if (guide == null) return HttpNotFound();

                guide.Title = model.Title;
                guide.GuideCategoryID = model.GuideCategoryID;
                guide.Content = model.Content;
                guide.Slug = model.Slug;
                guide.UpdatedAt = DateTime.Now;

                if (string.IsNullOrEmpty(guide.Slug))
                {
                    guide.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.Title);
                }

                _unitOfWork.GuideContents.Update(guide);
                _unitOfWork.Save();

                TempData["Success"] = "Cập nhật hướng dẫn thành công!";
                return RedirectToAction("Index");
            }

            model.GuideCategories = new SelectList(_unitOfWork.GuideCategories.GetAll(), "GuideCategoryID", "CategoryName", model.GuideCategoryID);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var guide = _unitOfWork.GuideContents.GetById(id);
            if (guide == null) return HttpNotFound();

            _unitOfWork.GuideContents.Delete(guide);
            _unitOfWork.Save();

            TempData["Success"] = "Đã xóa hướng dẫn.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
