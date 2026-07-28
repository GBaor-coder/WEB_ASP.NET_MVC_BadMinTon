using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_Badminton.ViewModels
{
    public class ProductViewModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int? BrandID { get; set; }
        public string BrandName { get; set; }
        public decimal Price { get; set; }
        public decimal? SalePrice { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public string SKU { get; set; }
        public string ImageUrl { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool Featured { get; set; }
        public string Slug { get; set; }
        public string Content { get; set; }
        public string Thumbnail { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        public bool IsInStock
        {
            get { return Quantity > 0; }
        }

        public int DiscountPercent
        {
            get
            {
                if (SalePrice.HasValue && SalePrice.Value > 0 && Price > 0)
                {
                    return (int)Math.Round((1 - (double)SalePrice.Value / (double)Price) * 100);
                }
                return 0;
            }
        }

        public decimal DisplayPrice
        {
            get { return SalePrice.HasValue && SalePrice.Value > 0 ? SalePrice.Value : Price; }
        }

        public bool IsOnSale
        {
            get { return SalePrice.HasValue && SalePrice.Value > 0 && SalePrice.Value < Price; }
        }

        public string CreatedDateFormatted
        {
            get { return CreatedAt.ToString("dd/MM/yyyy"); }
        }
    }

    public class ProductListViewModel
    {
        public List<ProductViewModel> Products { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public string SearchKeyword { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? BrandId { get; set; }
        public string BrandName { get; set; }
        public string SortBy { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<CategoryViewModel> Categories { get; set; }
        public List<BrandViewModel> Brands { get; set; }

        public ProductListViewModel()
        {
            Products = new List<ProductViewModel>();
            Pagination = new PaginationViewModel();
            Categories = new List<CategoryViewModel>();
            Brands = new List<BrandViewModel>();
        }
    }

    public class ProductDetailViewModel
    {
        public ProductViewModel Product { get; set; }
        public List<ProductImageViewModel> Images { get; set; }
        public List<ProductViewModel> RelatedProducts { get; set; }
        public int Quantity { get; set; }

        public ProductDetailViewModel()
        {
            Product = new ProductViewModel();
            Images = new List<ProductImageViewModel>();
            RelatedProducts = new List<ProductViewModel>();
            Quantity = 1;
        }
    }

    public class ProductImageViewModel
    {
        public int ImageID { get; set; }
        public int ProductID { get; set; }
        public string ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
    }
}
