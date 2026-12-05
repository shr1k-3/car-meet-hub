using CarMeetHub.Data;
using CarMeetHub.Data.Seeding;
using Microsoft.EntityFrameworkCore;

namespace CarMeetHub.Web.Infrastructure.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task PrepareDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<ApplicationDbContextSeeder>>();

            try
            {
                var dbContext = services.GetRequiredService<ApplicationDbContext>();

                if (!dbContext.Database.GetMigrations().Any())
                {
                    throw new InvalidOperationException(
                        "No EF Core migrations were found. Create the initial migration first: " +
                        "'Add-Migration InitialCreate' (Package Manager Console, default project CarMeetHub.Data) or " +
                        "'dotnet ef migrations add InitialCreate --project src/CarMeetHub.Data --startup-project src/CarMeetHub.Web'.");
                }

                await dbContext.Database.MigrateAsync();
                await new ApplicationDbContextSeeder().SeedAsync(dbContext, services);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                throw;
            }
        }
    }
}
