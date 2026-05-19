using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("auditlog")]
    public class AuditLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int auditid { get; set; }

        public int? userid { get; set; }

        [StringLength(100)]
        public string? username { get; set; }

        [StringLength(100)]
        public string? tablename { get; set; }

        public int? recordid { get; set; }

        [StringLength(50)]
        public string? actiontype { get; set; }

        public string? oldvalue { get; set; }
        public string? newvalue { get; set; }

        [StringLength(50)]
        public string? ipaddress { get; set; }

        [StringLength(200)]
        public string? browser { get; set; }

        public DateTime actiondate { get; set; } = DateTime.UtcNow;
        public string? description { get; set; }
    }
}
