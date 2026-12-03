namespace CarMeetHub.Services.Exceptions
{
    public class EntityNotFoundException : ServiceException
    {
        public EntityNotFoundException(string message)
            : base(message)
        {
        }

        public override int StatusCode => 404;
    }
}
