using System.Security.Claims;
using Verkstadsloggen.Application.Models;

namespace Verkstadsloggen.Application.Interface.Service
{
    public interface ICurrentUserService
    {
        Task<CurrentUser> GetCurrentUserAsync(ClaimsPrincipal principal);
    }
}
