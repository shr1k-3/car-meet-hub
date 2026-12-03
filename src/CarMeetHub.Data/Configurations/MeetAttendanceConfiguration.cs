using CarMeetHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarMeetHub.Data.Configurations
{
    public class MeetAttendanceConfiguration : IEntityTypeConfiguration<MeetAttendance>
    {
        public void Configure(EntityTypeBuilder<MeetAttendance> builder)
        {
            builder.HasKey(a => new { a.UserId, a.MeetId });

            builder
                .HasOne(a => a.User)
                .WithMany(u => u.Attendances)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(a => a.Meet)
                .WithMany(m => m.Attendances)
                .HasForeignKey(a => a.MeetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Matches the soft-delete filter of the required CarMeet navigation
            builder.HasQueryFilter(a => !a.Meet.IsDeleted);
        }
    }
}
