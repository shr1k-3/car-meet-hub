using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarMeetHub.Data.Models.Common;

using static CarMeetHub.Common.ValidationConstants.Comment;

namespace CarMeetHub.Data.Models
{
    public class Comment : BaseDeletableEntity<int>
    {
        [Required]
        [MaxLength(ContentMaxLength)]
        public string Content { get; set; } = null!;

        [Required]
        public string AuthorId { get; set; } = null!;

        [ForeignKey(nameof(AuthorId))]
        public virtual ApplicationUser Author { get; set; } = null!;

        public int MeetId { get; set; }

        [ForeignKey(nameof(MeetId))]
        public virtual CarMeet Meet { get; set; } = null!;
    }
}
