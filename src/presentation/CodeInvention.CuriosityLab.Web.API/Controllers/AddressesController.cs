using CodeInvention.CuriosityLab.Application.Features.Addresses;
using CodeInvention.CuriosityLab.Domain.Enums;
using CodeInvention.CuriosityLab.Web.API.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeInvention.CuriosityLab.Web.API.Controllers
{
    [Route("api/v1/addresses")]
    public class AddressesController : BaseController
    {

        [HttpPost("{id}")]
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


        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllById(int id, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetAllById.Query(id, page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get-addresses-by-postalCode/{postalCode}")]
        public async Task<IActionResult> GetAddressByPostalCode(string postalCode, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetAddressByPostalCode.Query(postalCode, page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get-users-per-city")]
        public async Task<IActionResult> GetUserByCity(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserByCity.Query(page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get-user-addresses")]
        public async Task<IActionResult> GetAddressesByUsers(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetAddressesByUsers.Query(page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get-user-no-Address")]
        public async Task<IActionResult> GetUserNoAddress(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserNoAddress.Query(page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get-user-with-Addresses")]
        public async Task<IActionResult> GetUserAddresses(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetUserAddresses.Query(page, size));
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("search-street/{street}")]
        public async Task<IActionResult> GetByStreet(string street, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetByStreet.Query(street, page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("search-city/{city}")]
        public async Task<IActionResult> GetByCity(string city, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetByCity.Query(city, page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("common-city")]
        public async Task<IActionResult> GetCommonCity(int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetCommonCity.Query(page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("range-date")]
        public async Task<IActionResult> GetDateRange(DateTime fromDate, DateTime UntilDate, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetDateRange.Query(fromDate, UntilDate, page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("get-user-specific-city/{city}")]
        public async Task<IActionResult> GetSpecificCity(string city, int page = (int)PaginationDefaultsEnum.Page, int size = (int)PaginationDefaultsEnum.Size)
        {
            var result = await Mediator.Send(new GetSpecificCity.Query(city, page, size));
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("restore-address/{id}")]
        public async Task<IActionResult> Restore(Restore.Command command)
        {
            await Mediator.Send(command);
            return NoContent();
        }
    }
}
