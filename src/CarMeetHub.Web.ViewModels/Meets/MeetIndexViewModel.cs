using CarMeetHub.Web.ViewModels.Common;

namespace CarMeetHub.Web.ViewModels.Meets
{
    public class MeetIndexViewModel
    {
        public MeetFilterModel Filter { get; set; } = new();

        public PagedResult<MeetListItemViewModel> Result { get; set; } = null!;

        public IEnumerable<OptionViewModel> Cities { get; set; } = new List<OptionViewModel>();
    }
}
