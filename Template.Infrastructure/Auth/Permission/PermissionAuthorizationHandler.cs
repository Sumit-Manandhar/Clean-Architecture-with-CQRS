using Microsoft.AspNetCore.Authorization;
using Template.Application.Contracts.Persistence.Users;
using Template.Shared.Extensions;

namespace Template.Infrastructure.Auth.Permission
{
    internal class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IUserAuthService _userService;

        public PermissionAuthorizationHandler(IUserAuthService userService) =>
            _userService = userService;

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if (context.User.IsSuperAdmin())
            {
                context.Succeed(requirement);
                return;
            }


            if (context.User?.GetUserId() is { } userId &&
                await _userService.HasPermissionAsync(userId, requirement.Permission))
            {
                context.Succeed(requirement);
            }
        }
    }
}
