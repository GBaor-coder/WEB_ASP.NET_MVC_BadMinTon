using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Web_Badminton.Helpers;
using Web_Badminton.Models;
using Web_Badminton.Repositories;
using Web_Badminton.ViewModels;

namespace Web_Badminton.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public ActionResult Index()
        {
            try
            {
                var newProducts = _unitOfWork.Products.Query()
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(8)
                    .Include(p => p.ProductImages)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .ToList();

                var bestSellingProducts = _unitOfWork.Products.Query()
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.OrderDetails.Count)
                    .Take(8)
                    .Include(p => p.ProductImages)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .ToList();

                var saleProducts = _unitOfWork.Products.Query()
                    .Where(p => p.IsActive && p.SalePrice.HasValue && p.SalePrice.Value > 0)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(8)
                    .Include(p => p.ProductImages)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .ToList();

                var featuredProducts = _unitOfWork.Products.Query()
                    .Where(p => p.IsActive && p.Featured)
                    .OrderByDescending(p => p.ViewCount)
                    .Take(8)
                    .Include(p => p.ProductImages)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .ToList();

                var categories = _unitOfWork.Categories.Query()
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CategoryName)
                    .ToList();

                var brands = _unitOfWork.Brands.Query()
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.BrandName)
                    .ToList();

                var latestPosts = _unitOfWork.Posts.Query()
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(6)
                    .ToList();

                var model = new HomeViewModel
                {
                    NewProducts = newProducts.Select(MapToProductViewModel).ToList(),
                    BestSellingProducts = bestSellingProducts.Select(MapToProductViewModel).ToList(),
                    SaleProducts = saleProducts.Select(MapToProductViewModel).ToList(),
                    FeaturedProducts = featuredProducts.Select(MapToProductViewModel).ToList(),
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
                        ProductCount = c.Products.Count(p => p.IsActive)
                    }).ToList(),
                    Brands = brands.Select(b => new BrandViewModel
                    {
                        BrandID = b.BrandID,
                        BrandName = b.BrandName,
                        Slug = b.Slug,
                        CategoryID = b.CategoryID,
                        IsActive = b.IsActive,
                        ProductCount = b.Products.Count(p => p.IsActive)
                    }).ToList(),
                    LatestPosts = latestPosts.Select(p => new PostViewModel
                    {
                        PostID = p.PostID,
                        Title = p.Title,
                        Slug = p.Slug,
                        Excerpt = p.Excerpt,
                        Content = p.Content,
                        Thumbnail = p.Thumbnail,
                        AuthorID = p.AuthorID,
                        CategoryName = p.CategoryName,
                        Featured = p.Featured,
                        ViewCount = p.ViewCount,
                        IsActive = p.IsActive,
                        CreatedAt = p.CreatedAt
                    }).ToList()
                };

                return View(model);
            }
            catch
            {
                return View(new HomeViewModel());
            }
        }

        [HttpGet]
        public ActionResult Contact()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var contact = new Contact
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Subject = model.Subject,
                    MessageContent = model.MessageContent,
                    CreatedAt = DateTime.Now
                };

                _unitOfWork.Contacts.Add(contact);
                _unitOfWork.Save();

                TempData["SuccessMessage"] = "Gửi liên hệ thành công! Chúng tôi sẽ phản hồi bạn trong thời gian sớm nhất.";
                return RedirectToAction("Contact");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Đã xảy ra lỗi: " + ex.Message);
                return View(model);
            }
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult News(int page = 1)
        {
            try
            {
                var query = _unitOfWork.Posts.Query()
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.CreatedAt);

                var totalItems = query.Count();
                var posts = query
                    .Skip((page - 1) * 12)
                    .Take(12)
                    .ToList();

                var model = new PostListViewModel
                {
                    Posts = posts.Select(p => new PostViewModel
                    {
                        PostID = p.PostID,
                        Title = p.Title,
                        Slug = p.Slug,
                        Excerpt = p.Excerpt,
                        Content = p.Content,
                        Thumbnail = p.Thumbnail,
                        AuthorID = p.AuthorID,
                        CategoryName = p.CategoryName,
                        Featured = p.Featured,
                        ViewCount = p.ViewCount,
                        IsActive = p.IsActive,
                        CreatedAt = p.CreatedAt
                    }).ToList(),
                    Pagination = PaginationViewModel.Create(totalItems, page, 12)
                };

                return View(model);
            }
            catch
            {
                return View(new PostListViewModel
                {
                    Pagination = PaginationViewModel.Create(0, page, 12)
                });
            }
        }

        public ActionResult NewsDetail(int id)
        {
            try
            {
                var post = _unitOfWork.Posts.GetById(id);
                if (post == null || !post.IsActive)
                    return HttpNotFound();

                post.ViewCount++;
                _unitOfWork.Posts.Update(post);
                _unitOfWork.Save();

                var relatedPosts = _unitOfWork.Posts.Query()
                    .Where(p => p.IsActive && p.PostID != id)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(3)
                    .ToList();

                var model = new PostDetailViewModel
                {
                    Post = new PostViewModel
                    {
                        PostID = post.PostID,
                        Title = post.Title,
                        Slug = post.Slug,
                        Excerpt = post.Excerpt,
                        Content = post.Content,
                        Thumbnail = post.Thumbnail,
                        AuthorID = post.AuthorID,
                        CategoryName = post.CategoryName,
                        Featured = post.Featured,
                        ViewCount = post.ViewCount,
                        IsActive = post.IsActive,
                        CreatedAt = post.CreatedAt
                    },
                    RelatedPosts = relatedPosts.Select(p => new PostViewModel
                    {
                        PostID = p.PostID,
                        Title = p.Title,
                        Slug = p.Slug,
                        Excerpt = p.Excerpt,
                        Content = p.Content,
                        Thumbnail = p.Thumbnail,
                        AuthorID = p.AuthorID,
                        CategoryName = p.CategoryName,
                        Featured = p.Featured,
                        ViewCount = p.ViewCount,
                        IsActive = p.IsActive,
                        CreatedAt = p.CreatedAt
                    }).ToList()
                };

                return View(model);
            }
            catch
            {
                return HttpNotFound();
            }
        }

        public ActionResult Guides(int? categoryId, int page = 1)
        {
            try
            {
                var query = _unitOfWork.GuideContents.Query().AsQueryable();

                if (categoryId.HasValue)
                {
                    query = query.Where(g => g.GuideCategoryID == categoryId.Value);
                }

                query = query.OrderByDescending(g => g.CreatedAt);

                var totalItems = query.Count();
                var guides = query
                    .Skip((page - 1) * 12)
                    .Take(12)
                    .Include(g => g.GuideCategory)
                    .ToList();

                var categories = _unitOfWork.GuideCategories.Query()
                    .OrderBy(c => c.CategoryName)
                    .ToList();

                var model = new GuideListViewModel
                {
                    Guides = guides.Select(g => new GuideViewModel
                    {
                        GuideContentID = g.GuideContentID,
                        Title = g.Title,
                        Content = g.Content,
                        Slug = g.Slug,
                        GuideCategoryID = g.GuideCategoryID,
                        CategoryName = g.GuideCategory != null ? g.GuideCategory.CategoryName : "",
                        CreatedAt = g.CreatedAt
                    }).ToList(),
                    Categories = categories.Select(c => new GuideCategoryViewModel
                    {
                        GuideCategoryID = c.GuideCategoryID,
                        CategoryName = c.CategoryName,
                        Description = c.description,
                        GuideCount = c.GuideContents.Count
                    }).ToList(),
                    Pagination = PaginationViewModel.Create(totalItems, page, 12),
                    CategoryId = categoryId
                };

                return View(model);
            }
            catch
            {
                return View(new GuideListViewModel
                {
                    Pagination = PaginationViewModel.Create(0, page, 12),
                    CategoryId = categoryId
                });
            }
        }

        public ActionResult GuideDetail(int id)
        {
            try
            {
                var guide = _unitOfWork.GuideContents.GetById(id);
                if (guide == null)
                    return HttpNotFound();

                var currentCategory = _unitOfWork.GuideCategories.GetById(guide.GuideCategoryID);

                var relatedGuides = _unitOfWork.GuideContents.Query()
                    .Where(g => g.GuideCategoryID == guide.GuideCategoryID && g.GuideContentID != id)
                    .OrderByDescending(g => g.CreatedAt)
                    .Take(3)
                    .Include(g => g.GuideCategory)
                    .ToList();

                var model = new GuideDetailViewModel
                {
                    Guide = new GuideViewModel
                    {
                        GuideContentID = guide.GuideContentID,
                        Title = guide.Title,
                        Content = guide.Content,
                        Slug = guide.Slug,
                        GuideCategoryID = guide.GuideCategoryID,
                        CategoryName = guide.GuideCategory != null ? guide.GuideCategory.CategoryName : "",
                        CreatedAt = guide.CreatedAt
                    },
                    CurrentCategory = currentCategory != null ? new GuideCategoryViewModel
                    {
                        GuideCategoryID = currentCategory.GuideCategoryID,
                        CategoryName = currentCategory.CategoryName,
                        Description = currentCategory.description,
                        GuideCount = currentCategory.GuideContents.Count
                    } : null,
                    RelatedGuides = relatedGuides.Select(g => new GuideViewModel
                    {
                        GuideContentID = g.GuideContentID,
                        Title = g.Title,
                        Content = g.Content,
                        Slug = g.Slug,
                        GuideCategoryID = g.GuideCategoryID,
                        CategoryName = g.GuideCategory != null ? g.GuideCategory.CategoryName : "",
                        CreatedAt = g.CreatedAt
                    }).ToList()
                };

                return View(model);
            }
            catch
            {
                return HttpNotFound();
            }
        }

        private ProductViewModel MapToProductViewModel(Product product)
        {
            var defaultImage = product.ProductImages?
                .OrderBy(i => i.DisplayOrder)
                .FirstOrDefault();

            string imageUrl = defaultImage != null
                ? defaultImage.ImageUrl
                : ImageHelper.GetDefaultImage("product");

            return new ProductViewModel
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                CategoryID = product.CategoryID,
                CategoryName = product.Category != null ? product.Category.CategoryName : "",
                BrandID = product.BrandID,
                BrandName = product.Brand != null ? product.Brand.BrandName : "",
                Price = product.Price,
                SalePrice = product.SalePrice,
                Quantity = product.Quantity,
                SKU = product.SKU,
                Thumbnail = product.Thumbnail,
                Slug = product.Slug,
                Content = product.Content,
                Featured = product.Featured,
                ImageUrl = imageUrl,
                ViewCount = product.ViewCount,
                CreatedAt = product.CreatedAt,
                IsActive = product.IsActive
            };
        }
    }
}
