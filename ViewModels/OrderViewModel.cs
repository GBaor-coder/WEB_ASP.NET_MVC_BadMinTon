using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Web_Badminton.ViewModels
{
    public class OrderViewModel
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
        public int ItemCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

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
                    case "processing": return "Đang xử lý";
                    case "shipping": return "Đang giao";
                    case "delivered": return "Đã giao";
                    case "cancelled": return "Đã hủy";
                    default: return OrderStatus;
                }
            }
        }

        public string PaymentStatusText
        {
            get
            {
                switch (PaymentStatus?.ToLower())
                {
                    case "pending": return "Chờ thanh toán";
                    case "paid": return "Đã thanh toán";
                    case "failed": return "Thanh toán thất bại";
                    case "refunded": return "Đã hoàn tiền";
                    default: return PaymentStatus;
                }
            }
        }
    }

    public class OrderDetailViewModel
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class OrderListViewModel
    {
        public List<OrderViewModel> Orders { get; set; }
        public PaginationViewModel Pagination { get; set; }
        public string StatusFilter { get; set; }
        public string SearchKeyword { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public OrderListViewModel()
        {
            Orders = new List<OrderViewModel>();
            Pagination = new PaginationViewModel();
        }
    }

    public class OrderDetailPageViewModel
    {
        public OrderViewModel Order { get; set; }
        public List<OrderDetailViewModel> OrderDetails { get; set; }

        public OrderDetailPageViewModel()
        {
            OrderDetails = new List<OrderDetailViewModel>();
        }
    }
}
