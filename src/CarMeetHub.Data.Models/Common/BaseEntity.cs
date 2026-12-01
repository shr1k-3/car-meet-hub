using System.ComponentModel.DataAnnotations;

namespace CarMeetHub.Data.Models.Common
{
    public abstract class BaseEntity<TKey> : IAuditInfo
    {
        [Key]
        public TKey Id { get; set; } = default!;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public DateTime? ModifiedOn { get; set; }
    }
}
