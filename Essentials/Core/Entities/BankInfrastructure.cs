using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("bankinfrastructure")]
    public class BankInfrastructure : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int infraid { get; set; }

        [Required]
        public int bankid { get; set; }

        [Required]
        public int datacenterid { get; set; }

        [Required]
        public int environmentid { get; set; }

        [StringLength(50)]
        public string? setuptype { get; set; }

        [StringLength(100)]
        public string? networksegment { get; set; }

        [StringLength(50)]
        public string? vlanid { get; set; }

        [StringLength(50)]
        public string? subnetmask { get; set; }

        [StringLength(50)]
        public string? gateway { get; set; }

        [StringLength(50)]
        public string? dnsprimary { get; set; }

        [StringLength(50)]
        public string? dnssecondary { get; set; }

        [StringLength(50)]
        public string? firewallip { get; set; }

        [StringLength(100)]
        public string? firewallmodel { get; set; }

        [StringLength(50)]
        public string? loadbalancerip { get; set; }

        [StringLength(100)]
        public string? loadbalancermodel { get; set; }

        [StringLength(50)]
        public string? vpntype { get; set; }

        [StringLength(200)]
        public string? vpnendpoint { get; set; }

        [StringLength(200)]
        public string? backupsolution { get; set; }

        [StringLength(200)]
        public string? backupschedule { get; set; }

        public int? backupretentiondays { get; set; }

        [StringLength(100)]
        public string? storagetype { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? storagecapacitytb { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? storageusedtb { get; set; }

        public bool drsetup { get; set; } = false;

        [StringLength(200)]
        public string? drlocation { get; set; }

        public int? rtominutes { get; set; }
        public int? rpominutes { get; set; }

        [ForeignKey("bankid")]
        public virtual BankMaster bank { get; set; } = null!;

        [ForeignKey("datacenterid")]
        public virtual DataCenterMaster datacenter { get; set; } = null!;

        [ForeignKey("environmentid")]
        public virtual EnvironmentMaster environment { get; set; } = null!;

        public virtual ICollection<ServerDetails> servers { get; set; } = new List<ServerDetails>();
    }
}
