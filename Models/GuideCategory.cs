using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("GuideCategories")]
    public class GuideCategory
    {
        [Key]
        public int GuideCategoryID { get; set; }

        [StringLength(255)]
        public string CategoryName { get; set; }

        public string description { get; set; }

        [NotMapped]
        public virtual ICollection<GuideContent> GuideContents { get; set; }

        public GuideCategory()
        {
            GuideContents = new HashSet<GuideContent>();
        }
    }
}
