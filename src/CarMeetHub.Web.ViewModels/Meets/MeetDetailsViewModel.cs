namespace CarMeetHub.Web.ViewModels.Meets
{
    public class MeetDetailsViewModel : MeetListItemViewModel
    {
        public string Description { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string OrganizerId { get; set; } = null!;

        public bool IsCurrentUserAttending { get; set; }

        public bool IsCurrentUserOrganizer { get; set; }

        public IEnumerable<string> AttendeeNames { get; set; } = new List<string>();
    }
}
