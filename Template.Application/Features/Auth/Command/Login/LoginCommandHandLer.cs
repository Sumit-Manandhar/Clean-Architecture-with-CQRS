using MediatR;
using Template.Application.Contracts.Persistence.Base;
using Template.Application.Contracts.Persistence.Dapper;
using Template.Application.Contracts.Persistence.Users;
using Template.Application.Features.Auth.DTos;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Auth.Command.Login
{
    public class LoginCommandHandLer : IRequestHandler<LoginCommand, ResponseModel<TokenResponseDTO>>
    {
        private readonly IUserAuthService _userAuthService;
        private readonly IRepositoryManager _repo;
        private readonly IDapperRepository _dapper;

        public LoginCommandHandLer(IUserAuthService userAuthService, IRepositoryManager repo, IDapperRepository dapper)
        {
            _userAuthService = userAuthService;
            _repo = repo;
            _dapper = dapper;
        }

        public async Task<ResponseModel<TokenResponseDTO>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var tokenResp = await _userAuthService.GetTokenAsync(request);
            return tokenResp;
        }
    }
}
