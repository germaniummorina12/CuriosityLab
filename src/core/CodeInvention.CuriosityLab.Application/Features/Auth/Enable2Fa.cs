using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Text.Encodings.Web;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class Enable2Fa
    {
        public record Command() : IRequest<Response>;
        public class CommandHandler : IRequestHandler<Command, Response>
        {
            private readonly UserManager<User> _userManager;
            private readonly UrlEncoder _urlEncoder;

            public CommandHandler(UserManager<User> userManager, UrlEncoder urlEncoder)
            {
                _userManager = userManager;
                _urlEncoder = urlEncoder;
            }

            public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
            {
                var userId = UserHelper.GetUserId(); // user id e user-it login
                var user = await _userManager.FindByIdAsync(userId.ToString());
                var key = await _userManager.GetAuthenticatorKeyAsync(user);
                if (string.IsNullOrEmpty(key))
                {
                    await _userManager.ResetAuthenticatorKeyAsync(user);
                    key = await _userManager.GetAuthenticatorKeyAsync(user);
                }

                var authenticatorUri = GenerateQrCodeUri(user.Email!, key!);

                return new Response(authenticatorUri, key);
            }

            private string GenerateQrCodeUri(string email, string key)
            {
                const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";

                return string.Format(CultureInfo.InvariantCulture, AuthenticatorUriFormat, _urlEncoder.Encode("CuriosityLab Solution"), _urlEncoder.Encode(email), key);
            }
        }
        public record Response(string authUri, string key);
    }
}
