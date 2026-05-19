using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("usermaster")]
    public class UserMaster : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int userid { get; set; }

        [Required]
        [StringLength(100)]
        public string username { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string email { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string passwordhash { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string passwordsalt { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string firstname { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string lastname { get; set; } = string.Empty;

        [StringLength(20)]
        public string? phonenumber { get; set; }

        public DateTime? lastlogindate { get; set; }
        public int failedloginattempts { get; set; } = 0;
        public bool islocked { get; set; } = false;
        public DateTime? lockoutend { get; set; }

        public virtual ICollection<UserRoles> userroles { get; set; } = new List<UserRoles>();
    }
}
