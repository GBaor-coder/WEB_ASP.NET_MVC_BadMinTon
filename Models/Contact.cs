using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("Contacts")]
    public class Contact
    {
        [Key]
        public int ContactID { get; set; }

        [StringLength(255)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(255)]
        public string Email { get; set; }

        [StringLength(255)]
        public string Subject { get; set; }

        public string MessageContent { get; set; }

        [StringLength(45)]
        public string IPAddress { get; set; }

        public string UserAgent { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
