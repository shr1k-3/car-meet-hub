using CarMeetHub.Data.Models;
using CarMeetHub.Services.Exceptions;
using CarMeetHub.Services.Implementations;
using CarMeetHub.Services.Tests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Services.Tests
{
    public class UserServiceTests : ServiceTestBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly UserService service;

        public UserServiceTests()
        {
            // A real UserManager over the in-memory database (no mocking needed)
            this.userManager = new UserManager<ApplicationUser>(
                new UserStore<ApplicationUser>(this.DbContext),
                Options.Create(new IdentityOptions()),
                new PasswordHasher<ApplicationUser>(),
                Array.Empty<IUserValidator<ApplicationUser>>(),
                Array.Empty<IPasswordValidator<ApplicationUser>>(),
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                NullLogger<UserManager<ApplicationUser>>.Instance);

            this.service = new UserService(this.DbContext, this.userManager);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllUsersAndMarksAdmins()
        {
            var result = (await this.service.GetAllAsync(null)).ToList();

            Assert.Equal(3, result.Count);
            Assert.True(result.Single(u => u.Id == AdminId).IsAdmin);
            Assert.False(result.Single(u => u.Id == OwnerId).IsAdmin);
            Assert.Equal(2, result.Single(u => u.Id == OtherUserId).CarsCount);
            Assert.Equal(2, result.Single(u => u.Id == OwnerId).OrganizedMeetsCount);
        }

        [Theory]
        [InlineData("OWNER", 1)]
        [InlineData("test.bg", 3)]
        [InlineData("nobody", 0)]
        public async Task GetAllAsync_SearchTerm_FiltersByEmailOrNickname(string term, int expected)
        {
            var result = await this.service.GetAllAsync(term);

            Assert.Equal(expected, result.Count());
        }

        [Fact]
        public async Task SetAdministratorAsync_Promote_AddsRole()
        {
            await this.service.SetAdministratorAsync(OwnerId, true, AdminId);

            var owner = await this.userManager.FindByIdAsync(OwnerId);
            Assert.True(await this.userManager.IsInRoleAsync(owner!, AdministratorRoleName));
        }

        [Fact]
        public async Task SetAdministratorAsync_Demote_RemovesRole()
        {
            await this.service.SetAdministratorAsync(OwnerId, true, AdminId);
            await this.service.SetAdministratorAsync(OwnerId, false, AdminId);

            var owner = await this.userManager.FindByIdAsync(OwnerId);
            Assert.False(await this.userManager.IsInRoleAsync(owner!, AdministratorRoleName));
        }

        [Fact]
        public async Task SetAdministratorAsync_PromoteExistingAdmin_DoesNothing()
        {
            await this.service.SetAdministratorAsync(AdminId, true, AdminId);

            var admin = await this.userManager.FindByIdAsync(AdminId);
            Assert.True(await this.userManager.IsInRoleAsync(admin!, AdministratorRoleName));
        }

        [Fact]
        public async Task SetAdministratorAsync_DemoteSelf_Throws()
        {
            await Assert.ThrowsAsync<BusinessRuleException>(
                () => this.service.SetAdministratorAsync(AdminId, false, AdminId));
        }

        [Fact]
        public async Task SetAdministratorAsync_MissingUser_Throws()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => this.service.SetAdministratorAsync("ghost", true, AdminId));
        }
    }
}
