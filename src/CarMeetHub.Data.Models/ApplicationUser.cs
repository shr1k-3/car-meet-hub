using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

using static CarMeetHub.Common.ValidationConstants.User;

namespace CarMeetHub.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(NicknameMaxLength)]
        public string? Nickname { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Car> Cars { get; set; } = new HashSet<Car>();

        public virtual ICollection<CarMeet> OrganizedMeets { get; set; } = new HashSet<CarMeet>();

        public virtual ICollection<MeetAttendance> Attendances { get; set; } = new HashSet<MeetAttendance>();

        public virtual ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
    }
}
