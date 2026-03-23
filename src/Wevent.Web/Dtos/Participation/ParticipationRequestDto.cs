using System;
using Wevent.Domain.Enums;

namespace Wevent.Web.Dtos;

public class ParticipationRequestDto
{
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }
    public ParticipationRoleEnum Role { get; set; }
    public ParticipationStatusEnum Status { get; set; }
}