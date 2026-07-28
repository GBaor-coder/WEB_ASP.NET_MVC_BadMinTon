using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_Badminton.ViewModels
{
    public class GuideViewModel
    {
        public int GuideContentID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int GuideCategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Slug { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string CreatedDateFormatted
        {
            get { return CreatedAt.ToString("dd/MM/yyyy"); }
        }
    }

    public class GuideCategoryViewModel
    {
        public int GuideCategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int GuideCount { get; set; }
    }

    public class GuideListViewModel
    {
        public List<GuideViewModel> Guides { get; set; }
        public List<GuideCategoryViewModel> Categories { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public int? CategoryId { get; set; }
        public string SearchKeyword { get; set; }

        public GuideListViewModel()
        {
            Guides = new List<GuideViewModel>();
            Categories = new List<GuideCategoryViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class GuideDetailViewModel
    {
        public GuideViewModel Guide { get; set; }
        public List<GuideViewModel> RelatedGuides { get; set; }
        public GuideCategoryViewModel CurrentCategory { get; set; }

        public GuideDetailViewModel()
        {
            RelatedGuides = new List<GuideViewModel>();
        }
    }
}
