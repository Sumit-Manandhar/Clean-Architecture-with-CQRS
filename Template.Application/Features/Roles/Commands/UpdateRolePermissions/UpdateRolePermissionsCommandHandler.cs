using MediatR;
using Template.Application.Contracts.Persistence.Roles;
using Template.Shared.CommonModels;

namespace Template.Application.Features.Roles.Commands.UpdateRolePermissions
{
    public class UpdateRolePermissionsCommandHandler : IRequestHandler<UpdateRolePermissionsCommand, ResponseModel<string>>
    {
        private readonly IRoleRepository _repository;

        public UpdateRolePermissionsCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            return await _repository.UpdatePermissionsAsync(request, cancellationToken);
        }
    }
}
