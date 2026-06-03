using System.Security.Claims;

namespace Template.Application.Contracts.Persistence.Authorization
{
    public interface ICurrentUserInitializer
    {
        void SetCurrentUser(ClaimsPrincipal user);
        void SetCurrentUserId(string userId);
    }
}
