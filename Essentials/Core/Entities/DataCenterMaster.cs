using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("datacentermaster")]
    public class DataCenterMaster : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int datacenterid { get; set; }

        [Required]
        [StringLength(200)]
        public string datacentername { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string datacentercode { get; set; } = string.Empty;

        [StringLength(200)]
        public string? location { get; set; }

        public string? address { get; set; }

        public int? stateid { get; set; }

        [StringLength(100)]
        public string? city { get; set; }

        [StringLength(50)]
        public string? datacentertype { get; set; }

        [StringLength(20)]
        public string? tier { get; set; }

        public int? totalcapacity { get; set; }
        public int? usedcapacity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? powercapacity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? coolingcapacity { get; set; }

        [StringLength(100)]
        public string? contactperson { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string? contactemail { get; set; }

        [StringLength(20)]
        public string? contactphone { get; set; }

        [ForeignKey("stateid")]
        public virtual StateMaster? state { get; set; }

        public virtual ICollection<BankInfrastructure> bankinfrastructures { get; set; } = new List<BankInfrastructure>();
    }
}
