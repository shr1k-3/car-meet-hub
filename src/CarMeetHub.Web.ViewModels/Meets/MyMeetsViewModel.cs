namespace CarMeetHub.Web.ViewModels.Meets
{
    public class MyMeetsViewModel
    {
        public IEnumerable<MeetListItemViewModel> Organized { get; set; } = new List<MeetListItemViewModel>();

        public IEnumerable<MeetListItemViewModel> Attending { get; set; } = new List<MeetListItemViewModel>();
    }
}
