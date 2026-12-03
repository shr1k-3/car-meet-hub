using CarMeetHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarMeetHub.Data.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder
                .HasOne(c => c.Author)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(c => c.Meet)
                .WithMany(m => m.Comments)
                .HasForeignKey(c => c.MeetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => c.MeetId);
        }
    }
}
