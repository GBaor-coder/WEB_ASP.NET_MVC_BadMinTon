using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace Web_Badminton.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int PendingOrders { get; set; }
        public int NewContacts { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal WeeklyRevenue { get; set; }
        public List<MonthlyRevenueViewModel> MonthlyRevenues { get; set; }
        public List<OrderViewModel> RecentOrders { get; set; }
        public List<TopProductViewModel> TopProducts { get; set; }
        public List<RecentCustomerViewModel> RecentCustomers { get; set; }
        public List<RevenueByCategoryViewModel> RevenueByCategory { get; set; }

        public DashboardViewModel()
        {
            MonthlyRevenues = new List<MonthlyRevenueViewModel>();
            RecentOrders = new List<OrderViewModel>();
            TopProducts = new List<TopProductViewModel>();
            RecentCustomers = new List<RecentCustomerViewModel>();
            RevenueByCategory = new List<RevenueByCategoryViewModel>();
        }
    }

    public class MonthlyRevenueViewModel
    {
        public string Month { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class TopProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
        public int Quantity { get; set; }
    }

    public class RecentCustomerViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Avatar { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class RevenueByCategoryViewModel
    {
        public string CategoryName { get; set; }
        public decimal Revenue { get; set; }
        public int ProductCount { get; set; }
    }

    public class AdminProductViewModel
    {
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm không được quá 200 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int CategoryID { get; set; }

        [Display(Name = "Thương hiệu")]
        public int? BrandID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá khuyến mãi phải lớn hơn 0")]
        [Display(Name = "Giá khuyến mãi")]
        public decimal? SalePrice { get; set; }

        [Display(Name = "Mô tả chi tiết")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng tồn kho")]
        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [StringLength(50)]
        [Display(Name = "Mã SKU")]
        public string SKU { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; }

        [Display(Name = "Nổi bật")]
        public bool Featured { get; set; }

        [Display(Name = "Ảnh chính")]
        public string Thumbnail { get; set; }

        [Display(Name = "Đường dẫn")]
        public string Slug { get; set; }

        [Display(Name = "Nội dung")]
        public string Content { get; set; }

        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<ProductImageViewModel> Images { get; set; }

        public SelectList Categories { get; set; }
        public SelectList Brands { get; set; }

        public AdminProductViewModel()
        {
            Images = new List<ProductImageViewModel>();
            Categories = new SelectList(Enumerable.Empty<SelectListItem>());
            Brands = new SelectList(Enumerable.Empty<SelectListItem>());
            IsActive = true;
        }
    }

    public class AdminCategoryViewModel
    {
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được quá 100 ký tự")]
        [Display(Name = "Tên danh mục")]
        public string CategoryName { get; set; }

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Display(Name = "Hình ảnh")]
        public string ImageUrl { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; }

        public int ProductCount { get; set; }

        [Display(Name = "Đường dẫn")]
        public string Slug { get; set; }

        [Display(Name = "Thứ tự")]
        public int SortOrder { get; set; }

        [Display(Name = "Danh mục cha")]
        public int? ParentCategoryID { get; set; }
    }

    public class AdminBrandViewModel
    {
        public int BrandID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thương hiệu")]
        [StringLength(100, ErrorMessage = "Tên thương hiệu không được quá 100 ký tự")]
        [Display(Name = "Tên thương hiệu")]
        public string BrandName { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; }

        public int ProductCount { get; set; }

        [Display(Name = "Đường dẫn")]
        public string Slug { get; set; }

        [Display(Name = "Danh mục")]
        public int? CategoryID { get; set; }
    }

    public class AdminPostViewModel
    {
        public int PostID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được quá 200 ký tự")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; }

        [StringLength(500)]
        [Display(Name = "Tóm tắt")]
        public string Excerpt { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public string Thumbnail { get; set; }

        [Display(Name = "Tác giả")]
        public int AuthorID { get; set; }

        [Display(Name = "Danh mục")]
        public string CategoryName { get; set; }

        [Display(Name = "Đường dẫn")]
        public string Slug { get; set; }

        [Display(Name = "Nổi bật")]
        public bool Featured { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; }

        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class AdminGuideViewModel
    {
        public int GuideContentID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được quá 200 ký tự")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int GuideCategoryID { get; set; }

        [Display(Name = "Tên danh mục")]
        public string CategoryName { get; set; }

        [Display(Name = "Đường dẫn")]
        public string Slug { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public SelectList GuideCategories { get; set; }

        public AdminGuideViewModel()
        {
            GuideCategories = new SelectList(Enumerable.Empty<SelectListItem>());
        }
    }

    public class AdminUserViewModel
    {
        public int UserID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; }

        [Phone]
        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [StringLength(500)]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }

        [Display(Name = "Vai trò")]
        public string RoleName { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; }

        public string Avatar { get; set; }
        public string Gender { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class AdminContactViewModel
    {
        public int ContactID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200)]
        [Display(Name = "Tiêu đề")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [StringLength(2000)]
        [Display(Name = "Nội dung")]
        public string MessageContent { get; set; }

        public string IPAddress { get; set; }
        public string UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }

        public string CreatedDateFormatted
        {
            get { return CreatedAt.ToString("dd/MM/yyyy HH:mm"); }
        }
    }

    public class AdminContactListViewModel
    {
        public List<AdminContactViewModel> Contacts { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public string SearchKeyword { get; set; }

        public AdminContactListViewModel()
        {
            Contacts = new List<AdminContactViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class AdminProductListViewModel
    {
        public List<AdminProductViewModel> Products { get; set; }
        public string Search { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public SelectList Categories { get; set; }
        public SelectList Brands { get; set; }
        public PaginationViewModel Pagination { get; set; }

        public AdminProductListViewModel()
        {
            Products = new List<AdminProductViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class AdminCategoryListViewModel
    {
        public List<AdminCategoryViewModel> Categories { get; set; }
        public string Search { get; set; }
        public PaginationViewModel Pagination { get; set; }

        public AdminCategoryListViewModel()
        {
            Categories = new List<AdminCategoryViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class AdminBrandListViewModel
    {
        public List<AdminBrandViewModel> Brands { get; set; }
        public string Search { get; set; }
        public PaginationViewModel Pagination { get; set; }

        public AdminBrandListViewModel()
        {
            Brands = new List<AdminBrandViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class AdminOrderViewModel
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public string OrderCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string ShippingAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public string OrderStatus { get; set; }
        public string Note { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<OrderDetailItemViewModel> OrderDetails { get; set; }

        public string OrderDateFormatted
        {
            get { return CreatedAt.ToString("dd/MM/yyyy HH:mm"); }
        }

        public string StatusBadgeClass
        {
            get
            {
                switch (OrderStatus?.ToLower())
                {
                    case "pending": return "badge bg-warning text-dark";
                    case "confirmed": return "badge bg-info";
                    case "processing": return "badge bg-info";
                    case "shipping": return "badge bg-primary";
                    case "delivered": return "badge bg-success";
                    case "cancelled": return "badge bg-danger";
                    default: return "badge bg-secondary";
                }
            }
        }

        public string StatusText
        {
            get
            {
                switch (OrderStatus?.ToLower())
                {
                    case "pending": return "Chờ xử lý";
                    case "confirmed": return "Đã xác nhận";
                    case "processing": return "Đang xử lý";
                    case "shipping": return "Đang giao";
                    case "delivered": return "Đã giao";
                    case "cancelled": return "Đã hủy";
                    default: return OrderStatus;
                }
            }
        }

        public AdminOrderViewModel()
        {
            OrderDetails = new List<OrderDetailItemViewModel>();
        }
    }

    public class OrderDetailItemViewModel
    {
        public int OrderDetailID { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class AdminOrderListViewModel
    {
        public List<AdminOrderViewModel> Orders { get; set; }
        public string Search { get; set; }
        public string StatusFilter { get; set; }
        public PaginationViewModel Pagination { get; set; }

        public AdminOrderListViewModel()
        {
            Orders = new List<AdminOrderViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class AdminUserListViewModel
    {
        public List<AdminUserViewModel> Users { get; set; }
        public string Search { get; set; }
        public string RoleFilter { get; set; }
        public SelectList Roles { get; set; }
        public PaginationViewModel Pagination { get; set; }

        public AdminUserListViewModel()
        {
            Users = new List<AdminUserViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class AdminPostListViewModel
    {
        public List<AdminPostViewModel> Posts { get; set; }
        public string Search { get; set; }
        public PaginationViewModel Pagination { get; set; }

        public AdminPostListViewModel()
        {
            Posts = new List<AdminPostViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class AdminGuideListViewModel
    {
        public List<AdminGuideViewModel> Guides { get; set; }
        public string Search { get; set; }
        public int? CategoryId { get; set; }
        public SelectList GuideCategories { get; set; }
        public PaginationViewModel Pagination { get; set; }

        public AdminGuideListViewModel()
        {
            Guides = new List<AdminGuideViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class OrderSummaryViewModel
    {
        public int OrderID { get; set; }
        public string OrderCode { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
