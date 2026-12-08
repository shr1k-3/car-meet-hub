using CarMeetHub.Data.Models.Enums;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Services.Implementations;
using CarMeetHub.Services.Tests.Infrastructure;
using CarMeetHub.Web.ViewModels.Meets;
using Microsoft.EntityFrameworkCore;

namespace CarMeetHub.Services.Tests
{
    public class MeetServiceTests : ServiceTestBase
    {
        private readonly MeetService service;

        public MeetServiceTests()
        {
            this.service = new MeetService(this.DbContext);
        }

        // ---------- GetAllAsync ----------
        [Fact]
        public async Task GetAllAsync_Default_ReturnsUpcomingNotDeletedMeetsSortedByDate()
        {
            var result = await this.service.GetAllAsync(new MeetFilterModel());

            Assert.Equal(3, result.TotalCount);
            Assert.Equal(
                new[] { this.FullMeetId, this.FutureMeetId, this.SecondFutureMeetId },
                result.Items.Select(m => m.Id));
        }

        [Fact]
        public async Task GetAllAsync_IncludePast_ReturnsPastMeetsToo()
        {
            var result = await this.service.GetAllAsync(new MeetFilterModel { IncludePast = true });

            Assert.Equal(4, result.TotalCount);
            Assert.Contains(result.Items, m => m.Id == this.PastMeetId && m.IsPast);
            Assert.DoesNotContain(result.Items, m => m.Id == this.DeletedMeetId);
        }

        [Fact]
        public async Task GetAllAsync_SearchTerm_IsCaseInsensitive()
        {
            var result = await this.service.GetAllAsync(new MeetFilterModel { SearchTerm = "КРУИЗ" });

            Assert.Single(result.Items);
            Assert.Equal(this.SecondFutureMeetId, result.Items.Single().Id);
        }

        [Fact]
        public async Task GetAllAsync_CityFilter_ReturnsOnlyMeetsInCity()
        {
            var result = await this.service.GetAllAsync(new MeetFilterModel { CityId = this.VarnaId });

            Assert.Single(result.Items);
            Assert.Equal("Варна", result.Items.Single().CityName);
        }

        [Fact]
        public async Task GetAllAsync_TypeFilter_ReturnsOnlyThatType()
        {
            var result = await this.service.GetAllAsync(new MeetFilterModel { Type = MeetType.TrackDay });

            Assert.Single(result.Items);
            Assert.Equal(MeetType.TrackDay, result.Items.Single().Type);
        }

        [Fact]
        public async Task GetAllAsync_SortByPopularity_PutsMostAttendedFirst()
        {
            var result = await this.service.GetAllAsync(new MeetFilterModel { Sorting = MeetSorting.MostPopular });

            var first = result.Items.First();
            Assert.Equal(this.FullMeetId, first.Id);
            Assert.True(first.IsFull);
        }

        [Fact]
        public async Task GetAllAsync_SortByNewest_ReturnsAllUpcoming()
        {
            var result = await this.service.GetAllAsync(new MeetFilterModel { Sorting = MeetSorting.Newest });

            Assert.Equal(3, result.Items.Count);
        }

        [Fact]
        public async Task GetAllAsync_TamperedPage_IsNormalized()
        {
            var filter = new MeetFilterModel { Page = -3 };

            var result = await this.service.GetAllAsync(filter);

            Assert.Equal(1, result.CurrentPage);
            Assert.Equal(1, filter.Page);
        }

