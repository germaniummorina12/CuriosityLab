using CodeInvention.CuriosityLab.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CodeInvention.CuriosityLab.Application.Common.Helpers
{
    public class UserHelper
    {
        private static IHttpContextAccessor _httpContectAccessor;

        public static void Configure(IHttpContextAccessor httpContectAccessor)
        {
            _httpContectAccessor = httpContectAccessor;
        }

        public static int GetUserId()
        {
            if (_httpContectAccessor.HttpContext.User.Identity == null || !_httpContectAccessor.HttpContext.User.Identity.IsAuthenticated)
                throw new UnauthorizedAccessException("User is not authenticated");

            var claims = _httpContectAccessor.HttpContext.User.Claims;
            var id = claims.Where(x => x.Type == ClaimTypes.NameIdentifier)?.FirstOrDefault().Value;

            return int.Parse(id);
        }

        public static IList<Claim> PrepareClaims(User user, IEnumerable<string> roles)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.AuthenticationMethod, user.TwoFactorEnabled ? "mfa" : "pwd")
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            return claims;
        }
    }
}
