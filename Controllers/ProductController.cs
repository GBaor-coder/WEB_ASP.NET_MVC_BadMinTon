using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Web_Badminton.Models;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Controllers
{
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private const int PageSize = 12;

        public ActionResult Index(
            string keyword,
            int? categoryId,
            int? brandId,
            string sortBy,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1)
        {
            var query = _unitOfWork.Products.Query()
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(p =>
                    p.ProductName.ToLower().Contains(keyword) ||
                    (p.Description != null && p.Description.ToLower().Contains(keyword)));
            }

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryID == categoryId.Value);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandID == brandId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            query = ApplySorting(query, sortBy);

            int totalItems = query.Count();

            var products = query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var productViewModels = products.Select(p => MapToProductViewModel(p)).ToList();

            var categories = _unitOfWork.Categories.Query().Where(c => c.IsActive).ToList();
            var brands = _unitOfWork.Brands.Query().Where(b => b.IsActive).ToList();

            var viewModel = new ProductListViewModel
            {
                Products = productViewModels,
                Categories = categories.Select(c => new CategoryViewModel
                {
                    CategoryID = c.CategoryID,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    IsActive = c.IsActive,
                    SortOrder = c.SortOrder,
                    ParentCategoryID = c.ParentCategoryID,
                    ProductCount = _unitOfWork.Products.Count(p => p.CategoryID == c.CategoryID && p.IsActive)
                }).ToList(),
                Brands = brands.Select(b => new BrandViewModel
                {
                    BrandID = b.BrandID,
                    BrandName = b.BrandName,
                    Slug = b.Slug,
                    CategoryID = b.CategoryID,
                    IsActive = b.IsActive,
                    ProductCount = _unitOfWork.Products.Count(p => p.BrandID == b.BrandID && p.IsActive)
                }).ToList(),
                SearchKeyword = keyword,
                CategoryId = categoryId,
                BrandId = brandId,
                SortBy = sortBy,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Pagination = PaginationViewModel.Create(totalItems, page, PageSize)
            };

            return View(viewModel);
        }

        public ActionResult Detail(int? id)
        {
            if (!id.HasValue)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var product = _unitOfWork.Products.Query()
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.ProductID == id.Value && p.IsActive);

            if (product == null)
                return HttpNotFound();

            product.ViewCount = product.ViewCount + 1;
            _unitOfWork.Products.Update(product);
            _unitOfWork.Save();

            var productImages = product.ProductImages
                .OrderBy(pi => pi.DisplayOrder)
                .ToList();

            var category = _unitOfWork.Categories.GetById(product.CategoryID);
            var brand = product.BrandID.HasValue ? _unitOfWork.Brands.GetById(product.BrandID.Value) : null;

            var relatedProducts = _unitOfWork.Products.Query()
                .Include(p => p.ProductImages)
                .Where(p => p.CategoryID == product.CategoryID && p.ProductID != product.ProductID && p.IsActive)
                .OrderBy(p => Guid.NewGuid())
                .Take(4)
                .ToList();

            var defaultImage = productImages.OrderBy(i => i.DisplayOrder).FirstOrDefault();

            var viewModel = new ProductDetailViewModel
            {
                Product = new ProductViewModel
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    Content = product.Content,
                    Price = product.Price,
                    SalePrice = product.SalePrice,
                    Quantity = product.Quantity,
                    SKU = product.SKU,
                    Thumbnail = product.Thumbnail,
                    Slug = product.Slug,
                    Featured = product.Featured,
                    ViewCount = product.ViewCount,
                    IsActive = product.IsActive,
                    CategoryID = product.CategoryID,
                    BrandID = product.BrandID,
                    CategoryName = category?.CategoryName ?? string.Empty,
                    BrandName = brand?.BrandName ?? string.Empty,
                    ImageUrl = defaultImage?.ImageUrl ?? string.Empty,
                    CreatedAt = product.CreatedAt
                },
                Images = productImages.Select(pi => new ProductImageViewModel
                {
                    ImageID = pi.ImageID,
                    ProductID = pi.ProductID,
                    ImageUrl = pi.ImageUrl,
                    DisplayOrder = pi.DisplayOrder
                }).ToList(),
                RelatedProducts = relatedProducts.Select(p => MapToProductViewModel(p)).ToList()
            };

            return View(viewModel);
        }

        [HttpGet]
        public ActionResult Search(string keyword, int page = 1)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return RedirectToAction("Index");

            keyword = keyword.Trim();

            var query = _unitOfWork.Products.Query()
                .Where(p => p.IsActive &&
                    (p.ProductName.ToLower().Contains(keyword.ToLower()) ||
                     (p.Description != null && p.Description.ToLower().Contains(keyword.ToLower()))));

            int totalItems = query.Count();

            var products = query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var productViewModels = products.Select(p => MapToProductViewModel(p)).ToList();

            var viewModel = new ProductListViewModel
            {
                Products = productViewModels,
                SearchKeyword = keyword,
                Pagination = PaginationViewModel.Create(totalItems, page, PageSize)
            };

            if (Request.IsAjaxRequest())
            {
                var html = RenderPartialViewToString("_ProductGrid", viewModel);
                return Json(new
                {
                    success = true,
                    html = html,
                    totalPages = (int)Math.Ceiling((double)totalItems / PageSize),
                    currentPage = page,
                    totalItems = totalItems
                }, JsonRequestBehavior.AllowGet);
            }

            return View("Index", viewModel);
        }

        public ActionResult Filter(
            int? categoryId,
            int? brandId,
            string sortBy,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1)
        {
            var query = _unitOfWork.Products.Query()
                .Where(p => p.IsActive);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryID == categoryId.Value);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandID == brandId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            query = ApplySorting(query, sortBy);

            int totalItems = query.Count();

            var products = query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var productViewModels = products.Select(p => MapToProductViewModel(p)).ToList();

            var viewModel = new ProductListViewModel
            {
                Products = productViewModels,
                CategoryId = categoryId,
                BrandId = brandId,
                SortBy = sortBy,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Pagination = PaginationViewModel.Create(totalItems, page, PageSize)
            };

            if (Request.IsAjaxRequest())
            {
                var html = RenderPartialViewToString("_ProductGrid", viewModel);
                return Json(new
                {
                    success = true,
                    html = html,
                    totalPages = (int)Math.Ceiling((double)totalItems / PageSize),
                    currentPage = page,
                    totalItems = totalItems
                }, JsonRequestBehavior.AllowGet);
            }

            return RedirectToAction("Index", new
            {
                categoryId,
                brandId,
                sortBy,
                minPrice,
                maxPrice,
                page
            });
        }

        [HttpGet]
        public JsonResult GetProductCount(int? categoryId, int? brandId)
        {
            var query = _unitOfWork.Products.Query()
                .Where(p => p.IsActive);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryID == categoryId.Value);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandID == brandId.Value);

            int count = query.Count();

            return Json(new { count = count }, JsonRequestBehavior.AllowGet);
        }

        private IQueryable<Product> ApplySorting(IQueryable<Product> query, string sortBy)
        {
            switch (sortBy?.ToLower())
            {
                case "price-asc":
                    return query.OrderBy(p => p.Price);
                case "price-desc":
                    return query.OrderByDescending(p => p.Price);
                case "bestselling":
                    return query.OrderByDescending(p => p.ViewCount);
                case "newest":
                default:
                    return query.OrderByDescending(p => p.CreatedAt);
            }
        }

        private ProductViewModel MapToProductViewModel(Product product)
        {
            var defaultImage = product.ProductImages?
                .OrderBy(i => i.DisplayOrder)
                .FirstOrDefault();

            var category = product.Category;
            var brand = product.Brand;

            return new ProductViewModel
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Description = product.Description,
                Content = product.Content,
                Price = product.Price,
                SalePrice = product.SalePrice,
                Quantity = product.Quantity,
                SKU = product.SKU,
                Thumbnail = product.Thumbnail,
                Slug = product.Slug,
                Featured = product.Featured,
                ViewCount = product.ViewCount,
                IsActive = product.IsActive,
                CategoryID = product.CategoryID,
                BrandID = product.BrandID,
                CategoryName = category?.CategoryName ?? string.Empty,
                BrandName = brand?.BrandName ?? string.Empty,
                ImageUrl = defaultImage?.ImageUrl ?? string.Empty,
                CreatedAt = product.CreatedAt
            };
        }

        private string RenderPartialViewToString(string viewName, object model)
        {
            ViewData.Model = model;

            using (var sw = new System.IO.StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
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
