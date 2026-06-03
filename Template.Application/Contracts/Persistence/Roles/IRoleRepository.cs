using Template.Application.Features.Roles.Commands.UpdateRolePermissions;
using Template.Shared.CommonModels;

namespace Template.Application.Contracts.Persistence.Roles
{
    public interface IRoleRepository
    {
        Task<ResponseModel<string>> UpdatePermissionsAsync(UpdateRolePermissionsCommand request, CancellationToken cancellationToken);

    }
}
