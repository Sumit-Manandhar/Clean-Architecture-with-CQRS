using MediatR;
using Template.Application.Contracts.Persistence.Users;
using Template.Application.Features.Auth.DTos;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Auth.Command.RefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ResponseModel<TokenResponseDTO>>
    {
        private readonly IUserAuthService _userAuthService;

        public RefreshTokenCommandHandler(IUserAuthService userAuthService)
        {
            _userAuthService = userAuthService;
        }
        public async Task<ResponseModel<TokenResponseDTO>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await _userAuthService.RefreshTokenAsync(request.UserId, request.RefreshToken);
        }
    }
}
