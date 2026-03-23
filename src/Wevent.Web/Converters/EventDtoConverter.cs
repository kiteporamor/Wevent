using Wevent.Domain.Models;
using Wevent.Web.Dtos;

namespace Wevent.Web.Converters;

public class EventDtoConverter
{
    public EventResponseDto ToResponseDto(Event eventItem)
    {
        return new EventResponseDto
        {
            Id = eventItem.Id,
            Title = eventItem.Title,
            Description = eventItem.Description,
            DateTime = eventItem.DateTime,
            Address = eventItem.Address,
            OrganizerId = eventItem.OrganizerId
        };
    }
}