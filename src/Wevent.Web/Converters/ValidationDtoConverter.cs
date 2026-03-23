using Wevent.Domain.Models;
using Wevent.Web.Dtos;

namespace Wevent.Web.Converters;

public class ValidationDtoConverter
{
    public Validation ToDomain(ValidationDto validationDto)
    {
        return new Validation
        (
            validationDto.CurrentUserId,
            validationDto.IsAdmin
        );
    }
}