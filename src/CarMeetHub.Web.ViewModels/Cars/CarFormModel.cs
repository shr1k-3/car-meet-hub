using System.ComponentModel.DataAnnotations;
using CarMeetHub.Web.ViewModels.Common;
using CarMeetHub.Web.ViewModels.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.ValidationConstants.Car;

namespace CarMeetHub.Web.ViewModels.Cars
{
    public class CarFormModel
    {
        [Display(Name = "Марка")]
        [Required(ErrorMessage = RequiredField)]
        public int? BrandId { get; set; }

        [Display(Name = "Модел")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(ModelMaxLength, MinimumLength = ModelMinLength, ErrorMessage = StringLengthMessage)]
        public string Model { get; set; } = null!;

        [Display(Name = "Година")]
        [Range(YearMin, YearMax, ErrorMessage = RangeMessage)]
        [NotInFutureYear]
        public int Year { get; set; } = DateTime.UtcNow.Year;

        [Display(Name = "Конски сили")]
        [Range(HorsepowerMin, HorsepowerMax, ErrorMessage = RangeMessage)]
        public int Horsepower { get; set; } = 100;

        [Display(Name = "Цвят")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(ColorMaxLength, MinimumLength = ColorMinLength, ErrorMessage = StringLengthMessage)]
        public string Color { get; set; } = null!;

        [Display(Name = "Описание")]
        [StringLength(DescriptionMaxLength, ErrorMessage = MaxLengthMessage)]
        public string? Description { get; set; }

        [Display(Name = "Линк към снимка")]
        [Url(ErrorMessage = InvalidUrl)]
        [StringLength(ImageUrlMaxLength, ErrorMessage = MaxLengthMessage)]
        public string? ImageUrl { get; set; }

        [ValidateNever]
        public IEnumerable<OptionViewModel> Brands { get; set; } = new List<OptionViewModel>();
    }
}
