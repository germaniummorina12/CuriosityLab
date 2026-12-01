using CodeInvention.CuriosityLab.Web.API.Controllers.Base;
using Microsoft.AspNetCore.Mvc;
using CodeInvention.CuriosityLab.Application.Features.ContactTypes;
using CodeInvention.CuriosityLab.Domain.Enums;

namespace CodeInvention.CuriosityLab.Web.API.Controllers
{
    [Route("api/v1/contactTypes")]
    public class ContactTypesController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> Get(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new Get.Query(page, size));
            return Ok(result);
        }
    }
}
