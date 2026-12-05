using System.ComponentModel.DataAnnotations;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.ValidationConstants.City;

namespace CarMeetHub.Web.ViewModels.Cities
{
    public class CityFormModel
    {
        [Display(Name = "Име на града")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength, ErrorMessage = StringLengthMessage)]
        public string Name { get; set; } = null!;
    }
}
