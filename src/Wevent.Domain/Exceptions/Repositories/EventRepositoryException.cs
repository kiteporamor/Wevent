using MailingManager.Core.Exceptions.Repositories;

namespace Wevent.Domain.Exceptions;

public class EventRepositoryException : RepositoryException
{
    public EventRepositoryException(string message) : base(message) { }
    public EventRepositoryException(string message, Exception innerException) : base(message, innerException) { }
}