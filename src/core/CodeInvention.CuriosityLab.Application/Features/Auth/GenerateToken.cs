using CodeInvention.CuriosityLab.Application.Common.Abstractions;
using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class GenerateToken
    {
        public record Command(User user) : IRequest<Response>;
        public class CommandHandler : IRequestHandler<Command, Response>
        {
            private readonly UserManager<User> _userManager;
            private readonly IApplicationDbContext _context;
            private readonly IHttpContextAccessor _contextAccessor;
            private readonly IConfiguration _configuration;

            public CommandHandler(UserManager<User> userManager, IApplicationDbContext context, IHttpContextAccessor contextAccessor, IConfiguration configuration)
            {
                _userManager = userManager;
                _context = context;
                _contextAccessor = contextAccessor;
                _configuration = configuration;
            }

            public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = request.user;
                var claims = await _userManager.GetClaimsAsync(user);
                var accessTokenExpirationInMinutes = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Authentication:AccessTokenExpirationInMinutes"]));
                var refreshTokenExpirationInDays = DateTime.UtcNow.AddDays(int.Parse(_configuration["Authentication:RefreshTokenExpirationInDays"]));

                var requestUrl = _contextAccessor.HttpContext.Request.Headers["Origin"].ToString();

                var refreshToken = TokenHelper.GenerateRefreshToken();

                var accessToken = TokenHelper.GenerateJwt(claims,
                    accessTokenExpirationInMinutes,
                    "40b32904-bc06-4c78-86bf-ad85ce694198",
                    requestUrl,
                    _configuration["Authentication:Issuer"]);

                var existingRefreshToken = await _context.UserRefreshTokens.FirstOrDefaultAsync(t => t.Id == user.Id);
                if (existingRefreshToken != null)
                {
                    existingRefreshToken.Token = refreshToken;
                    existingRefreshToken.ExpiresOn = refreshTokenExpirationInDays;
                }
                else
                {
                    _context.UserRefreshTokens.Add(new UserRefreshToken { Id = user.Id, Token = refreshToken, ExpiresOn = refreshTokenExpirationInDays });
                }

                await _context.SaveChangesAsync(cancellationToken);

                return new Response(accessTokenExpirationInMinutes, accessToken, refreshToken, "Bearer");
            }
        }
        public record Response(DateTime accessTokenExpirationInMinutes, string accessToken, string refreshToken, string schema);
    }
}
