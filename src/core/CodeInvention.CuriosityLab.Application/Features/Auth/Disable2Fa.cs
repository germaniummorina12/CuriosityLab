using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Disable2Fa
    {
        public record Command() : IRequest<Response>;

        public class CommandHandler : IRequestHandler<Command, Response>
        {
            private readonly UserManager<User> _userManager;
            public CommandHandler(UserManager<User> userManager)
            {
                _userManager = userManager;
            }
            public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByIdAsync(UserHelper.GetUserId().ToString());

                var disable2faResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
                if (!disable2faResult.Succeeded)
                    throw new Exception("Unexpected Error Disabling 2FA");

                var oldClaims = await _userManager.GetClaimsAsync(user);
                var claimsToReplace = oldClaims.FirstOrDefault(t => t.Type == ClaimTypes.AuthenticationMethod);
                await _userManager.ReplaceClaimAsync(user, claimsToReplace, new Claim(ClaimTypes.AuthenticationMethod, "pwd"));

                return new Response("2FA Disabled success");
            }
        }
        public record Response(string message);
    }
}
