namespace CarMeetHub.Data.Models.Common
{
    /// <summary>
    /// Entities that keep track of when they were created and last modified.
    /// The values are filled automatically by ApplicationDbContext.SaveChanges.
    /// </summary>
    public interface IAuditInfo
    {
        DateTime CreatedOn { get; set; }

        DateTime? ModifiedOn { get; set; }
    }
}
