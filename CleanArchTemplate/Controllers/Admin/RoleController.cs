using Microsoft.AspNetCore.Mvc;
using Template.Application.Features.Roles.Commands.UpdateRolePermissions;

namespace CleanArchTemplate.API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : BaseController
    {
        [HttpPost("UpdatePermissions")]
        public async Task<IActionResult> UpdatePermissions([FromBody] UpdateRolePermissionsCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
