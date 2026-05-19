using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("bankmaster")]
    public class BankMaster : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int bankid { get; set; }

        [Required]
        [StringLength(200)]
        public string bankname { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string bankcode { get; set; } = string.Empty;

        [StringLength(100)]
        public string? bankshortname { get; set; }

        [Required]
        public int stateid { get; set; }

        [StringLength(100)]
        public string? city { get; set; }

        public string? address { get; set; }

        [StringLength(100)]
        public string? contactperson { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string? contactemail { get; set; }

        [StringLength(20)]
        public string? contactphone { get; set; }

        [StringLength(20)]
        public string? ifsccode { get; set; }

        [StringLength(50)]
        public string? banktype { get; set; }

        public bool isproduction { get; set; } = false;
        public bool isuat { get; set; } = false;
        public DateTime? golivedate { get; set; }
        public DateTime? contractstartdate { get; set; }
        public DateTime? contractenddate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? annuallicensefee { get; set; }

        [ForeignKey("stateid")]
        public virtual StateMaster state { get; set; } = null!;

        public virtual ICollection<BankInfrastructure> infrastructure { get; set; } = new List<BankInfrastructure>();
        public virtual ICollection<ServerDetails> servers { get; set; } = new List<ServerDetails>();
        public virtual ICollection<BankServices> services { get; set; } = new List<BankServices>();
    }
}
