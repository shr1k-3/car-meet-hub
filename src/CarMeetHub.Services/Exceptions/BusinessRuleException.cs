namespace CarMeetHub.Services.Exceptions
{
    /// <summary>
    /// Thrown when an operation is valid syntactically but breaks a business rule
    /// (e.g. joining a full meet or deleting a brand that still has cars).
    /// </summary>
    public class BusinessRuleException : ServiceException
    {
        public BusinessRuleException(string message)
            : base(message)
        {
        }

        public override int StatusCode => 400;
    }
}
