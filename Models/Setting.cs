using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Badminton.Models
{
    [Table("Settings")]
    public class Setting
    {
        [Key]
        public int SettingID { get; set; }

        [StringLength(255)]
        public string SettingKey { get; set; }

        public string SettingValue { get; set; }

        [StringLength(255)]
        public string Description { get; set; }
    }
}
