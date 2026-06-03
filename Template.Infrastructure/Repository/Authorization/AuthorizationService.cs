using Template.Application.Contracts.Persistence.Authorization;

namespace Template.Infrastructure.Repository.Authorization
{
    public class AuthorizationService : IAuthorizationService
    {
        public Task<bool> CanEditProductAsync(string currentUserId, string role, string productCreatorId)
        {
            if (role == "SuperAdmin")
                return Task.FromResult(true);

            if (role == "Admin" && currentUserId == productCreatorId)
                return Task.FromResult(true);

            return Task.FromResult(false);
        }
    }
}
