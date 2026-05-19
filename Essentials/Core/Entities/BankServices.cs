using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("bankservices")]
    public class BankServices : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int bankserviceid { get; set; }

        [Required]
        public int bankid { get; set; }

        [Required]
        public int serverid { get; set; }

        [Required]
        public int serviceid { get; set; }

        [Required]
        public int environmentid { get; set; }

        [StringLength(200)]
        public string? serviceinstancename { get; set; }

        [StringLength(50)]
        public string? ipaddress { get; set; }

        public int? port { get; set; }

        [StringLength(20)]
        public string? protocol { get; set; }

        [StringLength(500)]
        public string? serviceurl { get; set; }

        [StringLength(500)]
        public string? apiendpoint { get; set; }

        [StringLength(500)]
        public string? applicationpath { get; set; }

        [StringLength(500)]
        public string? configpath { get; set; }

        [StringLength(500)]
        public string? logpath { get; set; }

        [StringLength(200)]
        public string? serviceaccount { get; set; }

        public bool issslenabled { get; set; } = false;
        public DateTime? sslcertificateexpiry { get; set; }

        [StringLength(200)]
        public string? sslissuer { get; set; }

        [StringLength(500)]
        public string? healthcheckurl { get; set; }

        public int? healthcheckinterval { get; set; }

        [StringLength(50)]
        public string? startuptype { get; set; }

        [StringLength(50)]
        public string? servicestatus { get; set; }

        public DateTime? laststatuscheck { get; set; }

        [StringLength(50)]
        public string? serviceversion { get; set; }

        [StringLength(500)]
        public string? licensekey { get; set; }

        public DateTime? licenseexpirydate { get; set; }
        public DateTime? deploymentdate { get; set; }
        public DateTime? lastrestartdate { get; set; }

        [ForeignKey("bankid")]
        public virtual BankMaster bank { get; set; } = null!;

        [ForeignKey("serverid")]
        public virtual ServerDetails server { get; set; } = null!;

        [ForeignKey("serviceid")]
        public virtual ServiceMaster service { get; set; } = null!;

        [ForeignKey("environmentid")]
        public virtual EnvironmentMaster environment { get; set; } = null!;
    }
}
