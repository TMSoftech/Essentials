using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("environmentmaster")]
    public class EnvironmentMaster : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int environmentid { get; set; }

        [Required]
        [StringLength(100)]
        public string environmentname { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string environmentcode { get; set; } = string.Empty;

        [StringLength(50)]
        public string? environmenttype { get; set; }

        [StringLength(500)]
        public string? description { get; set; }

        public virtual ICollection<BankInfrastructure> bankinfrastructures { get; set; } = new List<BankInfrastructure>();
        public virtual ICollection<ServerDetails> servers { get; set; } = new List<ServerDetails>();
        public virtual ICollection<BankServices> services { get; set; } = new List<BankServices>();
    }
}
