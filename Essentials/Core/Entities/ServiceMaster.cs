using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("servicemaster")]
    public class ServiceMaster : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int serviceid { get; set; }

        [Required]
        [StringLength(200)]
        public string servicename { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string servicecode { get; set; } = string.Empty;

        [StringLength(100)]
        public string? servicetype { get; set; }

        [StringLength(100)]
        public string? servicecategory { get; set; }

        public int? defaultport { get; set; }

        [StringLength(20)]
        public string? protocol { get; set; }

        public string? description { get; set; }

        [StringLength(200)]
        public string? vendorname { get; set; }

        [StringLength(200)]
        public string? supportcontact { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string? supportemail { get; set; }

        [StringLength(500)]
        public string? documentationurl { get; set; }

        public virtual ICollection<BankServices> bankservices { get; set; } = new List<BankServices>();
        public virtual ICollection<ServiceDependencies> dependencies { get; set; } = new List<ServiceDependencies>();
        public virtual ICollection<ServiceDependencies> dependentservices { get; set; } = new List<ServiceDependencies>();
    }
}
