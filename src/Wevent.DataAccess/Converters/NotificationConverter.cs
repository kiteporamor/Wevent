using Wevent.DataAccess.Models;
using Wevent.Domain.Models;

namespace Wevent.DataAccess.Converters;

public static class NotificationConverter
{
    public static NotificationDb ToDb(this Notification notification) => new(
        notification.Id,
        notification.ParticipationId,
        notification.Text,
        notification.SentAt,
        notification.Type
    );

    public static Notification ToDomain(this NotificationDb notificationDb) => new(
        notificationDb.Id,
        notificationDb.ParticipationId,
        notificationDb.Text,
        notificationDb.SentAt,
        notificationDb.Type
    );
}
