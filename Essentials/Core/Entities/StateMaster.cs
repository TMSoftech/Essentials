using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentials.Core.Entities
{
    [Table("statemaster")]
    public class StateMaster : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int stateid { get; set; }

        [Required]
        [StringLength(100)]
        public string statename { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string statecode { get; set; } = string.Empty;

        [StringLength(100)]
        public string country { get; set; } = "India";

        public virtual ICollection<BankMaster> banks { get; set; } = new List<BankMaster>();
        public virtual ICollection<DataCenterMaster> datacenters { get; set; } = new List<DataCenterMaster>();
    }
}