        [Fact]
        public async Task GetAllAsync_NullFilter_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.service.GetAllAsync(null!));
        }

        // ---------- GetUpcomingAsync ----------
        [Fact]
        public async Task GetUpcomingAsync_ReturnsRequestedNumberOfSoonestMeets()
        {
            var result = (await this.service.GetUpcomingAsync(2)).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(this.FullMeetId, result[0].Id);
            Assert.Equal(this.FutureMeetId, result[1].Id);
        }

        [Fact]
        public async Task GetUpcomingAsync_NonPositiveCount_ReturnsEmpty()
        {
            Assert.Empty(await this.service.GetUpcomingAsync(0));
        }

        // ---------- GetDetailsAsync ----------
        [Fact]
        public async Task GetDetailsAsync_AttendingUser_SetsFlagsAndAttendees()
        {
            var result = await this.service.GetDetailsAsync(this.FutureMeetId, OtherUserId);

            Assert.NotNull(result);
            Assert.True(result!.IsCurrentUserAttending);
            Assert.False(result.IsCurrentUserOrganizer);
            Assert.Equal(1, result.AttendeesCount);
            Assert.Contains("other@test.bg", result.AttendeeNames);
            Assert.Equal("Owner", result.OrganizerName);
        }

        [Fact]
        public async Task GetDetailsAsync_Organizer_IsMarkedAsOrganizer()
        {
            var result = await this.service.GetDetailsAsync(this.FutureMeetId, OwnerId);

            Assert.True(result!.IsCurrentUserOrganizer);
            Assert.False(result.IsCurrentUserAttending);
        }

        [Fact]
        public async Task GetDetailsAsync_AnonymousUser_HasNoFlags()
        {
            var result = await this.service.GetDetailsAsync(this.FutureMeetId, null);

            Assert.False(result!.IsCurrentUserOrganizer);
            Assert.False(result.IsCurrentUserAttending);
        }

        [Fact]
        public async Task GetDetailsAsync_DeletedOrMissingMeet_ReturnsNull()
        {
            Assert.Null(await this.service.GetDetailsAsync(this.DeletedMeetId, OwnerId));
            Assert.Null(await this.service.GetDetailsAsync(999, OwnerId));
        }

        // ---------- GetMyMeetsAsync ----------
        [Fact]
        public async Task GetMyMeetsAsync_ReturnsOrganizedAndAttendingMeets()
        {
            var result = await this.service.GetMyMeetsAsync(OwnerId);

            Assert.Equal(2, result.Organized.Count());
            Assert.DoesNotContain(result.Organized, m => m.Id == this.DeletedMeetId);
            Assert.Single(result.Attending);
            Assert.Equal(this.FullMeetId, result.Attending.Single().Id);
        }

        // ---------- Create / Edit / Delete ----------
        [Fact]
        public async Task CreateAsync_ValidModel_CreatesMeet()
        {
            var id = await this.service.CreateAsync(this.CreateValidModel(), OwnerId);

            var meet = await this.DbContext.CarMeets.FindAsync(id);
            Assert.NotNull(meet);
            Assert.Equal("Нова среща", meet!.Title);
            Assert.Equal(OwnerId, meet.OrganizerId);
        }

        [Fact]
        public async Task CreateAsync_MissingCity_Throws()
        {
            var model = this.CreateValidModel();
            model.CityId = 999;

            await Assert.ThrowsAsync<EntityNotFoundException>(() => this.service.CreateAsync(model, OwnerId));
        }

        [Fact]
        public async Task CreateAsync_DateInPast_Throws()
        {
            var model = this.CreateValidModel();
            model.StartsOn = DateTime.Now.AddHours(-1);

            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.CreateAsync(model, OwnerId));
        }

        [Fact]
        public async Task CreateAsync_InvalidType_Throws()
        {
            var model = this.CreateValidModel();
            model.Type = (MeetType)42;

            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.CreateAsync(model, OwnerId));
        }

        [Fact]
        public async Task GetForEditAsync_Organizer_ReturnsModel()
        {
            var result = await this.service.GetForEditAsync(this.FutureMeetId, OwnerId, isAdmin: false);

            Assert.Equal("Cars and Coffee София", result.Title);
            Assert.Equal(this.SofiaId, result.CityId);
        }

        [Fact]
        public async Task GetForEditAsync_NotOrganizer_Throws()
        {
            await Assert.ThrowsAsync<UnauthorizedActionException>(
                () => this.service.GetForEditAsync(this.FutureMeetId, OtherUserId, isAdmin: false));
        }

        [Fact]
        public async Task GetForEditAsync_DeletedMeet_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.GetForEditAsync(this.DeletedMeetId, OwnerId, isAdmin: false));
        }

        [Fact]
        public async Task UpdateAsync_Organizer_UpdatesMeet()
        {
            var model = this.CreateValidModel();
            model.Title = "Обновено заглавие";

            await this.service.UpdateAsync(this.FutureMeetId, model, OwnerId, isAdmin: false);

            var meet = await this.DbContext.CarMeets.FindAsync(this.FutureMeetId);
            Assert.Equal("Обновено заглавие", meet!.Title);
        }

        [Fact]
        public async Task UpdateAsync_MaxAttendeesBelowCurrentAttendees_Throws()
        {
            var model = this.CreateValidModel();
            model.MaxAttendees = 1;

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => this.service.UpdateAsync(this.FullMeetId, model, OtherUserId, isAdmin: false));
        }

        [Fact]
        public async Task UpdateAsync_NotOrganizer_Throws()
        {
            await Assert.ThrowsAsync<UnauthorizedActionException>(
                () => this.service.UpdateAsync(this.FutureMeetId, this.CreateValidModel(), OtherUserId, isAdmin: false));
        }

        [Fact]
        public async Task DeleteAsync_Organizer_SoftDeletesMeet()
        {
            await this.service.DeleteAsync(this.FutureMeetId, OwnerId, isAdmin: false);

            var meet = await this.DbContext.CarMeets.IgnoreQueryFilters().SingleAsync(m => m.Id == this.FutureMeetId);
            Assert.True(meet.IsDeleted);
            Assert.NotNull(meet.DeletedOn);
            Assert.False(await this.DbContext.CarMeets.AnyAsync(m => m.Id == this.FutureMeetId));
        }

        [Fact]
        public async Task DeleteAsync_Admin_CanDeleteAnyMeet()
        {
            await this.service.DeleteAsync(this.SecondFutureMeetId, AdminId, isAdmin: true);

            Assert.False(await this.DbContext.CarMeets.AnyAsync(m => m.Id == this.SecondFutureMeetId));
        }

        [Fact]
        public async Task DeleteAsync_NotOrganizer_Throws()
        {
            await Assert.ThrowsAsync<UnauthorizedActionException>(
                () => this.service.DeleteAsync(this.FutureMeetId, OtherUserId, isAdmin: false));
        }

        // ---------- Join / Leave ----------
        [Fact]
        public async Task JoinAsync_ValidRequest_AddsAttendance()
        {
            await this.service.JoinAsync(this.SecondFutureMeetId, OwnerId);

            Assert.True(await this.DbContext.MeetAttendances
                .AnyAsync(a => a.MeetId == this.SecondFutureMeetId && a.UserId == OwnerId));
        }

        [Fact]
        public async Task JoinAsync_AlreadyJoined_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.JoinAsync(this.FutureMeetId, OtherUserId));
        }

        [Fact]
        public async Task JoinAsync_Organizer_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.JoinAsync(this.FutureMeetId, OwnerId));
        }

        [Fact]
        public async Task JoinAsync_FullMeet_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.JoinAsync(this.FullMeetId, "user-new"));
        }

        [Fact]
        public async Task JoinAsync_PastMeet_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.JoinAsync(this.PastMeetId, AdminId));
        }

        [Fact]
        public async Task JoinAsync_DeletedMeet_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(() => this.service.JoinAsync(this.DeletedMeetId, AdminId));
        }

        [Fact]
        public async Task LeaveAsync_Attendee_RemovesAttendance()
        {
            await this.service.LeaveAsync(this.FutureMeetId, OtherUserId);

            Assert.False(await this.DbContext.MeetAttendances
                .AnyAsync(a => a.MeetId == this.FutureMeetId && a.UserId == OtherUserId));
        }

        [Fact]
        public async Task LeaveAsync_NotJoined_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(() => this.service.LeaveAsync(this.SecondFutureMeetId, OwnerId));
        }

        [Fact]
        public async Task LeaveAsync_MissingMeet_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(() => this.service.LeaveAsync(999, OwnerId));
        }

        // ---------- Admin ----------
        [Fact]
        public async Task GetAllForAdminAsync_IncludesDeletedMeets()
        {
            var result = await this.service.GetAllForAdminAsync(1);

            Assert.Equal(5, result.TotalCount);
            Assert.True(result.Items.Single(m => m.Id == this.DeletedMeetId).IsDeleted);
            Assert.Equal(2, result.Items.Single(m => m.Id == this.FutureMeetId).CommentsCount);
        }

        [Fact]
        public async Task RestoreAsync_DeletedMeet_MakesItVisibleAgain()
        {
            await this.service.RestoreAsync(this.DeletedMeetId);

            Assert.NotNull(await this.service.GetDetailsAsync(this.DeletedMeetId, null));
        }

        [Fact]
        public async Task RestoreAsync_MissingMeet_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(() => this.service.RestoreAsync(999));
        }

        private MeetFormModel CreateValidModel()
            => new()
            {
                Title = "  Нова среща ",
                Description = "Описание на новата среща, достатъчно дълго.",
                Address = "Паркинг 2",
                StartsOn = DateTime.Now.AddDays(20),
                Type = MeetType.Show,
                MaxAttendees = 30,
                CityId = this.SofiaId,
            };
    }
}
