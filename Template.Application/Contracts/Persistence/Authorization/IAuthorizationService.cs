namespace Template.Application.Contracts.Persistence.Authorization
{
    public interface IAuthorizationService
    {
        Task<bool> CanEditProductAsync(string currentUserId, string role, string productCreatorId);

    }
}
