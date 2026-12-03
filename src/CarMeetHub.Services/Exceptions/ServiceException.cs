namespace CarMeetHub.Services.Exceptions
{
    /// <summary>
    /// Base class for all expected (business) errors thrown by the service layer.
    /// Controllers catch this type and translate it to a proper HTTP result or user message.
    /// </summary>
    public abstract class ServiceException : Exception
    {
        protected ServiceException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// The HTTP status code that best describes the error.
        /// Overridden by every concrete exception (polymorphism).
        /// </summary>
        public abstract int StatusCode { get; }
    }
}
