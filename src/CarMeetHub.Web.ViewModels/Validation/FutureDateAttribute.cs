using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

using static CarMeetHub.Common.ErrorMessages;

namespace CarMeetHub.Web.ViewModels.Validation
{
    /// <summary>
    /// Validates that a DateTime value is in the future.
    /// Works on the server (IsValid) and on the client (data-val-futuredate + JS adapter in site.js).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public FutureDateAttribute()
            : base(FutureDate)
        {
        }

        public override bool IsValid(object? value)
        {
            if (value is null)
            {
                // [Required] is responsible for null values
                return true;
            }

            return value is DateTime date && date > DateTime.Now;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-futuredate", this.FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            attributes.TryAdd(key, value);
        }
    }
}
