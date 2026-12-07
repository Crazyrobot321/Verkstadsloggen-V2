using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Verkstadsloggen.Application.Interface.Service;

namespace Verkstadsloggen.Infrastructure.Identity
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public CurrentUserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<CurrentUser> GetCurrentUserAsync(ClaimsPrincipal principal)
        {
            var isAdmin = principal.IsInRole("Admin");
            var isMechanic = principal.IsInRole("Mechanic");

            Guid? personId = null;
            if (isMechanic)
            {
                var user = await _userManager.GetUserAsync(principal);
                personId = user?.PersonId;
            }

            return new CurrentUser(isAdmin, isMechanic, personId);
        }
    }
}
