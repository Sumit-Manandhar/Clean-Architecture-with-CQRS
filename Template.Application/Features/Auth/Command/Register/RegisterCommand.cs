using MediatR;
using Template.Application.Features.Auth.DTos;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Auth.Command.Register
{
    public class RegisterCommand : RegisterRequestModel, IRequest<ResponseModel<TokenResponseDTO>>
    {
    }
}
