using MediatR;
using Template.Application.Features.Auth.DTos;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Auth.Command.RefreshToken
{
    public class RefreshTokenCommand : IRequest<ResponseModel<TokenResponseDTO>>
    {
        public string UserId { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
