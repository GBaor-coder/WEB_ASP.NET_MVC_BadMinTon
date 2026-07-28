using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("Brands")]
    public class Brand
    {
        [Key]
        public int BrandID { get; set; }

        [StringLength(255)]
        public string BrandName { get; set; }

        [StringLength(255)]
        public string Slug { get; set; }

        public int CategoryID { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("CategoryID")]
        public virtual Category Category { get; set; }

        [NotMapped]
        public virtual ICollection<Product> Products { get; set; }

        public Brand()
        {
            Products = new HashSet<Product>();
        }
    }
}
