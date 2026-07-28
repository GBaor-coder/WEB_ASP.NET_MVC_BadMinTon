using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("ProductImages")]
    public class ProductImage
    {
        [Key]
        public int ImageID { get; set; }

        public int ProductID { get; set; }

        [StringLength(255)]
        public string ImageUrl { get; set; }

        public int DisplayOrder { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
}
