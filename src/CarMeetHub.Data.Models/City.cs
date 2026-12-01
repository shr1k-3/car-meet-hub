using System.ComponentModel.DataAnnotations;
using CarMeetHub.Data.Models.Common;

using static CarMeetHub.Common.ValidationConstants.City;

namespace CarMeetHub.Data.Models
{
    public class City : BaseEntity<int>
    {
        [Required]
        [MaxLength(NameMaxLength)]
        public string Name { get; set; } = null!;

        public virtual ICollection<CarMeet> Meets { get; set; } = new HashSet<CarMeet>();
    }
}
