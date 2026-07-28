using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_Badminton.ViewModels
{
    public class PostViewModel
    {
        public int PostID { get; set; }
        public string Title { get; set; }
        public string Excerpt { get; set; }
        public string Content { get; set; }
        public string Thumbnail { get; set; }
        public int AuthorID { get; set; }
        public string CategoryName { get; set; }
        public string Slug { get; set; }
        public bool Featured { get; set; }
        public bool IsActive { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string CreatedDateFormatted
        {
            get { return CreatedAt.ToString("dd/MM/yyyy"); }
        }

        public string CreatedDateRelative
        {
            get
            {
                var span = DateTime.Now - CreatedAt;
                if (span.TotalMinutes < 60)
                    return string.Format("{0} phút trước", (int)span.TotalMinutes);
                if (span.TotalHours < 24)
                    return string.Format("{0} giờ trước", (int)span.TotalHours);
                if (span.TotalDays < 7)
                    return string.Format("{0} ngày trước", (int)span.TotalDays);
                return CreatedAt.ToString("dd/MM/yyyy");
            }
        }
    }

    public class PostListViewModel
    {
        public List<PostViewModel> Posts { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public string SearchKeyword { get; set; }

        public PostListViewModel()
        {
            Posts = new List<PostViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class PostDetailViewModel
    {
        public PostViewModel Post { get; set; }
        public List<PostViewModel> RelatedPosts { get; set; }

        public PostDetailViewModel()
        {
            RelatedPosts = new List<PostViewModel>();
        }
    }

    public class NewsViewModel
    {
        public int PostID { get; set; }
        public string Title { get; set; }
        public string Excerpt { get; set; }
        public string Content { get; set; }
        public string Thumbnail { get; set; }
        public int AuthorID { get; set; }
        public string CategoryName { get; set; }
        public string Slug { get; set; }
        public bool Featured { get; set; }
        public bool IsActive { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }

        public string CreatedDateFormatted
        {
            get { return CreatedAt.ToString("dd/MM/yyyy"); }
        }
    }

    public class NewsListViewModel
    {
        public List<NewsViewModel> News { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public string SearchKeyword { get; set; }

        public NewsListViewModel()
        {
            News = new List<NewsViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class NewsDetailViewModel
    {
        public NewsViewModel News { get; set; }
        public List<NewsViewModel> RelatedNews { get; set; }

        public NewsDetailViewModel()
        {
            RelatedNews = new List<NewsViewModel>();
        }
    }
}
