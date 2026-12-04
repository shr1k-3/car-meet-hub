using System.ComponentModel.DataAnnotations;
using CarMeetHub.Data.Models.Enums;
using CarMeetHub.Web.ViewModels.Common;
using CarMeetHub.Web.ViewModels.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.ValidationConstants.Meet;

namespace CarMeetHub.Web.ViewModels.Meets
{
    public class MeetFormModel
    {
        [Display(Name = "Заглавие")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(TitleMaxLength, MinimumLength = TitleMinLength, ErrorMessage = StringLengthMessage)]
        public string Title { get; set; } = null!;

        [Display(Name = "Описание")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(DescriptionMaxLength, MinimumLength = DescriptionMinLength, ErrorMessage = StringLengthMessage)]
        public string Description { get; set; } = null!;

        [Display(Name = "Начало")]
        [Required(ErrorMessage = RequiredField)]
        [DataType(DataType.DateTime)]
        [FutureDate]
        public DateTime? StartsOn { get; set; }

        [Display(Name = "Адрес / място на среща")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(AddressMaxLength, MinimumLength = AddressMinLength, ErrorMessage = StringLengthMessage)]
        public string Address { get; set; } = null!;

        [Display(Name = "Тип на срещата")]
        [Required(ErrorMessage = RequiredField)]
        [EnumDataType(typeof(MeetType))]
        public MeetType? Type { get; set; }

        [Display(Name = "Максимален брой участници")]
        [Range(MaxAttendeesMin, MaxAttendeesMax, ErrorMessage = RangeMessage)]
        public int MaxAttendees { get; set; } = 20;

        [Display(Name = "Град")]
        [Required(ErrorMessage = RequiredField)]
        public int? CityId { get; set; }

        [ValidateNever]
        public IEnumerable<OptionViewModel> Cities { get; set; } = new List<OptionViewModel>();
    }
}
