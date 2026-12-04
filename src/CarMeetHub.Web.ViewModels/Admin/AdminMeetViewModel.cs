using CarMeetHub.Web.ViewModels.Meets;

namespace CarMeetHub.Web.ViewModels.Admin
{
    public class AdminMeetViewModel : MeetListItemViewModel
    {
        public bool IsDeleted { get; set; }

        public int CommentsCount { get; set; }
    }
}
