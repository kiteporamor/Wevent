using MailingManager.Core.Exceptions.Repositories;

namespace Wevent.Domain.Exceptions;

public class NotificationServiceException : ServiceException
{
    public NotificationServiceException(string message) : base(message) { }
    public NotificationServiceException(string message, Exception innerException) : base(message, innerException) { }
}