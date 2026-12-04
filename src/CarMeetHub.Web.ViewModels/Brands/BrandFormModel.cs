using System.ComponentModel.DataAnnotations;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.ValidationConstants.Brand;

namespace CarMeetHub.Web.ViewModels.Brands
{
    public class BrandFormModel
    {
        [Display(Name = "Име")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength, ErrorMessage = StringLengthMessage)]
        public string Name { get; set; } = null!;

        [Display(Name = "Държава")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(CountryMaxLength, MinimumLength = CountryMinLength, ErrorMessage = StringLengthMessage)]
        public string Country { get; set; } = null!;
    }
}
