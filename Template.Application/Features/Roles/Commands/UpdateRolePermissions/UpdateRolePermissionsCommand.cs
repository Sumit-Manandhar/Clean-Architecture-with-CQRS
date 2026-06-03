using MediatR;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Roles.Commands.UpdateRolePermissions
{
    public class UpdateRolePermissionsCommand : IRequest<ResponseModel<string>>
    {
        public string RoleId { get; set; } = default!;
        public List<string> Permissions { get; set; } = new();
    }
}
