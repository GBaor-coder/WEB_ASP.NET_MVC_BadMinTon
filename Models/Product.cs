using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        public int CategoryID { get; set; }

        public int? BrandID { get; set; }

        [StringLength(255)]
        public string ProductName { get; set; }

        [StringLength(255)]
        public string Slug { get; set; }

        public string Description { get; set; }

        public string Content { get; set; }

        public decimal Price { get; set; }

        public decimal? SalePrice { get; set; }

        public int Quantity { get; set; }

        [StringLength(100)]
        public string SKU { get; set; }

        [StringLength(255)]
        public string Thumbnail { get; set; }

        public bool Featured { get; set; }

        public int ViewCount { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("CategoryID")]
        public virtual Category Category { get; set; }

        [ForeignKey("BrandID")]
        public virtual Brand Brand { get; set; }

        [NotMapped]
        public virtual ICollection<ProductImage> ProductImages { get; set; }

        [NotMapped]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public Product()
        {
            ProductImages = new HashSet<ProductImage>();
            OrderDetails = new HashSet<OrderDetail>();
        }
    }
}
