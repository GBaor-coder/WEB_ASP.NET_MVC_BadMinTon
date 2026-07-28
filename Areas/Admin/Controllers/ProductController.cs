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
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public ActionResult Index(string keyword, int? categoryId, int? brandId, int page = 1)
        {
            int pageSize = 10;
            var query = _unitOfWork.Products.Query()
                .Include(p => p.Category)
                .Include(p => p.Brand);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.ProductName.Contains(keyword));
            }
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryID == categoryId.Value);
            }
            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandID == brandId.Value);
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages > 0 ? totalPages : 1));

            var products = query.OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var viewModel = products.Select(p =>
            {
                var firstImage = _unitOfWork.ProductImages.Query()
                    .Where(pi => pi.ProductID == p.ProductID)
                    .OrderBy(pi => pi.DisplayOrder)
                    .Select(pi => pi.ImageUrl)
                    .FirstOrDefault();
                return new AdminProductViewModel
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    CategoryID = p.CategoryID,
                    BrandID = p.BrandID,
                    Price = p.Price,
                    SalePrice = p.SalePrice,
                    Quantity = p.Quantity,
                    SKU = p.SKU,
                    IsActive = p.IsActive,
                    Thumbnail = firstImage
                };
            }).ToList();

            var model = new AdminProductListViewModel
            {
                Products = viewModel,
                Search = keyword,
                CategoryId = categoryId,
                BrandId = brandId,
                Categories = new SelectList(_unitOfWork.Categories.Find(c => c.IsActive), "CategoryID", "CategoryName", categoryId),
                Brands = new SelectList(_unitOfWork.Brands.Find(b => b.IsActive), "BrandID", "BrandName", brandId),
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    TotalItems = totalItems,
                    PageSize = pageSize,
                    Action = "Index",
                    Controller = "Product",
                    Area = "Admin"
                }
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            var model = new AdminProductViewModel
            {
                Categories = new SelectList(_unitOfWork.Categories.Find(c => c.IsActive), "CategoryID", "CategoryName"),
                Brands = new SelectList(_unitOfWork.Brands.Find(b => b.IsActive), "BrandID", "BrandName")
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AdminProductViewModel model, HttpPostedFileBase[] imageFiles)
        {
            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    ProductName = model.ProductName,
                    CategoryID = model.CategoryID,
                    BrandID = model.BrandID,
                    Price = model.Price,
                    SalePrice = model.SalePrice,
                    Description = model.Description,
                    Quantity = model.Quantity,
                    SKU = model.SKU,
                    IsActive = model.IsActive,
                    Featured = model.Featured,
                    Slug = model.Slug,
                    Content = model.Content,
                    Thumbnail = model.Thumbnail,
                    CreatedAt = DateTime.Now
                };

                _unitOfWork.Products.Add(product);
                _unitOfWork.Save();

                if (imageFiles != null && imageFiles.Length > 0)
                {
                    int displayOrder = 0;
                    foreach (var file in imageFiles)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            var imageUrl = ImageHelper.SaveUploadedFile(file, "Products");
                            if (!string.IsNullOrEmpty(imageUrl))
                            {
                                var productImage = new ProductImage
                                {
                                    ProductID = product.ProductID,
                                    ImageUrl = imageUrl,
                                    DisplayOrder = displayOrder
                                };
                                _unitOfWork.ProductImages.Add(productImage);
                                displayOrder++;
                            }
                        }
                    }
                    _unitOfWork.Save();
                }

                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            model.Categories = new SelectList(_unitOfWork.Categories.Find(c => c.IsActive), "CategoryID", "CategoryName", model.CategoryID);
            model.Brands = new SelectList(_unitOfWork.Brands.Find(b => b.IsActive), "BrandID", "BrandName", model.BrandID);
            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var product = _unitOfWork.Products.GetById(id);
            if (product == null) return HttpNotFound();

            var images = _unitOfWork.ProductImages.Find(pi => pi.ProductID == id)
                .OrderBy(pi => pi.DisplayOrder)
                .Select(i => new ProductImageViewModel
                {
                    ImageID = i.ImageID,
                    ImageUrl = i.ImageUrl,
                    DisplayOrder = i.DisplayOrder
                }).ToList();

            var model = new AdminProductViewModel
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                CategoryID = product.CategoryID,
                BrandID = product.BrandID,
                Price = product.Price,
                SalePrice = product.SalePrice,
                Description = product.Description,
                Quantity = product.Quantity,
                SKU = product.SKU,
                IsActive = product.IsActive,
                Featured = product.Featured,
                Slug = product.Slug,
                Content = product.Content,
                Thumbnail = product.Thumbnail,
                Images = images,
                Categories = new SelectList(_unitOfWork.Categories.Find(c => c.IsActive), "CategoryID", "CategoryName", product.CategoryID),
                Brands = new SelectList(_unitOfWork.Brands.Find(b => b.IsActive), "BrandID", "BrandName", product.BrandID)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AdminProductViewModel model, HttpPostedFileBase[] imageFiles)
        {
            if (ModelState.IsValid)
            {
                var product = _unitOfWork.Products.GetById(model.ProductID);
                if (product == null) return HttpNotFound();

                product.ProductName = model.ProductName;
                product.CategoryID = model.CategoryID;
                product.BrandID = model.BrandID;
                product.Price = model.Price;
                product.SalePrice = model.SalePrice;
                product.Description = model.Description;
                product.Quantity = model.Quantity;
                product.SKU = model.SKU;
                product.IsActive = model.IsActive;
                product.Featured = model.Featured;
                product.Slug = model.Slug;
                product.Content = model.Content;
                product.Thumbnail = model.Thumbnail;
                product.UpdatedAt = DateTime.Now;

                _unitOfWork.Products.Update(product);

                if (imageFiles != null && imageFiles.Length > 0)
                {
                    var existingImages = _unitOfWork.ProductImages.Find(pi => pi.ProductID == model.ProductID).ToList();
                    foreach (var img in existingImages)
                    {
                        ImageHelper.DeleteUploadedFile(img.ImageUrl);
                        _unitOfWork.ProductImages.Delete(img);
                    }

                    int displayOrder = 0;
                    foreach (var file in imageFiles)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            var imageUrl = ImageHelper.SaveUploadedFile(file, "Products");
                            if (!string.IsNullOrEmpty(imageUrl))
                            {
                                var productImage = new ProductImage
                                {
                                    ProductID = product.ProductID,
                                    ImageUrl = imageUrl,
                                    DisplayOrder = displayOrder
                                };
                                _unitOfWork.ProductImages.Add(productImage);
                                displayOrder++;
                            }
                        }
                    }
                }

                _unitOfWork.Save();
                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            model.Categories = new SelectList(_unitOfWork.Categories.Find(c => c.IsActive), "CategoryID", "CategoryName", model.CategoryID);
            model.Brands = new SelectList(_unitOfWork.Brands.Find(b => b.IsActive), "BrandID", "BrandName", model.BrandID);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var product = _unitOfWork.Products.GetById(id);
            if (product == null) return HttpNotFound();

            product.IsActive = false;
            product.UpdatedAt = DateTime.Now;
            _unitOfWork.Products.Update(product);
            _unitOfWork.Save();

            TempData["Success"] = "Đã xóa sản phẩm.";
            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            var product = _unitOfWork.Products.Query()
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.ProductID == id);
            if (product == null) return HttpNotFound();

            var images = _unitOfWork.ProductImages.Find(pi => pi.ProductID == id)
                .OrderBy(pi => pi.DisplayOrder)
                .Select(i => new ProductImageViewModel
                {
                    ImageID = i.ImageID,
                    ImageUrl = i.ImageUrl,
                    DisplayOrder = i.DisplayOrder
                }).ToList();

            var model = new AdminProductViewModel
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                CategoryID = product.CategoryID,
                BrandID = product.BrandID,
                Price = product.Price,
                SalePrice = product.SalePrice,
                Description = product.Description,
                Quantity = product.Quantity,
                SKU = product.SKU,
                IsActive = product.IsActive,
                Featured = product.Featured,
                Slug = product.Slug,
                Content = product.Content,
                Thumbnail = product.Thumbnail,
                ViewCount = product.ViewCount,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                Images = images
            };

            ViewBag.CategoryName = product.Category != null ? product.Category.CategoryName : "N/A";
            ViewBag.BrandName = product.Brand != null ? product.Brand.BrandName : "N/A";

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _unitOfWork.Dispose();
            base.Dispose(disposing);
        }
    }
}
