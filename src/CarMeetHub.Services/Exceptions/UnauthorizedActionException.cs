using CarMeetHub.Common;

namespace CarMeetHub.Services.Exceptions
{
    public class UnauthorizedActionException : ServiceException
    {
        public UnauthorizedActionException()
            : base(ErrorMessages.NotAuthorized)
        {
        }

        public override int StatusCode => 403;
    }
}
