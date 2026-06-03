using Template.Application.Features.Auth.DTos;
using Template.Shared.CommonModels;

namespace Template.Application.Contracts.Persistence.Users
{
    public interface IUserAuthService
    {
        Task<ResponseModel<TokenResponseDTO>> GetTokenAsync(LoginRequestDto model);
        Task<ResponseModel<TokenResponseDTO>> CreateUser(RegisterRequestModel request);
        Task<ResponseModel<TokenResponseDTO>> RefreshTokenAsync(string userId, string refreshToken);
        Task<bool> HasPermissionAsync(string userId, string permission);

    }
}
