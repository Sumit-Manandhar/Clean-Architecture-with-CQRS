using Microsoft.AspNetCore.Mvc;
using Template.Application.Features.Auth.Command.Login;
using Template.Application.Features.Auth.Command.RefreshToken;
using Template.Application.Features.Auth.Command.Register;
using Template.Infrastructure.Auth.Attribute;
using Template.Shared.Authorization;

namespace CleanArchTemplate.API.Controllers.Authorization
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthController : BaseController
    {
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet("TestPermission")]
        [HasPermission(DefaultActions.View, DefaultResource.Product)]
        public async Task<IActionResult> TestPermission()
        {
            return Ok("You have the required permission.");
        }
    }
}
