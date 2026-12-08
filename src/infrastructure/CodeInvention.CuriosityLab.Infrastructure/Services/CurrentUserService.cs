using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CodeInvention.CuriosityLab.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? UserId
        {
            get
            {
                var claims = _httpContextAccessor.HttpContext?.User;
                var idClaim = claims?.FindFirst(ClaimTypes.NameIdentifier);

                return idClaim == null ? null : int.Parse(idClaim.Value);
            }
        }

        public bool IsAdmin
        {
            get
            {
                return _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") ?? false;
            }
        }
    }
}
