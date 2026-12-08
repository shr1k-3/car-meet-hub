using CarMeetHub.Services.Exceptions;
using CarMeetHub.Services.Implementations;
using CarMeetHub.Services.Tests.Infrastructure;
using CarMeetHub.Web.ViewModels.Comments;
using Microsoft.EntityFrameworkCore;

namespace CarMeetHub.Services.Tests
{
    public class CommentServiceTests : ServiceTestBase
    {
        private readonly CommentService service;

        public CommentServiceTests()
        {
            this.service = new CommentService(this.DbContext);
        }

        [Fact]
        public async Task GetForMeetAsync_ReturnsOnlyNotDeletedComments()
        {
            var result = (await this.service.GetForMeetAsync(this.FutureMeetId, OwnerId, isAdmin: false)).ToList();

            Assert.Equal(2, result.Count);
            Assert.DoesNotContain(result, c => c.Content == "Изтрит коментар");
        }

        [Fact]
        public async Task GetForMeetAsync_User_CanDeleteOnlyOwnComments()
        {
            var result = (await this.service.GetForMeetAsync(this.FutureMeetId, OwnerId, isAdmin: false)).ToList();

            Assert.True(result.Single(c => c.Id == this.OwnerCommentId).CanDelete);
            Assert.False(result.Single(c => c.Id != this.OwnerCommentId).CanDelete);
        }

        [Fact]
        public async Task GetForMeetAsync_Admin_CanDeleteAllComments()
        {
            var result = await this.service.GetForMeetAsync(this.FutureMeetId, AdminId, isAdmin: true);

            Assert.All(result, c => Assert.True(c.CanDelete));
        }

        [Fact]
        public async Task GetForMeetAsync_Anonymous_CannotDelete()
        {
            var result = await this.service.GetForMeetAsync(this.FutureMeetId, null, isAdmin: false);

            Assert.All(result, c => Assert.False(c.CanDelete));
        }

        [Fact]
        public async Task GetForMeetAsync_DeletedMeet_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.GetForMeetAsync(this.DeletedMeetId, OwnerId, isAdmin: false));
        }

        [Fact]
        public async Task AddAsync_ValidComment_SavesTrimmedContent()
        {
            var result = await this.service.AddAsync(
                new CommentInputModel { MeetId = this.SecondFutureMeetId, Content = "  Супер идея!  " },
                OwnerId);

            Assert.Equal("Супер идея!", result.Content);
            Assert.Equal("Owner", result.AuthorName);
            Assert.True(result.CanDelete);
            Assert.True(await this.DbContext.Comments.AnyAsync(c => c.Id == result.Id && c.MeetId == this.SecondFutureMeetId));
        }

        [Fact]
        public async Task AddAsync_PotentialXss_IsStoredAsPlainText()
        {
            const string script = "<script>alert('x')</script>";

            var result = await this.service.AddAsync(
                new CommentInputModel { MeetId = this.FutureMeetId, Content = script },
                OtherUserId);

            // The text is stored as-is; it is encoded when rendered (Razor / textContent)
            Assert.Equal(script, result.Content);
            Assert.Equal("other@test.bg", result.AuthorName);
        }

        [Fact]
        public async Task AddAsync_MissingMeet_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.AddAsync(new CommentInputModel { MeetId = 999, Content = "Здравейте" }, OwnerId));
        }

        [Fact]
        public async Task AddAsync_MissingUser_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.AddAsync(new CommentInputModel { MeetId = this.FutureMeetId, Content = "Здравейте" }, "ghost"));
        }

        [Fact]
        public async Task DeleteAsync_Author_SoftDeletesComment()
        {
            await this.service.DeleteAsync(this.OwnerCommentId, OwnerId, isAdmin: false);

            var comment = await this.DbContext.Comments.IgnoreQueryFilters().SingleAsync(c => c.Id == this.OwnerCommentId);
            Assert.True(comment.IsDeleted);
        }

        [Fact]
        public async Task DeleteAsync_Admin_CanDelete()
        {
            await this.service.DeleteAsync(this.OwnerCommentId, AdminId, isAdmin: true);

            Assert.False(await this.DbContext.Comments.AnyAsync(c => c.Id == this.OwnerCommentId));
        }

        [Fact]
        public async Task DeleteAsync_OtherUser_Throws()
        {
            await Assert.ThrowsAsync<UnauthorizedActionException>(
                () => this.service.DeleteAsync(this.OwnerCommentId, OtherUserId, isAdmin: false));
        }

        [Fact]
        public async Task DeleteAsync_MissingComment_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(() => this.service.DeleteAsync(999, OwnerId, isAdmin: false));
        }
    }
}
