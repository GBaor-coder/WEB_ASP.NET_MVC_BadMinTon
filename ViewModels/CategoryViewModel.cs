using System.Collections.Generic;

namespace Web_Badminton.ViewModels
{
    public class CategoryViewModel
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public int ProductCount { get; set; }
        public string Slug { get; set; }
        public int SortOrder { get; set; }
        public int? ParentCategoryID { get; set; }
    }

    public class CategoryListViewModel
    {
        public List<CategoryViewModel> Categories { get; set; }

        public CategoryListViewModel()
        {
            Categories = new List<CategoryViewModel>();
        }
    }

    public class BrandViewModel
    {
        public int BrandID { get; set; }
        public string BrandName { get; set; }
        public bool IsActive { get; set; }
        public int ProductCount { get; set; }
        public string Slug { get; set; }
        public int? CategoryID { get; set; }
    }

    public class BrandListViewModel
    {
        public List<BrandViewModel> Brands { get; set; }

        public BrandListViewModel()
        {
            Brands = new List<BrandViewModel>();
        }
    }
}
