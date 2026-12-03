using CarMeetHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarMeetHub.Data.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.HasIndex(c => c.Name).IsUnique();

            builder.ToTable(t => t.HasCheckConstraint("CK_Cities_Name_NotEmpty", "LEN([Name]) >= 2"));
        }
    }
}
