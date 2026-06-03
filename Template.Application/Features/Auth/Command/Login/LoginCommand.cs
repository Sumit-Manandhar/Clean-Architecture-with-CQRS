using MediatR;
using Template.Application.Features.Auth.DTos;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Auth.Command.Login
{
    public class LoginCommand : LoginRequestDto, IRequest<ResponseModel<TokenResponseDTO>>
    {
    }
}
