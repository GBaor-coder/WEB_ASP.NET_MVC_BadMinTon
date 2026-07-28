using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Web_Badminton.ViewModels
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public decimal? SalePrice { get; set; }
        public int Quantity { get; set; }
        public int Stock { get; set; }
        public string SKU { get; set; }

        public decimal UnitPrice
        {
            get { return SalePrice.HasValue && SalePrice.Value > 0 ? SalePrice.Value : Price; }
        }

        public decimal SubTotal
        {
            get { return UnitPrice * Quantity; }
        }

        public bool IsAvailable
        {
            get { return Stock >= Quantity; }
        }
    }

    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; }
        public int TotalItems
        {
            get { return Items != null ? Items.Count : 0; }
        }
        public int TotalQuantity
        {
            get { return Items != null ? Items.Sum(i => i.Quantity) : 0; }
        }
        public decimal TotalAmount
        {
            get { return Items != null ? Items.Sum(i => i.SubTotal) : 0; }
        }
        public decimal TotalSavings
        {
            get
            {
                if (Items == null) return 0;
                return Items.Sum(i => (i.Price - i.UnitPrice) * i.Quantity);
            }
        }

        public CartViewModel()
        {
            Items = new List<CartItemViewModel>();
        }
    }

    public class AddToCartViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 999)]
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 999)]
        public int Quantity { get; set; }
    }

    public class CartSummaryViewModel
    {
        public int TotalItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
