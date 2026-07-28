using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_Badminton.ViewModels
{
    public class ContactViewModel
    {
        public int ContactID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100, ErrorMessage = "Họ tên không được quá 100 ký tự")]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được quá 200 ký tự")]
        [Display(Name = "Tiêu đề")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [StringLength(2000, ErrorMessage = "Nội dung không được quá 2000 ký tự")]
        [Display(Name = "Nội dung")]
        public string MessageContent { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class ContactListViewModel
    {
        public List<ContactListItemViewModel> Contacts { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public string SearchKeyword { get; set; }

        public ContactListViewModel()
        {
            Contacts = new List<ContactListItemViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class ContactListItemViewModel
    {
        public int ContactID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string MessageContent { get; set; }
        public DateTime CreatedAt { get; set; }

        public string CreatedDateFormatted
        {
            get { return CreatedAt.ToString("dd/MM/yyyy HH:mm"); }
        }
    }
}
