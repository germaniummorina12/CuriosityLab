using CodeInvention.CuriosityLab.Application.Features.Auth;
using CodeInvention.CuriosityLab.Web.API.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeInvention.CuriosityLab.Web.API.Controllers
{
    [Route("api/v1/auth")]
    public class AuthController : BaseController
    {
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(Register.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(Login.Command command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await Mediator.Send(new Logout.Command());
            return NoContent();
        }

        [HttpPost("enable2fa")]
        public async Task<IActionResult> Enable2Fa()
        {
            var result = await Mediator.Send(new Enable2Fa.Command());
            return Ok(result);
        }

        [HttpPost("disable2fa")]
        public async Task<IActionResult> Disable2Fa()
        {
            var result = await Mediator.Send(new Disable2Fa.Command());
            return Ok(result);
        }

        [HttpPost("verify2fa")]
        public async Task<IActionResult> Verify2Fa(Verify2Fa.Command command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("loginwith2fa")]
        public async Task<IActionResult> LoginWith2Fa(LoginWith2Fa.Command command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("loginwithrecoverycode")]
        public async Task<IActionResult> LoginWithRecoveryCode(LoginWithRecoveryCode.Command command)
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("regeneraterecoverycodes")]
        public async Task<IActionResult> RegenerateRecoveryCodes()
        {
            var result = await Mediator.Send(new RegenerateRecoveryCodes.Command());
            return Ok(result);
        }

        [HttpGet("2fa-status")]
        public async Task<IActionResult> GetTwoFactorStatus()
        {
            var result = await Mediator.Send(new GetTwoFactorStatus.Query());
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("confirmemail")]
        public async Task<IActionResult> Confirm(Confirm.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [AllowAnonymous]
        [HttpPost("forgotpassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPassword.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [AllowAnonymous]
        [HttpPost("resetpassword")]
        public async Task<IActionResult> ResetPassword(ResetPassword.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }
    }
}