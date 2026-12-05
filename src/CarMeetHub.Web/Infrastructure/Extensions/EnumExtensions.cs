using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CarMeetHub.Web.Infrastructure.Extensions
{
    public static class EnumExtensions
    {
        /// <summary>
        /// Returns the [Display(Name = ...)] value of an enum member, or its name.
        /// </summary>
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            var displayAttribute = member?.GetCustomAttribute<DisplayAttribute>();

            return displayAttribute?.GetName() ?? value.ToString();
        }
    }
}
