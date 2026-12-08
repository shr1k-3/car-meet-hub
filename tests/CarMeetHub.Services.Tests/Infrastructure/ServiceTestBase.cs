using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Data.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Services.Tests.Infrastructure
{
    /// <summary>
    /// Creates a fresh, isolated in-memory database with a small known data set for every test.
    /// </summary>
    public abstract class ServiceTestBase : IDisposable
    {
        public const string OwnerId = "user-owner";
        public const string OtherUserId = "user-other";
        public const string AdminId = "user-admin";

        protected ServiceTestBase()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase($"CarMeetHubTests_{Guid.NewGuid()}")
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            this.DbContext = new ApplicationDbContext(options);
            this.SeedData();
        }

        protected ApplicationDbContext DbContext { get; }

        protected int BmwId { get; private set; }

        protected int MercedesId { get; private set; }

        protected int EmptyBrandId { get; private set; }

        protected int SofiaId { get; private set; }

        protected int VarnaId { get; private set; }

        protected int EmptyCityId { get; private set; }

        protected int OwnerCarId { get; private set; }

        protected int FutureMeetId { get; private set; }

        protected int SecondFutureMeetId { get; private set; }

        protected int FullMeetId { get; private set; }

        protected int PastMeetId { get; private set; }

        protected int DeletedMeetId { get; private set; }

        protected int OwnerCommentId { get; private set; }

        public void Dispose()
        {
            this.DbContext.Database.EnsureDeleted();
            this.DbContext.Dispose();
            GC.SuppressFinalize(this);
        }

        private void SeedData()
        {
            var adminRole = new IdentityRole(AdministratorRoleName) { NormalizedName = AdministratorRoleName.ToUpperInvariant() };
            var userRole = new IdentityRole(UserRoleName) { NormalizedName = UserRoleName.ToUpperInvariant() };
            this.DbContext.Roles.AddRange(adminRole, userRole);

            this.DbContext.Users.AddRange(
                CreateUser(OwnerId, "owner@test.bg", "Owner"),
                CreateUser(OtherUserId, "other@test.bg", null),
                CreateUser(AdminId, "admin@test.bg", "Admin"));

            this.DbContext.UserRoles.Add(new IdentityUserRole<string> { UserId = AdminId, RoleId = adminRole.Id });

            var bmw = new Brand { Name = "BMW", Country = "Германия" };
            var mercedes = new Brand { Name = "Mercedes-Benz", Country = "Германия" };
            var emptyBrand = new Brand { Name = "Lada", Country = "Русия" };
            this.DbContext.Brands.AddRange(bmw, mercedes, emptyBrand);

            var sofia = new City { Name = "София" };
            var varna = new City { Name = "Варна" };
            var emptyCity = new City { Name = "Русе" };
            this.DbContext.Cities.AddRange(sofia, varna, emptyCity);

            this.DbContext.SaveChanges();

            var ownerCar = new Car
            {
                BrandId = mercedes.Id,
                OwnerId = OwnerId,
                Model = "SLK 230",
                Year = 2001,
                Horsepower = 197,
                Color = "Сребрист",
                CreatedOn = DateTime.UtcNow.AddDays(-2),
            };

            this.DbContext.Cars.AddRange(
                ownerCar,
                new Car { BrandId = bmw.Id, OwnerId = OtherUserId, Model = "M3 E46", Year = 2004, Horsepower = 343, Color = "Син", CreatedOn = DateTime.UtcNow.AddDays(-1) },
                new Car { BrandId = bmw.Id, OwnerId = OtherUserId, Model = "330i", Year = 2010, Horsepower = 272, Color = "Черен", CreatedOn = DateTime.UtcNow });

            var now = DateTime.Now;

            var futureMeet = CreateMeet("Cars and Coffee София", sofia.Id, OwnerId, now.AddDays(5), 10, MeetType.CarsAndCoffee);
            var secondFutureMeet = CreateMeet("Круиз Варна", varna.Id, OtherUserId, now.AddDays(10), 10, MeetType.Cruise);
            var fullMeet = CreateMeet("Пистов ден", sofia.Id, OtherUserId, now.AddDays(3), 2, MeetType.TrackDay);
            var pastMeet = CreateMeet("Минала среща", varna.Id, OwnerId, now.AddDays(-5), 10, MeetType.Show);
            var deletedMeet = CreateMeet("Изтрита среща", sofia.Id, OwnerId, now.AddDays(7), 10, MeetType.Drift);
            deletedMeet.IsDeleted = true;
            deletedMeet.DeletedOn = DateTime.UtcNow;

            this.DbContext.CarMeets.AddRange(futureMeet, secondFutureMeet, fullMeet, pastMeet, deletedMeet);
            this.DbContext.SaveChanges();

            this.DbContext.MeetAttendances.AddRange(
                new MeetAttendance { MeetId = futureMeet.Id, UserId = OtherUserId },
                new MeetAttendance { MeetId = fullMeet.Id, UserId = OwnerId },
                new MeetAttendance { MeetId = fullMeet.Id, UserId = AdminId },
                new MeetAttendance { MeetId = pastMeet.Id, UserId = OtherUserId });

            var ownerComment = new Comment { MeetId = futureMeet.Id, AuthorId = OwnerId, Content = "Ще има кафе за всички!" };
            this.DbContext.Comments.AddRange(
                ownerComment,
                new Comment { MeetId = futureMeet.Id, AuthorId = OtherUserId, Content = "Идвам със Супрата." },
                new Comment { MeetId = futureMeet.Id, AuthorId = OtherUserId, Content = "Изтрит коментар", IsDeleted = true });

            this.DbContext.SaveChanges();

            this.BmwId = bmw.Id;
            this.MercedesId = mercedes.Id;
            this.EmptyBrandId = emptyBrand.Id;
            this.SofiaId = sofia.Id;
            this.VarnaId = varna.Id;
            this.EmptyCityId = emptyCity.Id;
            this.OwnerCarId = ownerCar.Id;
            this.FutureMeetId = futureMeet.Id;
            this.SecondFutureMeetId = secondFutureMeet.Id;
            this.FullMeetId = fullMeet.Id;
            this.PastMeetId = pastMeet.Id;
            this.DeletedMeetId = deletedMeet.Id;
            this.OwnerCommentId = ownerComment.Id;

            // Detach everything so tests read fresh data, like in a real request
            this.DbContext.ChangeTracker.Clear();
        }

        private static ApplicationUser CreateUser(string id, string email, string? nickname)
            => new()
            {
                Id = id,
                UserName = email,
                NormalizedUserName = email.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                Nickname = nickname,
                SecurityStamp = Guid.NewGuid().ToString(),
            };

        private static CarMeet CreateMeet(string title, int cityId, string organizerId, DateTime startsOn, int maxAttendees, MeetType type)
            => new()
            {
                Title = title,
                Description = "Описание на срещата с достатъчно дължина.",
                Address = "Паркинг 1",
                CityId = cityId,
                OrganizerId = organizerId,
                StartsOn = startsOn,
                MaxAttendees = maxAttendees,
                Type = type,
            };
    }
}
