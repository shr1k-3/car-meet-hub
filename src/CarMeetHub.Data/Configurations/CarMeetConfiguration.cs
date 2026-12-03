using CarMeetHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarMeetHub.Data.Configurations
{
    public class CarMeetConfiguration : IEntityTypeConfiguration<CarMeet>
    {
        public void Configure(EntityTypeBuilder<CarMeet> builder)
        {
            builder
                .HasOne(m => m.City)
                .WithMany(c => c.Meets)
                .HasForeignKey(m => m.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(m => m.Organizer)
                .WithMany(u => u.OrganizedMeets)
                .HasForeignKey(m => m.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(m => m.StartsOn);
            builder.HasIndex(m => m.IsDeleted);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CarMeets_MaxAttendees", "[MaxAttendees] >= 2 AND [MaxAttendees] <= 1000");
                t.HasCheckConstraint("CK_CarMeets_Type", "[Type] BETWEEN 1 AND 5");
            });
        }
    }
}
