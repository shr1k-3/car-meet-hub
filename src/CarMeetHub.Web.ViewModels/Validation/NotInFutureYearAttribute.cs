using System.ComponentModel.DataAnnotations;

using static CarMeetHub.Common.ErrorMessages;

namespace CarMeetHub.Web.ViewModels.Validation
{
    /// <summary>
    /// Server-side check that a year is not after the current year.
    /// (The client side is covered by [Range].)
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class NotInFutureYearAttribute : ValidationAttribute
    {
        public NotInFutureYearAttribute()
            : base(CarYearInFuture)
        {
        }

        public override bool IsValid(object? value)
            => value is not int year || year <= DateTime.UtcNow.Year + 1;
    }
}
