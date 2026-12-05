using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Controllers
{
    /// <summary>
    /// Renders the custom error pages. Reached through
    /// UseStatusCodePagesWithReExecute("/Error/{0}") and UseExceptionHandler("/Error/500").
    /// </summary>
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> logger;

        public ErrorController(ILogger<ErrorController> logger)
        {
            this.logger = logger;
        }

        [Route("Error/{statusCode:int}")]
        public IActionResult Index(int statusCode)
        {
            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                var exceptionFeature = this.HttpContext.Features.Get<IExceptionHandlerPathFeature>();

                if (exceptionFeature != null)
                {
                    this.logger.LogError(
                        exceptionFeature.Error,
                        "Unhandled exception on {Path}",
                        exceptionFeature.Path);
                }
            }

            this.Response.StatusCode = statusCode;

            return statusCode switch
            {
                StatusCodes.Status404NotFound => this.View("NotFound"),
                StatusCodes.Status500InternalServerError => this.View("ServerError"),
                _ => this.View("General", statusCode),
            };
        }
    }
}
