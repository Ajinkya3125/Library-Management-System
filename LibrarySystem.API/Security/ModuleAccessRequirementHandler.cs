using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using LibrarySystem.Shared.Data;
using System.Security.Claims;

namespace LibrarySystem.API.Security
{
    public class ModuleAccessRequirementHandler : AuthorizationHandler<ModuleAccessRequirement>
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ModuleAccessRequirementHandler(IServiceProvider serviceProvider, IHttpContextAccessor httpContextAccessor)
        {
            _serviceProvider = serviceProvider;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ModuleAccessRequirement requirement)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                context.Fail();
                return;
            }

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                context.Fail();
                return;
            }

            // Simple convention: route starts with /api/{moduleName}
            var path = httpContext.Request.Path.Value;
            var segments = path?.Split('/', StringSplitOptions.RemoveEmptyEntries);
            
            // Assume the module is the first segment after "api", e.g., /api/Books -> ModuleName = "Books"
            var moduleName = (segments != null && segments.Length > 1 && segments[0].Equals("api", StringComparison.OrdinalIgnoreCase)) 
                ? segments[1] 
                : null;

            if (string.IsNullOrEmpty(moduleName))
            {
                // Unclear what module this is, so we might succeed or fail depending on design
                context.Succeed(requirement);
                return;
            }

            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<LibraryContext>();

            var user = await dbContext.AppUsers.FindAsync(userId);
            if (user != null && user.IsSuperAdmin)
            {
                context.Succeed(requirement);
                return;
            }

            var hasAccess = await dbContext.UserAccesses
                .AnyAsync(ua => ua.UserId == userId && String.Equals(ua.ModuleName, moduleName, StringComparison.OrdinalIgnoreCase) && ua.CanAccess);

            if (hasAccess)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }
        }
    }
}
