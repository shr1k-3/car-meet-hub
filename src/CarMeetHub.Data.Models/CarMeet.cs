using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarMeetHub.Data.Models.Common;
using CarMeetHub.Data.Models.Enums;

using static CarMeetHub.Common.ValidationConstants.Meet;

namespace CarMeetHub.Data.Models
{
    public class CarMeet : BaseDeletableEntity<int>
    {
        [Required]
        [MaxLength(TitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        public DateTime StartsOn { get; set; }

        [Required]
        [MaxLength(AddressMaxLength)]
        public string Address { get; set; } = null!;

        public MeetType Type { get; set; }

        [Range(MaxAttendeesMin, MaxAttendeesMax)]
        public int MaxAttendees { get; set; }

        public int CityId { get; set; }

        [ForeignKey(nameof(CityId))]
        public virtual City City { get; set; } = null!;

        [Required]
        public string OrganizerId { get; set; } = null!;

        [ForeignKey(nameof(OrganizerId))]
        public virtual ApplicationUser Organizer { get; set; } = null!;

        public virtual ICollection<MeetAttendance> Attendances { get; set; } = new HashSet<MeetAttendance>();

        public virtual ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
    }
}
