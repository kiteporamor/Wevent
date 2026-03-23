using MailingManager.Core.Exceptions.Repositories;

namespace Wevent.Domain.Exceptions;

public class EventServiceException : ServiceException
{
    public EventServiceException(string message) : base(message) { }
    public EventServiceException(string message, Exception innerException) : base(message, innerException) { }
}