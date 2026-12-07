using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Verkstadsloggen.Application.Interface.Service
{
    public interface ICurrentUserService
    {
        Task<CurrentUser> GetCurrentUserAsync(ClaimsPrincipal principal);
    }
    public record CurrentUser(bool isAdmin, bool isMechanic, Guid? personId);
}
