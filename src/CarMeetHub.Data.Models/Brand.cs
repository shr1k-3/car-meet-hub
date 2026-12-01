using System.ComponentModel.DataAnnotations;
using CarMeetHub.Data.Models.Common;

using static CarMeetHub.Common.ValidationConstants.Brand;

namespace CarMeetHub.Data.Models
{
    public class Brand : BaseEntity<int>
    {
        [Required]
        [MaxLength(NameMaxLength)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(CountryMaxLength)]
        public string Country { get; set; } = null!;

        public virtual ICollection<Car> Cars { get; set; } = new HashSet<Car>();
    }
}
