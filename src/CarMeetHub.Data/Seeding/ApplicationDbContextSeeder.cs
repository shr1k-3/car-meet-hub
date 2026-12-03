namespace CarMeetHub.Data.Seeding
{
    /// <summary>
    /// Runs every seeder in a fixed order. Each seeder is idempotent:
    /// it checks whether its data already exists before inserting anything.
    /// </summary>
    public class ApplicationDbContextSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            ArgumentNullException.ThrowIfNull(dbContext);
            ArgumentNullException.ThrowIfNull(serviceProvider);

            var seeders = new List<ISeeder>
            {
                new RolesSeeder(),
                new UsersSeeder(),
                new BrandsSeeder(),
                new CitiesSeeder(),
                new CarsSeeder(),
                new MeetsSeeder(),
                new CommentsSeeder(),
            };

            foreach (var seeder in seeders)
            {
                await seeder.SeedAsync(dbContext, serviceProvider);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
