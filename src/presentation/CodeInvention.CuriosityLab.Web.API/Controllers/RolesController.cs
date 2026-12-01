using CodeInvention.CuriosityLab.Application.Features.Roles;
using CodeInvention.CuriosityLab.Domain.Enums;
using CodeInvention.CuriosityLab.Web.API.Controllers.Base;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CodeInvention.CuriosityLab.Web.API.Controllers
{
    [Route("api/v1/roles")]
    public class RolesController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> Get(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new Get.Query(page, size));
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await Mediator.Send(new GetById.Query(id));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Add.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Update.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new Delete.Command(id));
            return NoContent();
        }

        [HttpGet("role-user/{id}")]
        public async Task<IActionResult> GetRoleUser(int id, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetRoleUser.Query(id, page, size));
            return Ok(result);
        }

        [HttpGet("count-users-roles")]
        public async Task<IActionResult> GetCountUser(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetCountUser.Query(page, size));
            return Ok(result);
        }

        [HttpGet("roles-no-users")]
        public async Task<IActionResult> GetNoUser(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetNoUser.Query(page, size));
            return Ok(result);
        }

        [HttpGet("role-stats-age")]
        public async Task<IActionResult> GetStatsAge(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetStatsAge.Query(page, size));
            return Ok(result);
        }

        [HttpPost("assign-role-user")]
        public async Task<IActionResult> AddRoleUser(AddRoleUser.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpGet("get-role-by-name/{input}")]
        public async Task<IActionResult> GetRoleByName(string input, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetRoleByName.Query(input, page, size));
            return Ok(result);
        }

        [HttpDelete("remove-user-role/{userId}/{roleId}")]
        public async Task<IActionResult> RemoveRoleUser(int userId, int roleId)
        {
            await Mediator.Send(new RemoveRoleUser.Command(userId, roleId));
            return NoContent();
        }
    }
}
