using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarMeetHub.Data.Models.Common;

using static CarMeetHub.Common.ValidationConstants.Car;

namespace CarMeetHub.Data.Models
{
    public class Car : BaseEntity<int>
    {
        [Required]
        [MaxLength(ModelMaxLength)]
        public string Model { get; set; } = null!;

        [Range(YearMin, YearMax)]
        public int Year { get; set; }

        [Range(HorsepowerMin, HorsepowerMax)]
        public int Horsepower { get; set; }

        [Required]
        [MaxLength(ColorMaxLength)]
        public string Color { get; set; } = null!;

        [MaxLength(DescriptionMaxLength)]
        public string? Description { get; set; }

        [MaxLength(ImageUrlMaxLength)]
        public string? ImageUrl { get; set; }

        public int BrandId { get; set; }

        [ForeignKey(nameof(BrandId))]
        public virtual Brand Brand { get; set; } = null!;

        [Required]
        public string OwnerId { get; set; } = null!;

        [ForeignKey(nameof(OwnerId))]
        public virtual ApplicationUser Owner { get; set; } = null!;
    }
}
