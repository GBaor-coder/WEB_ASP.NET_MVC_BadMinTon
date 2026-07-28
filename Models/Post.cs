using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("Posts")]
    public class Post
    {
        [Key]
        public int PostID { get; set; }

        [StringLength(255)]
        public string Title { get; set; }

        [StringLength(255)]
        public string Slug { get; set; }

        public string Excerpt { get; set; }

        public string Content { get; set; }

        [StringLength(255)]
        public string Thumbnail { get; set; }

        public int AuthorID { get; set; }

        [StringLength(100)]
        public string CategoryName { get; set; }

        public bool Featured { get; set; }

        public int ViewCount { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("AuthorID")]
        public virtual User Author { get; set; }
    }
}
