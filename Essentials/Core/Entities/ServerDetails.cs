using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("serverdetails")]
    public class ServerDetails : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int serverid { get; set; }

        [Required]
        public int bankid { get; set; }

        [Required]
        public int infraid { get; set; }

        [Required]
        public int environmentid { get; set; }

        [Required]
        [StringLength(200)]
        public string servername { get; set; } = string.Empty;

        [StringLength(100)]
        public string? servertype { get; set; }

        [StringLength(200)]
        public string? hostname { get; set; }

        [Required]
        [StringLength(50)]
        public string ipaddress { get; set; } = string.Empty;

        [StringLength(50)]
        public string? privateipaddress { get; set; }

        [StringLength(50)]
        public string? macaddress { get; set; }

        [StringLength(100)]
        public string? operatingsystem { get; set; }

        [StringLength(50)]
        public string? osversion { get; set; }

        public int? cpucores { get; set; }
        public int? ramsizegb { get; set; }
        public int? disksizegb { get; set; }

        [StringLength(50)]
        public string? disktype { get; set; }

        [StringLength(100)]
        public string? serverrole { get; set; }

        [StringLength(200)]
        public string? vmhost { get; set; }

        [StringLength(50)]
        public string? hypervisortype { get; set; }

        [StringLength(200)]
        public string? serverlocation { get; set; }

        [StringLength(50)]
        public string? racknumber { get; set; }

        [StringLength(50)]
        public string? rackposition { get; set; }

        [StringLength(100)]
        public string? serialnumber { get; set; }

        [StringLength(100)]
        public string? assettag { get; set; }

        public DateTime? purchasedate { get; set; }
        public DateTime? warrantyexpirydate { get; set; }

        [StringLength(200)]
        public string? patchingschedule { get; set; }

        public DateTime? lastpatcheddate { get; set; }

        public bool monitoringenabled { get; set; } = true;

        [StringLength(100)]
        public string? monitoringtool { get; set; }

        public bool backupenabled { get; set; } = true;
        public bool antivirusinstalled { get; set; } = false;

        [ForeignKey("bankid")]
        public virtual BankMaster bank { get; set; } = null!;

        [ForeignKey("infraid")]
        public virtual BankInfrastructure infrastructure { get; set; } = null!;

        [ForeignKey("environmentid")]
        public virtual EnvironmentMaster environment { get; set; } = null!;

        public virtual ICollection<BankServices> services { get; set; } = new List<BankServices>();
    }
}
