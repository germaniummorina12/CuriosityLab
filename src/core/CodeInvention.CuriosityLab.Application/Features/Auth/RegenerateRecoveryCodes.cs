using CodeInvention.CuriosityLab.Application.Common.Helpers;
using CodeInvention.CuriosityLab.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class RegenerateRecoveryCodes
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

                var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

                return new Response(recoveryCodes);
            }
        }
        public record Response(IEnumerable<string> recoveryCodes);

        public class CommandValidator : AbstractValidator<Command>
        {
            public CommandValidator(UserManager<User> userManager)
            {
                RuleFor(x => x)
                    .Must(_ =>
                    {
                        var user = userManager.FindByIdAsync(UserHelper.GetUserId().ToString()).Result;
                        return user != null && user.TwoFactorEnabled;
                    })
                    .WithMessage("Two-factor authentication is not enabled for this account");
            }
        }
    }
}
