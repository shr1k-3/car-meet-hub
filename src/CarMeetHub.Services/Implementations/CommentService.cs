using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Services.Contracts;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Web.ViewModels.Comments;
using Microsoft.EntityFrameworkCore;

using static CarMeetHub.Common.ErrorMessages;

namespace CarMeetHub.Services.Implementations
{
    public class CommentService : ICommentService
    {
        private readonly ApplicationDbContext dbContext;

        public CommentService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<CommentViewModel>> GetForMeetAsync(int meetId, string? currentUserId, bool isAdmin)
        {
            await this.EnsureMeetExistsAsync(meetId);

            return await this.dbContext.Comments
                .AsNoTracking()
                .Where(c => c.MeetId == meetId)
                .OrderBy(c => c.CreatedOn)
                .ThenBy(c => c.Id)
                .Select(c => new CommentViewModel
                {
                    Id = c.Id,
                    Content = c.Content,
                    AuthorName = c.Author.Nickname ?? c.Author.Email!,
                    CreatedOn = c.CreatedOn,
                    CanDelete = isAdmin || (currentUserId != null && c.AuthorId == currentUserId),
                })
                .ToListAsync();
        }

        public async Task<CommentViewModel> AddAsync(CommentInputModel model, string authorId)
        {
            ArgumentNullException.ThrowIfNull(model);
            await this.EnsureMeetExistsAsync(model.MeetId);

            var author = await this.dbContext.Users.FindAsync(authorId)
                ?? throw new EntityNotFoundException(UserNotFound);

            var comment = new Comment
            {
                MeetId = model.MeetId,
                AuthorId = authorId,
                Content = model.Content.Trim(),
            };

            await this.dbContext.Comments.AddAsync(comment);
            await this.dbContext.SaveChangesAsync();

            return new CommentViewModel
            {
                Id = comment.Id,
                Content = comment.Content,
                AuthorName = author.Nickname ?? author.Email!,
                CreatedOn = comment.CreatedOn,
                CanDelete = true,
            };
        }

        public async Task DeleteAsync(int commentId, string userId, bool isAdmin)
        {
            var comment = await this.dbContext.Comments.FirstOrDefaultAsync(c => c.Id == commentId)
                ?? throw new EntityNotFoundException(CommentNotFound);

            if (comment.AuthorId != userId && !isAdmin)
            {
                throw new UnauthorizedActionException();
            }

            comment.IsDeleted = true;
            comment.DeletedOn = DateTime.UtcNow;

            await this.dbContext.SaveChangesAsync();
        }

        private async Task EnsureMeetExistsAsync(int meetId)
        {
            if (!await this.dbContext.CarMeets.AnyAsync(m => m.Id == meetId))
            {
                throw new EntityNotFoundException(MeetNotFound);
            }
        }
    }
}
