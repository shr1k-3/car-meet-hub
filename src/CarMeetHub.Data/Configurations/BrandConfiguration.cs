using CarMeetHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarMeetHub.Data.Configurations
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.HasIndex(b => b.Name).IsUnique();

            builder.ToTable(t => t.HasCheckConstraint("CK_Brands_Name_NotEmpty", "LEN([Name]) >= 2"));
        }
    }
}
