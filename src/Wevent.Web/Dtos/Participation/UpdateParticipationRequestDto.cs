using System.ComponentModel.DataAnnotations;
using Wevent.Domain.Enums;

namespace Wevent.Web.Dtos;

public class UpdateParticipationRequestDto
{
    [EnumDataType(typeof(ParticipationStatusEnum))]
    public ParticipationStatusEnum? Status { get; set; }
}