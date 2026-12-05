using CarMeetHub.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

using static CarMeetHub.Common.GlobalConstants;

namespace CarMeetHub.Web.Infrastructure.Filters
{
    /// <summary>
    /// Central place that turns expected service exceptions into HTTP results:
    ///  - API controllers get JSON { error } with the right status code;
    ///  - MVC controllers get 404 / 403 or a redirect with an error message.
    /// Unexpected exceptions are not handled here and end up on the 500 page.
    /// </summary>
    public class ServiceExceptionFilter : IExceptionFilter
    {
        private readonly ITempDataDictionaryFactory tempDataFactory;
        private readonly ILogger<ServiceExceptionFilter> logger;

        public ServiceExceptionFilter(
            ITempDataDictionaryFactory tempDataFactory,
            ILogger<ServiceExceptionFilter> logger)
        {
            this.tempDataFactory = tempDataFactory;
            this.logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not ServiceException exception)
            {
                return;
            }

            this.logger.LogWarning(
                "Service exception {Type} on {Path}: {Message}",
                exception.GetType().Name,
                context.HttpContext.Request.Path,
                exception.Message);

            var isApiRequest = context.ActionDescriptor.EndpointMetadata.OfType<ApiControllerAttribute>().Any();

            if (isApiRequest)
            {
                context.Result = new ObjectResult(new { error = exception.Message })
                {
                    StatusCode = exception.StatusCode,
                };
            }
            else
            {
                context.Result = exception switch
                {
                    EntityNotFoundException => new NotFoundResult(),
                    UnauthorizedActionException => new ForbidResult(),
                    _ => this.RedirectBackWithError(context, exception.Message),
                };
            }

            context.ExceptionHandled = true;
        }

        private IActionResult RedirectBackWithError(ExceptionContext context, string message)
        {
            var tempData = this.tempDataFactory.GetTempData(context.HttpContext);
            tempData[ErrorMessageKey] = message;

            var referer = context.HttpContext.Request.Headers.Referer.ToString();

            // Only redirect back to local URLs (prevents open redirects)
            if (Uri.TryCreate(referer, UriKind.Absolute, out var refererUri) &&
                refererUri.Host == context.HttpContext.Request.Host.Host)
            {
                return new LocalRedirectResult(refererUri.PathAndQuery);
            }

            return new RedirectToActionResult("Index", "Home", new { area = string.Empty });
        }
    }
}
