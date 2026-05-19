namespace Essentials.Core.Entities
{
    public abstract class BaseEntity
    {
        public bool isactive { get; set; } = true;
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.UtcNow;
        public int? modifiedby { get; set; }
        public DateTime? modifieddate { get; set; }
    }
}
