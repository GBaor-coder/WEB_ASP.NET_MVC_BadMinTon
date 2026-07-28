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
    public class NewsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public NewsController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string keyword, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.Posts.Query();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.Title.Contains(keyword));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var posts = query.OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new AdminPostListViewModel
            {
                Posts = posts.Select(p => new AdminPostViewModel
                {
                    PostID = p.PostID,
                    Title = p.Title,
                    Excerpt = p.Excerpt,
                    Thumbnail = p.Thumbnail,
                    AuthorID = p.AuthorID,
                    CategoryName = p.CategoryName,
                    Slug = p.Slug,
                    Featured = p.Featured,
                    IsActive = p.IsActive,
                    ViewCount = p.ViewCount,
                    CreatedAt = p.CreatedAt
                }).ToList(),
                Search = keyword,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "News",
                    Area = "Admin"
                }
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View(new AdminPostViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AdminPostViewModel model, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                var post = new Post
                {
                    Title = model.Title,
                    Excerpt = model.Excerpt,
                    Content = model.Content,
                    AuthorID = 1,
                    CategoryName = model.CategoryName,
                    Slug = model.Slug,
                    Featured = model.Featured,
                    IsActive = model.IsActive,
                    ViewCount = 0,
                    CreatedAt = DateTime.Now
                };

                if (string.IsNullOrEmpty(post.Slug))
                {
                    post.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.Title);
                }

                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    var imageUrl = ImageHelper.SaveUploadedFile(imageFile, "Posts");
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        post.Thumbnail = imageUrl;
                    }
                }

                _unitOfWork.Posts.Add(post);
                _unitOfWork.Save();

                TempData["Success"] = "Thêm bài viết thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var post = _unitOfWork.Posts.GetById(id);
            if (post == null) return HttpNotFound();

            var model = new AdminPostViewModel
            {
                PostID = post.PostID,
                Title = post.Title,
                Excerpt = post.Excerpt,
                Content = post.Content,
                Thumbnail = post.Thumbnail,
                AuthorID = post.AuthorID,
                CategoryName = post.CategoryName,
                Slug = post.Slug,
                Featured = post.Featured,
                IsActive = post.IsActive,
                ViewCount = post.ViewCount,
                CreatedAt = post.CreatedAt
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AdminPostViewModel model, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                var post = _unitOfWork.Posts.GetById(model.PostID);
                if (post == null) return HttpNotFound();

                post.Title = model.Title;
                post.Excerpt = model.Excerpt;
                post.Content = model.Content;
                post.AuthorID = model.AuthorID;
                post.CategoryName = model.CategoryName;
                post.Slug = model.Slug;
                post.Featured = model.Featured;
                post.IsActive = model.IsActive;
                post.UpdatedAt = DateTime.Now;

                if (string.IsNullOrEmpty(post.Slug))
                {
                    post.Slug = Web_Badminton.Helpers.SlugHelper.ToSlug(model.Title);
                }

                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    if (!string.IsNullOrEmpty(post.Thumbnail))
                    {
                        ImageHelper.DeleteUploadedFile(post.Thumbnail);
                    }
                    var imageUrl = ImageHelper.SaveUploadedFile(imageFile, "Posts");
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        post.Thumbnail = imageUrl;
                    }
                }

                _unitOfWork.Posts.Update(post);
                _unitOfWork.Save();

                TempData["Success"] = "Cập nhật bài viết thành công!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var post = _unitOfWork.Posts.GetById(id);
            if (post == null) return HttpNotFound();

            _unitOfWork.Posts.Delete(post);
            _unitOfWork.Save();

            TempData["Success"] = "Đã xóa bài viết.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
