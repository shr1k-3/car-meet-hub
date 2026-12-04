using System.ComponentModel.DataAnnotations;

namespace CarMeetHub.Web.ViewModels.Cars
{
    public class CarFilterModel
    {
        [Display(Name = "Търсене")]
        [StringLength(100)]
        public string? SearchTerm { get; set; }

        [Display(Name = "Марка")]
        public int? BrandId { get; set; }

        public int Page { get; set; } = 1;
    }
}
