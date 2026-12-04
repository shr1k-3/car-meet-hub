using CarMeetHub.Data.Models.Enums;

namespace CarMeetHub.Web.ViewModels.Meets
{
    public class MeetListItemViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public DateTime StartsOn { get; set; }

        public string CityName { get; set; } = null!;

        public MeetType Type { get; set; }

        public int AttendeesCount { get; set; }

        public int MaxAttendees { get; set; }

        public string OrganizerName { get; set; } = null!;

        public bool IsPast => this.StartsOn < DateTime.Now;

        public bool IsFull => this.AttendeesCount >= this.MaxAttendees;
    }
}
