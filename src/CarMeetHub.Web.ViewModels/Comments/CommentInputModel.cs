using System.ComponentModel.DataAnnotations;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.ValidationConstants.Comment;

namespace CarMeetHub.Web.ViewModels.Comments
{
    public class CommentInputModel
    {
        [Range(1, int.MaxValue)]
        public int MeetId { get; set; }

        [Display(Name = "Коментар")]
        [Required(ErrorMessage = RequiredField)]
        [StringLength(ContentMaxLength, MinimumLength = ContentMinLength, ErrorMessage = StringLengthMessage)]
        public string Content { get; set; } = null!;
    }
}
