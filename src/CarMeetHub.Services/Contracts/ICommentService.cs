using CarMeetHub.Web.ViewModels.Comments;

namespace CarMeetHub.Services.Contracts
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentViewModel>> GetForMeetAsync(int meetId, string? currentUserId, bool isAdmin);

        Task<CommentViewModel> AddAsync(CommentInputModel model, string authorId);

        Task DeleteAsync(int commentId, string userId, bool isAdmin);
    }
}
