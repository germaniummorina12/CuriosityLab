using System.Security.Claims;

namespace CodeInvention.CuriosityLab.Application.Common.Abstractions
{
    public interface ITokenService
    {
        string GenerateToken(IEnumerable<Claim> claims);
    }
}
