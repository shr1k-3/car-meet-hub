namespace CarMeetHub.Data.Models.Common
{
    /// <summary>
    /// Entities that support soft delete. A global query filter hides deleted records.
    /// </summary>
    public interface IDeletableEntity
    {
        bool IsDeleted { get; set; }

        DateTime? DeletedOn { get; set; }
    }
}
