using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("rolemaster")]
    public class RoleMaster : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int roleid { get; set; }

        [Required]
        [StringLength(100)]
        public string rolename { get; set; } = string.Empty;

        [StringLength(500)]
        public string? roledescription { get; set; }

        public virtual ICollection<UserRoles> userroles { get; set; } = new List<UserRoles>();
    }
}
