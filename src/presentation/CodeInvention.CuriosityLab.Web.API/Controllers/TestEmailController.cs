using CodeInvention.CuriosityLab.Application.Features.Emails;
using CodeInvention.CuriosityLab.Web.API.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeInvention.CuriosityLab.Web.API.Controllers
{
    [Route("api/v1/test-email")]
    public class TestEmailController : BaseController
    {
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Send(SendTestAttachment.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }
    }
}