using CarMeetHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarMeetHub.Data.Configurations
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder
                .HasOne(c => c.Brand)
                .WithMany(b => b.Cars)
                .HasForeignKey(c => c.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(c => c.Owner)
                .WithMany(u => u.Cars)
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Validation at database level
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Cars_Year", "[Year] >= 1886 AND [Year] <= 2100");
                t.HasCheckConstraint("CK_Cars_Horsepower", "[Horsepower] > 0 AND [Horsepower] <= 2000");
            });
        }
    }
}
