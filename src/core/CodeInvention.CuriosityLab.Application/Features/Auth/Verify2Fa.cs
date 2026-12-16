using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Verify2Fa
    {
        public record Command(string code) : IRequest<Response>;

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

                var is2FaTokenValid = await _userManager.VerifyTwoFactorTokenAsync(user, _userManager.Options.Tokens.AuthenticatorTokenProvider, request.code);

                if (!is2FaTokenValid)
                    throw new Exception("Invalid Token");

                await _userManager.SetTwoFactorEnabledAsync(user, true);

                var oldClaims = await _userManager.GetClaimsAsync(user);
                var claimToReplace = oldClaims.FirstOrDefault(t => t.Type == ClaimTypes.AuthenticationMethod);
                await _userManager.ReplaceClaimAsync(user, claimToReplace, new Claim(ClaimTypes.AuthenticationMethod, "mfa"));

                IEnumerable<string> recoveryCodes = null;
                if (await _userManager.CountRecoveryCodesAsync(user) == 0)
                    recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

                return new Response(recoveryCodes);
            }
        }
        public record Response(IEnumerable<string> recoveryCodes);
    }
}
