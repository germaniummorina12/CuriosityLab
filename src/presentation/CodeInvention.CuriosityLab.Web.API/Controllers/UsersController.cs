using CodeInvention.CuriosityLab.Application.Features.Users;
using CodeInvention.CuriosityLab.Domain.Enums;
using CodeInvention.CuriosityLab.Web.API.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeInvention.CuriosityLab.Web.API.Controllers
{
    [Route("api/v1/users")]
    public class UsersController : BaseController
    {

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetAll.Query(page, size));
            return Ok(result);
        }

        [HttpGet("age/{age}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByAge(int age, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetByAge.Query(age, page, size));
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await Mediator.Send(new GetById.Query(id));
            return Ok(result);
        }

        [HttpGet("average-age")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAverageAge()
        {
            var result = await Mediator.Send(new GetAverageAge.Query());
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await Mediator.Send(new Delete.Command(id));
            return NoContent();
        }

        [HttpGet("name-length/{length}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByLengthName(int length, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetByLengthName.Query(length, page, size));
            return Ok(result);
        }

        [HttpGet("search-name-email/{text}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByNameOrEmail(string text, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetByNameOrEmail.Query(text, page, size));
            return Ok(result);
        }

        [HttpGet("search-email-domain/{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByEmailDomain(string email, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetByEmailDomain.Query(email, page, size));
            return Ok(result);
        }

        [HttpGet("user-roles/{id}")]
        public async Task<IActionResult> GetUserRoles(int id)
        {
            var result = await Mediator.Send(new GetUserRoles.Query(id));
            return Ok(result);
        }

        [HttpPut("update-age/{id}")]
        public async Task<IActionResult> UpdateAge(UpdateAge.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("remove-set-roles/{userId}")]
        public async Task<IActionResult> UpdateUserSetRoles(UpdateUserSetRoles.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpPut("restore-user/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RestoreUser(RestoreUser.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("bulk-delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BulkDelete(List<int> Ids)
        {
            await Mediator.Send(new BulkDelete.Command(Ids));
            return NoContent();
        }

        [HttpGet("range-age")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserAgeRange(int minAge, int maxAge, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserAgeRange.Query(minAge, maxAge, page, size));
            return Ok(result);
        }

        [HttpGet("range-date")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserDateRange(DateTime fromDate, DateTime UntilDate, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserDateRange.Query(fromDate, UntilDate, page, size));
            return Ok(result);
        }

        [HttpGet("get-user-no-roles")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserNoRole(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserNoRole.Query(page, size));
            return Ok(result);
        }

        [HttpGet("get-user-no-age")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserNoAge(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserNoAge.Query(page, size));
            return Ok(result);
        }

        [HttpGet("sort-user-by-date")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserDateSort(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserDateSort.Query(page, size));
            return Ok(result);
        }

        [HttpGet("get-user-by-name/{input}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserByName(string input, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserByName.Query(input, page, size));
            return Ok(result);
        }

        [HttpGet("get-total-number-of-users-and-roles")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetTotalUserRole()
        {
            var result = await Mediator.Send(new GetTotalUserRole.Query());
            return Ok(result);
        }

        [HttpGet("user-profile/{id}")]
        public async Task<IActionResult> GetUserProfile(int id)
        {
            var result = await Mediator.Send(new GetUserProfile.Query(id));
            return Ok(result);
        }

        [HttpGet("{page}/{size}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPaginated(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetPaginated.Query(page, size));
            return Ok(result);
        }
    }
}
