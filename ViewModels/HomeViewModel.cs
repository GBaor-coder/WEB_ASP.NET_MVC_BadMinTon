using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_Badminton.ViewModels
{
    public class HomeViewModel
    {
        public List<ProductViewModel> NewProducts { get; set; }
        public List<ProductViewModel> BestSellingProducts { get; set; }
        public List<ProductViewModel> SaleProducts { get; set; }
        public List<CategoryViewModel> Categories { get; set; }
        public List<BrandViewModel> Brands { get; set; }
        public List<PostViewModel> LatestPosts { get; set; }
        public List<ProductViewModel> FeaturedProducts { get; set; }

        public HomeViewModel()
        {
            NewProducts = new List<ProductViewModel>();
            BestSellingProducts = new List<ProductViewModel>();
            SaleProducts = new List<ProductViewModel>();
            Categories = new List<CategoryViewModel>();
            Brands = new List<BrandViewModel>();
            LatestPosts = new List<PostViewModel>();
            FeaturedProducts = new List<ProductViewModel>();
        }
    }
}
