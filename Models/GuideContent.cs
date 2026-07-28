using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("GuideContents")]
    public class GuideContent
    {
        [Key]
        public int GuideContentID { get; set; }

        public int GuideCategoryID { get; set; }

        [StringLength(255)]
        public string Title { get; set; }

        [StringLength(255)]
        public string Slug { get; set; }

        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("GuideCategoryID")]
        public virtual GuideCategory GuideCategory { get; set; }
    }
}
