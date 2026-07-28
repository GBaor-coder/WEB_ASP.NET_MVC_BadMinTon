using System;
using System.Collections.Generic;

namespace Web_Badminton.ViewModels
{
    public class PaginationViewModel
    {
        public int PageNumber { get; set; }
        public int CurrentPage
        {
            get { return PageNumber; }
            set { PageNumber = value; }
        }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; }
        public string Action { get; set; }
        public string Controller { get; set; }
        public string Area { get; set; }
        public string SearchKeyword { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string SortBy { get; set; }
        public Dictionary<string, string> RouteValues { get; set; }

        public PaginationViewModel()
        {
            PageNumber = 1;
            PageSize = 12;
            RouteValues = new Dictionary<string, string>();
        }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public List<int> PageNumbers
        {
            get
            {
                var pages = new List<int>();
                int start = Math.Max(1, PageNumber - 2);
                int end = Math.Min(TotalPages, PageNumber + 2);
                for (int i = start; i <= end; i++)
                {
                    pages.Add(i);
                }
                return pages;
            }
        }

        public static PaginationViewModel Create(int totalItems, int currentPage, int pageSize = 12)
        {
            return new PaginationViewModel
            {
                TotalItems = totalItems,
                PageNumber = currentPage,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalItems / pageSize)
            };
        }
    }
}
