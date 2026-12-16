using CodeInvention.CuriosityLab.Domain.Entities;
using FluentValidation;
using FluentValidation.Validators;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CodeInvention.CuriosityLab.Application.Features.Auth
{
    public class LoginWith2Fa
    {
        public record Command(string email, string code) : IRequest<GenerateToken.Response>;

        public class CommandHandler : IRequestHandler<Command, GenerateToken.Response>
        {
            private readonly UserManager<User> _userManager;
            private readonly IMediator _mediator;

            public CommandHandler(UserManager<User> userManager, IMediator mediator)
            {
                _userManager = userManager;
                _mediator = mediator;
            }

            public async Task<GenerateToken.Response> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByEmailAsync(request.email.Trim());
                var is2faTokenValid = await _userManager.VerifyTwoFactorTokenAsync(user, _userManager.Options.Tokens.AuthenticatorTokenProvider, request.code);

                if (!is2faTokenValid)
                    throw new Exception("Something went wrong");

                var result = await _mediator.Send(new GenerateToken.Command(user));

                return result;
            }
        }

        public class CommandValidator : AbstractValidator<Command>
        {
            public CommandValidator(UserManager<User> userManager)
            {
                RuleLevelCascadeMode = CascadeMode.Stop;

                RuleFor(x => x.code)
                    .NotEmpty()
                    .WithMessage("Field is Required")
                    .Must((request, code) =>
                    {
                        var user = userManager.FindByEmailAsync(request.email.ToLower()).Result;
                        return user != null && !userManager.IsLockedOutAsync(user).Result;
                    })
                    .WithMessage("Account is temporarily locked due to too many failed attempts. Try again later.")
                    .Must((request, code) =>
                    {
                        var user = userManager.FindByEmailAsync(request.email.ToLower()).Result;
                        var isValid = userManager.VerifyTwoFactorTokenAsync(user, userManager.Options.Tokens.AuthenticatorTokenProvider, code).Result;

                        if (isValid)
                            userManager.ResetAccessFailedCountAsync(user).Wait();
                        else
                            userManager.AccessFailedAsync(user).Wait();

                        return isValid;
                    })
                    .WithMessage("Code is Invalid");

                RuleFor(x => x.email)
                    .NotEmpty()
                    .WithMessage("Field is Required")
                    .EmailAddress(EmailValidationMode.AspNetCoreCompatible)
                    .WithMessage("Provide valid email address")
                    .Must((email) =>
                    {
                        return userManager.Users.Any(x => x.Email.ToLower() == email.ToLower());
                    })
                    .WithMessage("Account not Found");

            }
        }
    }
}
