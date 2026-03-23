using Wevent.Domain.Models;

namespace Wevent.Web.Dtos;

public class UserParticipationInfoResponseDto
{
    public Guid EventId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DateTime { get; set; }
    public string Address { get; set; }
    public Guid OrganizerId { get; set; }
    public string OrganizerLogin { get; set; }
}