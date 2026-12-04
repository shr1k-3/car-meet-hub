using System.ComponentModel.DataAnnotations;
using CarMeetHub.Data.Models.Enums;

namespace CarMeetHub.Web.ViewModels.Meets
{
    /// <summary>
    /// Search / filter / paging parameters bound from the query string.
    /// </summary>
    public class MeetFilterModel
    {
        [Display(Name = "Търсене")]
        [StringLength(100)]
        public string? SearchTerm { get; set; }

        [Display(Name = "Град")]
        public int? CityId { get; set; }

        [Display(Name = "Тип")]
        public MeetType? Type { get; set; }

        [Display(Name = "Подредба")]
        public MeetSorting Sorting { get; set; } = MeetSorting.Soonest;

        [Display(Name = "Покажи и минали")]
        public bool IncludePast { get; set; }

        public int Page { get; set; } = 1;
    }
}
