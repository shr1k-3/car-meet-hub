using CarMeetHub.Services.Contracts;
using CarMeetHub.Web.Infrastructure.Extensions;
using CarMeetHub.Web.ViewModels.Comments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarMeetHub.Web.Controllers
{
    /// <summary>
    /// RESTful API used by the meet details page to load, add and delete comments with AJAX.
    /// CSRF: POST/DELETE are protected by the global AutoValidateAntiforgeryToken filter;
    /// the token is sent in the X-CSRF-TOKEN header.
    /// </summary>
    [ApiController]
    [Route("api/comments")]
    [Produces("application/json")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService commentService;

        public CommentsController(ICommentService commentService)
        {
            this.commentService = commentService;
        }

        // GET api/comments?meetId=5
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CommentViewModel>>> Get([FromQuery] int meetId)
        {
            var comments = await this.commentService.GetForMeetAsync(meetId, this.User.GetId(), this.User.IsAdmin());
            return this.Ok(comments);
        }

        // POST api/comments
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CommentViewModel>> Post([FromBody] CommentInputModel model)
        {
            var comment = await this.commentService.AddAsync(model, this.User.GetId()!);
            return this.StatusCode(StatusCodes.Status201Created, comment);
        }

        // DELETE api/comments/7
        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            await this.commentService.DeleteAsync(id, this.User.GetId()!, this.User.IsAdmin());
            return this.NoContent();
        }
    }
}
