namespace Verkstadsloggen.Application.Models
{
    public record CurrentUser(bool IsAdmin, bool IsMechanic, Guid? PersonId);
}
