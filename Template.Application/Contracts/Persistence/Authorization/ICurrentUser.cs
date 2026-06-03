using System.Security.Claims;

namespace Template.Application.Contracts.Persistence.Authorization
{
    public interface ICurrentUser
    {
        string? Name { get; }
        Guid GetUserId();
        string? GetUserEmail();
        bool IsAuthenticated();
        IEnumerable<Claim>? GetUserClaims();
        ClaimsPrincipal User { get; }
    }
}
