using System.ComponentModel.DataAnnotations.Schema;

namespace CarMeetHub.Data.Models
{
    /// <summary>
    /// Mapping entity (many-to-many) between users and the meets they attend.
    /// The primary key is composite: (UserId, MeetId).
    /// </summary>
    public class MeetAttendance
    {
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;

        public int MeetId { get; set; }

        [ForeignKey(nameof(MeetId))]
        public virtual CarMeet Meet { get; set; } = null!;

        public DateTime JoinedOn { get; set; } = DateTime.UtcNow;
    }
}
