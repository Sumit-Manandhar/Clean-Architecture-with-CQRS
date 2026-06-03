using Microsoft.AspNetCore.Identity;
using System.Net;
using Template.Application.Contracts.Persistence.Roles;
using Template.Application.Features.Roles.Commands.UpdateRolePermissions;
using Template.Domain.Entity.Users.DatabaseObject;
using Template.Infrastructure.Persistance;
using Template.Shared.CommonModels;

namespace Template.Infrastructure.Repository.Roles
{
    public class RoleRepository : IRoleRepository
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser?> _userManager;
        private readonly ApplicationDbContext _db;

        public RoleRepository(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser?> userManager, ApplicationDbContext db)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _db = db;
        }

        public async Task<ResponseModel<string>> UpdatePermissionsAsync(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            var role = await _roleManager.FindByIdAsync(request.RoleId);
            _ = role ?? throw new Exception("Role Not Found");

            var currentClaims = await _roleManager.GetClaimsAsync(role);

            // Remove permissions that were previously selected
            foreach (var claim in currentClaims.Where(c => !request.Permissions.Any(p => p == c.Value)))
            {
                var removeResult = await _roleManager.RemoveClaimAsync(role, claim);
                if (!removeResult.Succeeded)
                {
                    return new ResponseModel<string>() { StatusCode = HttpStatusCode.BadRequest, Message = "Update permissions failed." };
                }
            }

            // Add all permissions that were not previously selected
            foreach (string permission in request.Permissions.Where(c => !currentClaims.Any(p => p.Value == c)))
            {
                if (!string.IsNullOrEmpty(permission))
                {
                    _db.RoleClaims.Add(new()
                    {
                        RoleId = role.Id,
                        ClaimType = "Permission",
                        ClaimValue = permission
                    });
                    await _db.SaveChangesAsync(cancellationToken);

                    // Get all users in the role
                    var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);

                    foreach (var user in usersInRole)
                    {
                        await _userManager.UpdateSecurityStampAsync(user);
                    }
                }
            }
            return new ResponseModel<string>() { StatusCode = HttpStatusCode.OK, Message = "Permissions Updated" };
        }
    }
}
