using System.ComponentModel.DataAnnotations;

namespace CarMeetHub.Web.ViewModels.Meets
{
    public enum MeetSorting
    {
        [Display(Name = "Най-скоро")]
        Soonest = 0,

        [Display(Name = "Най-нови")]
        Newest = 1,

        [Display(Name = "Най-популярни")]
        MostPopular = 2,
    }
}
