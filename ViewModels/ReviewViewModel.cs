using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_Badminton.ViewModels
{
    public class ReviewViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserAvatar { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedDate { get; set; }

        public string CreatedDateFormatted
        {
            get { return CreatedDate.ToString("dd/MM/yyyy HH:mm"); }
        }
    }

    public class CreateReviewViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn số sao")]
        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nhận xét")]
        [StringLength(1000, ErrorMessage = "Nhận xét không được quá 1000 ký tự")]
        public string Comment { get; set; }
    }

    public class ReviewListViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int Rating1Count { get; set; }
        public int Rating2Count { get; set; }
        public int Rating3Count { get; set; }
        public int Rating4Count { get; set; }
        public int Rating5Count { get; set; }
        public List<ReviewViewModel> Reviews { get; set; }

        public int GetRatingPercentage(int rating)
        {
            if (TotalReviews == 0) return 0;
            int count = 0;
            switch (rating)
            {
                case 1: count = Rating1Count; break;
                case 2: count = Rating2Count; break;
                case 3: count = Rating3Count; break;
                case 4: count = Rating4Count; break;
                case 5: count = Rating5Count; break;
            }
            return (int)Math.Round((double)count / TotalReviews * 100);
        }

        public ReviewListViewModel()
        {
            Reviews = new List<ReviewViewModel>();
        }
    }
}
