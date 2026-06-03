using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Template.Application.Contracts.Persistence.Users;
using Template.Application.Features.Auth.DTos;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Auth.Command.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ResponseModel<TokenResponseDTO>>
    {
        private readonly IUserAuthService _userAuthService;

        public RegisterCommandHandler(IUserAuthService userAuthService)
        {
            _userAuthService = userAuthService;
        }

        public  async Task<ResponseModel<TokenResponseDTO>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
           return await _userAuthService.CreateUser(request);
        }
    }
}
