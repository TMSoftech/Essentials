using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("userroles")]
    public class UserRoles : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int userroleid { get; set; }

        [Required]
        public int userid { get; set; }

        [Required]
        public int roleid { get; set; }

        [ForeignKey("userid")]
        public virtual UserMaster user { get; set; } = null!;

        [ForeignKey("roleid")]
        public virtual RoleMaster role { get; set; } = null!;
    }
}
