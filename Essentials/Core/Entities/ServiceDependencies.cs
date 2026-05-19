using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("servicedependencies")]
    public class ServiceDependencies : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int dependencyid { get; set; }

        [Required]
        public int serviceid { get; set; }

        [Required]
        public int dependentserviceid { get; set; }

        [StringLength(50)]
        public string? dependencytype { get; set; }

        [StringLength(500)]
        public string? description { get; set; }

        [ForeignKey("serviceid")]
        public virtual ServiceMaster service { get; set; } = null!;

        [ForeignKey("dependentserviceid")]
        public virtual ServiceMaster dependentservice { get; set; } = null!;
    }
}
