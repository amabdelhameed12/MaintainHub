namespace MaintainHub.Domain.Common;

// Thrown when an action would break a domain rule (e.g. an invalid work order
// status transition). The Application layer catches this and maps it to a 400.
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
