using System;
using Wevent.Domain.Enums;

namespace Wevent.Web.Dtos;

public class NotificationRequestDto
{
    public Guid EventId { get; set; }
    public NotificationTypeEnum Type { get; set; }
}