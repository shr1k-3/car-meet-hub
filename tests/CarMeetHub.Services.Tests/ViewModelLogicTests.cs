using CarMeetHub.Web.ViewModels.Common;
using CarMeetHub.Web.ViewModels.Meets;
using CarMeetHub.Web.ViewModels.Validation;

namespace CarMeetHub.Services.Tests
{
    /// <summary>
    /// Tests for helper logic used by the services and views (paging and custom validation).
    /// </summary>
    public class ViewModelLogicTests
    {
        [Theory]
        [InlineData(-5, 20, 6, 1)]
        [InlineData(0, 20, 6, 1)]
        [InlineData(2, 20, 6, 2)]
        [InlineData(99, 20, 6, 4)]
        [InlineData(3, 0, 6, 1)]
        public void NormalizePage_ClampsToValidRange(int requested, int total, int pageSize, int expected)
        {
            Assert.Equal(expected, PagedResult<int>.NormalizePage(requested, total, pageSize));
        }

        [Fact]
        public void PagedResult_CalculatesPagingProperties()
        {
            var result = new PagedResult<int>(new[] { 7, 8 }, totalCount: 8, currentPage: 2, pageSize: 3);

            Assert.Equal(3, result.TotalPages);
            Assert.True(result.HasPreviousPage);
            Assert.True(result.HasNextPage);
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public void PagedResult_InvalidPageSize_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PagedResult<int>(Array.Empty<int>(), 0, 1, 0));
        }

        [Fact]
        public void FutureDateAttribute_ValidatesCorrectly()
        {
            var attribute = new FutureDateAttribute();

            Assert.True(attribute.IsValid(DateTime.Now.AddDays(1)));
            Assert.False(attribute.IsValid(DateTime.Now.AddDays(-1)));
            Assert.True(attribute.IsValid(null));
        }

        [Fact]
        public void NotInFutureYearAttribute_ValidatesCorrectly()
        {
            var attribute = new NotInFutureYearAttribute();

            Assert.True(attribute.IsValid(2001));
            Assert.False(attribute.IsValid(DateTime.UtcNow.Year + 10));
        }

        [Fact]
        public void MeetListItem_ComputesPastAndFullFlags()
        {
            var meet = new MeetListItemViewModel
            {
                StartsOn = DateTime.Now.AddDays(-1),
                AttendeesCount = 5,
                MaxAttendees = 5,
            };

            Assert.True(meet.IsPast);
            Assert.True(meet.IsFull);
        }
    }
}
